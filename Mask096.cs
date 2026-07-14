using System.Collections.Generic;
using Exiled.API.Enums;
using Exiled.API.Features;
using Exiled.API.Features.Core.UserSettings;
using Exiled.API.Features.Spawn;
using Exiled.API.Features.Toys;
using Exiled.CustomItems.API.Features;
using MEC;
using PlayerRoles;
using UnityEngine;
using PlayerEvents = Exiled.Events.Handlers.Player;
using Scp096Events = Exiled.Events.Handlers.Scp096;

namespace Bodytaker
{
    public class Mask096 : CustomItem
    {
        public override uint Id { get; set; } = 501;
        public override string Name { get; set; } = "Маска 096";
        public override string Description { get; set; } = "Надевается на голову 096.";
        public override float Weight { get; set; } = 0.6f;
        public override ItemType Type { get; set; } = ItemType.KeycardJanitor;
        public override Vector3 Scale { get; set; } = new Vector3(5f, 25f, 10f);
        public override SpawnProperties SpawnProperties { get; set; } = new SpawnProperties();

        private readonly Dictionary<Player, MaskState> masked = new Dictionary<Player, MaskState>();
        private readonly HashSet<Player> putting = new HashSet<Player>();
        private KeybindSetting maskKey;

        private class MaskState
        {
            public Primitive Cube;
            public CoroutineHandle Follow;
        }

        public void Hook()
        {
            Config cfg = EntryPoint.Instance.Config;
            maskKey = new KeybindSetting(cfg.MaskKeybindId, "Надеть маску 096", KeyCode.E, true, false, string.Empty, byte.MaxValue, null, OnMaskKey);
            SettingBase.Register(new SettingBase[] { maskKey }, HasMask);
            PlayerEvents.ItemAdded += OnItemAdded;
            PlayerEvents.Hurting += OnHurting;
            Scp096Events.AddingTarget += OnAddingTarget;
        }

        public void Unhook()
        {
            Scp096Events.AddingTarget -= OnAddingTarget;
            PlayerEvents.Hurting -= OnHurting;
            PlayerEvents.ItemAdded -= OnItemAdded;
            foreach (Player scp in new List<Player>(masked.Keys))
                RemoveMask(scp, false);
        }

        public bool TryUse(Player p, out string reason)
        {
            if (!EntryPoint.Working)
            {
                reason = "Плагин отключен.";
                return false;
            }
            if (p == null || !p.IsAlive)
            {
                reason = "Недоступно.";
                return false;
            }
            if (!HasMask(p))
            {
                reason = "Нет маски в инвентаре.";
                return false;
            }
            if (putting.Contains(p))
            {
                reason = "Маска уже надевается.";
                return false;
            }
            Player scp = FindDocile096(p);
            if (scp == null)
            {
                reason = "Рядом нет спокойного 096.";
                return false;
            }
            if (!HasHelper(p, scp))
            {
                reason = "Нужен второй игрок рядом, чтобы держать 096.";
                return false;
            }
            Config cfg = EntryPoint.Instance.Config;
            putting.Add(p);
            RustPlayer.Play(cfg.AudioSounds.Mask096Sound, scp.Position);
            Timing.CallDelayed(cfg.MaskPutTime, () =>
            {
                putting.Remove(p);
                if (!p.IsConnected || !p.IsAlive || !scp.IsConnected || !scp.IsAlive)
                    return;
                if (masked.ContainsKey(scp) || !HasMask(p) || IsEnraged(scp))
                    return;
                if (Vector3.Distance(p.Position, scp.Position) > 4f)
                    return;
                TakeItem(p);
                PutMask(scp);
            });
            reason = string.Empty;
            return true;
        }

        private bool HasMask(Player p)
        {
            foreach (Exiled.API.Features.Items.Item item in p.Items)
                if (Check(item))
                    return true;
            return false;
        }

        private bool HasHelper(Player p, Player scp)
        {
            foreach (Player other in Player.List)
            {
                if (other == p || other == scp || !other.IsAlive)
                    continue;
                if (Vector3.Distance(other.Position, scp.Position) <= 3f)
                    return true;
            }
            return false;
        }

        private void OnItemAdded(Exiled.Events.EventArgs.Player.ItemAddedEventArgs ev)
        {
            if (ev.Player != null && Check(ev.Item))
                SettingBase.SendToPlayer(ev.Player);
        }

        private void OnMaskKey(Player p, SettingBase raw)
        {
            if (!(raw is KeybindSetting kb) || !kb.IsPressed)
                return;
            TryUse(p, out _);
        }

        private Player FindDocile096(Player p)
        {
            foreach (Player other in Player.List)
            {
                if (other == p || other.Role.Type != RoleTypeId.Scp096)
                    continue;
                if (Vector3.Distance(other.Position, p.Position) > 3f)
                    continue;
                if (IsEnraged(other) || masked.ContainsKey(other))
                    continue;
                return other;
            }
            return null;
        }

        private bool IsEnraged(Player scp)
        {
            return scp.Role is Exiled.API.Features.Roles.Scp096Role r && r.RageState != PlayerRoles.PlayableScps.Scp096.Scp096RageState.Docile;
        }

        private void TakeItem(Player p)
        {
            foreach (Exiled.API.Features.Items.Item item in new List<Exiled.API.Features.Items.Item>(p.Items))
            {
                if (Check(item))
                {
                    p.RemoveItem(item);
                    return;
                }
            }
        }

        private void PutMask(Player scp)
        {
            Primitive cube = Primitive.Create(PrimitiveType.Cube);
            cube.Collidable = false;
            cube.Scale = new Vector3(0.3f, 0.35f, 0.35f);
            cube.Color = new Color(0.92f, 0.9f, 0.85f);
            MaskState st = new MaskState { Cube = cube };
            st.Follow = Timing.RunCoroutine(FollowHead(scp, st));
            masked[scp] = st;
        }

        private IEnumerator<float> FollowHead(Player scp, MaskState st)
        {
            for (; ; )
            {
                yield return Timing.WaitForSeconds(1f / 15f);
                if (!scp.IsConnected || !scp.IsAlive)
                {
                    RemoveMask(scp, false);
                    yield break;
                }
                Transform cam = scp.CameraTransform;
                st.Cube.Position = cam.position + cam.forward * 0.15f;
                st.Cube.Rotation = cam.rotation;
            }
        }

        private void RemoveMask(Player scp, bool torn)
        {
            if (!masked.TryGetValue(scp, out MaskState st))
                return;
            masked.Remove(scp);
            Timing.KillCoroutines(st.Follow);
            st.Cube?.Destroy();
            if (!torn)
                return;
            RustPlayer.Play(EntryPoint.Instance.Config.AudioSounds.Mask096Remove, scp.Position);
            if (Get(503) is TornMask096 tornItem)
                tornItem.Spawn(scp.Position + Vector3.up * 0.5f);
        }

        private void OnAddingTarget(Exiled.Events.EventArgs.Scp096.AddingTargetEventArgs ev)
        {
            if (ev.Player != null && masked.ContainsKey(ev.Player))
                ev.IsAllowed = false;
        }

        private void OnHurting(Exiled.Events.EventArgs.Player.HurtingEventArgs ev)
        {
            if (ev.Player == null || !masked.ContainsKey(ev.Player))
                return;
            if (!(ev.DamageHandler.Base is PlayerStatsSystem.FirearmDamageHandler))
                return;
            RemoveMask(ev.Player, true);
        }
    }
}