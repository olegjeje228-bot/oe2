using Exiled.API.Enums;
using Exiled.API.Features.Spawn;
using Exiled.CustomItems.API.Features;
using Exiled.Events.EventArgs.Player;
using UnityEngine;

namespace Bodytaker
{
    public class Minigun : CustomWeapon
    {
        public override uint Id { get; set; } = 502;
        public override string Name { get; set; } = "Миниган";
        public override string Description { get; set; } = "Вы взяли самую быструю пушку в игре.";
        public override float Weight { get; set; } = 25f;
        public override ItemType Type { get; set; } = ItemType.GunLogicer;
        public override SpawnProperties SpawnProperties { get; set; } = new SpawnProperties();
        public override float Damage { get; set; } = 12f;

        public Minigun()
        {
            if (EntryPoint.Instance != null)
                Damage = EntryPoint.Instance.Config.MinigunDamage;
        }

        protected override void OnShot(ShotEventArgs ev)
        {
            if (ev.Target != null)
                ev.Target.Hurt(Damage, DamageType.Logicer);
            RustPlayer.Play(EntryPoint.Instance.Config.AudioSounds.MinigunSound, ev.Player.Position);
            base.OnShot(ev);
        }
    }
}