using Exiled.API.Features.Spawn;
using Exiled.CustomItems.API.Features;
using UnityEngine;

namespace Bodytaker
{
    public class TornMask096 : CustomItem
    {
        public override uint Id { get; set; } = 503;
        public override string Name { get; set; } = "Порванная маска 096";
        public override string Description { get; set; } = "Порванная маска 096.";
        public override float Weight { get; set; } = 0.6f;
        public override ItemType Type { get; set; } = ItemType.KeycardJanitor;
        public override Vector3 Scale { get; set; } = new Vector3(5f, 25f, 10f);
        public override SpawnProperties SpawnProperties { get; set; } = new SpawnProperties();
    }
}