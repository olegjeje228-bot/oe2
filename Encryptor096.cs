using System.Collections.Generic;
using Exiled.API.Enums;
using Exiled.API.Features;
using Exiled.API.Features.Spawn;
using Exiled.CustomItems.API.Features;
using Exiled.Events.EventArgs.Player;
using Exiled.Events.EventArgs.Scp096;
using MEC;

namespace Bodytaker
{
    public class Encryptor096 : CustomItem
    {
        public override uint Id { get; set; } = 500;
        public override string Name { get; set; } = "Шифратор 096";
        public override string Description { get; set; } = "Шифрирует лицо 096, не давая заагриться на него.";
        public override float Weight { get; set; } = 0.4f;
        public override ItemType Type { get; set; } = ItemType.SCP1344;
        public override SpawnProperties SpawnProperties { get; set; } = new SpawnProperties();

        internal static readonly HashSet<Player> Wearing = new HashSet<Player>();

        private Config cfg => EntryPoint.Instance.Config;

        protected override void SubscribeEvents()
        {
            Exiled.Events.Handlers.Player.UsedItem += Used;
            Exiled.Events.Handlers.Player.ItemRemoved += Removed;
            Exiled.Events.Handlers.Player.Died += Died;
            Exiled.Events.Handlers.Player.ChangingRole += RoleChange;
            Exiled.Events.Handlers.Scp096.AddingTarget += Target;
            base.SubscribeEvents();
        }

        protected override void UnsubscribeEvents()
        {
            Exiled.Events.Handlers.Player.UsedItem -= Used;
            Exiled.Events.Handlers.Player.ItemRemoved -= Removed;
            Exiled.Events.Handlers.Player.Died -= Died;
            Exiled.Events.Handlers.Player.ChangingRole -= RoleChange;
            Exiled.Events.Handlers.Scp096.AddingTarget -= Target;
            Wearing.Clear();
            base.UnsubscribeEvents();
        }

        private void Used(UsedItemEventArgs ev)
        {
            if (!Check(ev.Item))
                return;

            Player p = ev.Player;
            Timing.CallDelayed(cfg.GlassesEquipDelay, () =>
            {
                if (p == null || !p.IsAlive)
                    return;

                p.DisableEffect(EffectType.Scp1344);
                p.EnableEffect(EffectType.Blinded, cfg.GlassesBlindness);
                Wearing.Add(p);
                RustPlayer.PlayOn(cfg.AudioSounds.GlassesOn, p);
            });
        }

        private void TakeAway(Player p)
        {
            if (!Wearing.Remove(p))
                return;

            p.DisableEffect(EffectType.Blinded);
            p.DisableEffect(EffectType.Scp1344);
        }

        private void Removed(ItemRemovedEventArgs ev)
        {
            if (Check(ev.Item))
                TakeAway(ev.Player);
        }

        private void Died(DiedEventArgs ev) => TakeAway(ev.Player);

        private void RoleChange(ChangingRoleEventArgs ev) => TakeAway(ev.Player);

        private void Target(AddingTargetEventArgs ev)
        {
            if (ev.Target != null && Wearing.Contains(ev.Target))
                ev.IsAllowed = false;
        }
    }
}