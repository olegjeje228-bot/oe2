using System.Collections.Generic;
using Exiled.API.Enums;
using Exiled.API.Extensions;
using Exiled.API.Features;
using Exiled.API.Features.Core.UserSettings;
using Exiled.API.Features.Items;
using MEC;
using PlayerRoles.Ragdolls;
using RelativePositioning;
using UnityEngine;
using PlayerEvents = Exiled.Events.Handlers.Player;

namespace Bodytaker
{
    public class CarryLogic
    {
        private readonly Config cfg;
        private readonly Dictionary<Player, Carry> held = new Dictionary<Player, Carry>();
        private readonly Dictionary<Player, float> throwAt = new Dictionary<Player, float>();
        private KeybindSetting carryKey;
        private CoroutineHandle ticker;

        private class Carry
        {
            public Ragdoll Doll;
            public RagdollData Info;
            public Vector3 Smooth;
            public Vector3 StepMark;
            public float Hold;
            public bool Throwing;
            public bool Hidden;
        }

        public CarryLogic(Config config)
        {
            cfg = config;
        }

        public void Hook()
        {
            carryKey = new KeybindSetting(cfg.CarryKeybindId, "Перетаскивание трупов", KeyCode.None, true, false, string.Empty, byte.MaxValue, null, OnCarryKey);
            SettingBase.Register(new SettingBase[] { carryKey });
            PlayerEvents.Died += OnDied;
            PlayerEvents.Left += OnLeft;
            PlayerEvents.Hurting += OnHurting;
            PlayerEvents.ChangingItem += OnScroll;
            ticker = Timing.RunCoroutine(Tick());
        }

        public void Unhook()
        {
            Timing.KillCoroutines(ticker);
            PlayerEvents.ChangingItem -= OnScroll;
            PlayerEvents.Hurting -= OnHurting;
            PlayerEvents.Died -= OnDied;
            PlayerEvents.Left -= OnLeft;
            foreach (Player p in new List<Player>(held.Keys))
                Release(p, false);
            held.Clear();
        }

        private void OnDied(Exiled.Events.EventArgs.Player.DiedEventArgs ev)
        {
            if (ev.Player != null && held.ContainsKey(ev.Player))
                Release(ev.Player, false);
        }

        private void OnLeft(Exiled.Events.EventArgs.Player.LeftEventArgs ev)
        {
            if (held.ContainsKey(ev.Player))
                Release(ev.Player, false);
        }

        private void OnHurting(Exiled.Events.EventArgs.Player.HurtingEventArgs ev)
        {
            if (!EntryPoint.Working || ev.Player == null || ev.Attacker == null)
                return;
            if (!held.TryGetValue(ev.Player, out Carry st) || st.Doll == null || st.Throwing || st.Hidden)
                return;
            if (!(ev.DamageHandler.Base is PlayerStatsSystem.FirearmDamageHandler))
                return;
            Vector3 from = ev.Attacker.CameraTransform.position;
            Vector3 seg = ev.Player.Position - from;
            float len = seg.magnitude;
            if (len < 0.05f)
                return;
            Vector3 dir = seg / len;
            Vector3 rel = st.Smooth - from;
            float along = Vector3.Dot(rel, dir);
            if (along < 0f || along > len)
                return;
            Vector3 hit = from + dir * along;
            if (Vector3.Distance(hit, st.Smooth) > cfg.ShieldRadius)
                return;
            ev.IsAllowed = false;
            foreach (Player watcher in Player.List)
                watcher.PlaceBlood(hit, from, st.Info.RoleType, 0);
        }

        private void OnScroll(Exiled.Events.EventArgs.Player.ChangingItemEventArgs ev)
        {
            if (ev.Player == null || !held.TryGetValue(ev.Player, out Carry st) || st.Throwing || st.Hidden)
                return;
            ev.IsAllowed = false;
            List<Item> items = new List<Item>(ev.Player.Items);
            int cur = ev.Player.CurrentItem == null ? -1 : items.IndexOf(ev.Player.CurrentItem);
            int target = ev.Item == null ? -1 : items.IndexOf(ev.Item);
            bool forward = true;
            if (cur >= 0 && target >= 0 && items.Count > 1)
                forward = target == (cur + 1) % items.Count;
            st.Hold = Mathf.Clamp(st.Hold + (forward ? cfg.ZoomStep : -cfg.ZoomStep), cfg.CarryMinDistance, cfg.CarryMaxDistance);
        }

        private void OnCarryKey(Player p, SettingBase raw)
        {
            if (p == null || !(raw is KeybindSetting kb) || !kb.IsPressed)
                return;
            if (held.TryGetValue(p, out Carry st))
            {
                if (st.Throwing)
                    return;
                if (st.Hidden || !CanThrow(p))
                    Release(p, true);
                else
                    StartThrow(p, st);
                return;
            }
            if (!EntryPoint.Working || !p.IsAlive)
                return;
            Ragdoll doll = FindDoll(p);
            if (doll == null)
                return;
            if (EntryPoint.StaticCarry)
            {
                Carry ghost = new Carry
                {
                    Info = doll.Base.NetworkInfo,
                    Hidden = true,
                    StepMark = p.Position,
                };
                doll.Destroy();
                held[p] = ghost;
                p.EnableEffect(EffectType.Slowness, (byte)cfg.StaticSlowness, 0f);
                RustPlayer.Play(cfg.AudioSounds.BodytakerTake, p.Position);
                return;
            }
            Carry fresh = new Carry
            {
                Doll = doll,
                Info = doll.Base.NetworkInfo,
                Smooth = doll.Position,
                StepMark = p.Position,
                Hold = Mathf.Clamp(cfg.CarryHoldDistance, cfg.CarryMinDistance, cfg.CarryMaxDistance),
            };
            held[p] = fresh;
            p.EnableEffect(EffectType.Slowness, (byte)cfg.CarrySlowness, 0f);
            RustPlayer.Play(cfg.AudioSounds.BodytakerTake, p.Position);
        }

        private Ragdoll FindDoll(Player p)
        {
            Transform cam = p.CameraTransform;
            Ragdoll best = null;
            float score = 0.9f;
            foreach (Ragdoll r in Ragdoll.List)
            {
                if (IsHeld(r))
                    continue;
                Vector3 to = r.Position - cam.position;
                if (to.sqrMagnitude > cfg.GrabDistance * cfg.GrabDistance)
                    continue;
                float dot = Vector3.Dot(cam.forward, to.normalized);
                if (dot > score)
                {
                    score = dot;
                    best = r;
                }
            }
            return best;
        }

        private bool IsHeld(Ragdoll r)
        {
            foreach (Carry c in held.Values)
                if (c.Doll == r)
                    return true;
            return false;
        }

        private IEnumerator<float> Tick()
        {
            for (; ; )
            {
                yield return Timing.WaitForSeconds(0.1f);
                if (!EntryPoint.Working)
                    continue;
                foreach (Player p in new List<Player>(held.Keys))
                {
                    Carry st = held[p];
                    if (!p.IsConnected || !p.IsAlive || (!st.Hidden && st.Doll == null))
                    {
                        Release(p, false);
                        continue;
                    }
                    if (st.Throwing || st.Hidden)
                        continue;
                    Transform cam = p.CameraTransform;
                    Vector3 want = cam.position + cam.forward * st.Hold + Vector3.down * 0.35f;
                    st.Smooth = Vector3.Lerp(st.Smooth, want, cfg.CarrySmoothing);
                    Reposition(st, cam);
                    float walked = Vector3.Distance(p.Position, st.StepMark);
                    if (walked >= 1f)
                    {
                        st.StepMark = p.Position;
                        p.Stamina = Mathf.Clamp01(p.Stamina - cfg.StaminaPerMeter / 100f);
                    }
                }
            }
        }

        private void Reposition(Carry st, Transform cam)
        {
            Vector3 flat = cam.forward;
            flat.y = 0f;
            if (flat.sqrMagnitude < 0.001f)
                flat = Vector3.forward;
            Quaternion rot = Quaternion.LookRotation(flat.normalized, Vector3.up);
            RagdollData data = new RagdollData(st.Info.OwnerHub, st.Info.Handler, st.Info.RoleType, new RelativePosition(st.Smooth), rot, st.Info.Nickname, st.Info.CreationTime);
            Ragdoll swapped = Ragdoll.CreateAndSpawn(data);
            foreach (Rigidbody rb in swapped.GameObject.GetComponentsInChildren<Rigidbody>())
            {
                rb.useGravity = false;
                rb.velocity = Vector3.zero;
            }
            st.Doll.Destroy();
            st.Doll = swapped;
        }

        private bool CanThrow(Player p)
        {
            return !throwAt.TryGetValue(p, out float t) || Time.time >= t;
        }

        private void StartThrow(Player p, Carry st)
        {
            st.Throwing = true;
            throwAt[p] = Time.time + cfg.ThrowCooldown;
            p.EnableEffect(EffectType.Slowness, (byte)cfg.ThrowSlowness, 0f);
            RustPlayer.Play(cfg.AudioSounds.BodytakerThrow, p.Position);
            Timing.CallDelayed(cfg.ThrowDelay, () => FinishThrow(p, st));
        }

        private void FinishThrow(Player p, Carry st)
        {
            if (!held.TryGetValue(p, out Carry cur) || cur != st)
                return;
            held.Remove(p);
            p.DisableEffect(EffectType.Slowness);
            p.Stamina = Mathf.Clamp01(p.Stamina - cfg.ThrowStamina / 100f);
            if (st.Doll == null)
                return;
            Transform cam = p.CameraTransform;
            Vector3 kick = (cam.forward + Vector3.up * 0.25f).normalized * cfg.ThrowForce;
            foreach (Rigidbody rb in st.Doll.GameObject.GetComponentsInChildren<Rigidbody>())
            {
                rb.useGravity = true;
                rb.velocity = kick;
            }
        }

        private void Release(Player p, bool sound)
        {
            if (!held.TryGetValue(p, out Carry st))
                return;
            held.Remove(p);
            p.DisableEffect(EffectType.Slowness);
            if (st.Hidden)
            {
                Vector3 flat = p.CameraTransform.forward;
                flat.y = 0f;
                if (flat.sqrMagnitude < 0.001f)
                    flat = Vector3.forward;
                flat.Normalize();
                RagdollData data = new RagdollData(st.Info.OwnerHub, st.Info.Handler, st.Info.RoleType, new RelativePosition(p.Position + flat * 0.7f + Vector3.up * 0.2f), Quaternion.LookRotation(flat, Vector3.up), st.Info.Nickname, st.Info.CreationTime);
                Ragdoll.CreateAndSpawn(data);
            }
            else if (st.Doll != null)
            {
                foreach (Rigidbody rb in st.Doll.GameObject.GetComponentsInChildren<Rigidbody>())
                    rb.useGravity = true;
            }
            if (sound)
                RustPlayer.Play(cfg.AudioSounds.BodytakerDrop, p.Position);
        }
    }
}