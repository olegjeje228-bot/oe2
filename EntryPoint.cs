using System;
using Exiled.API.Features;
using Exiled.CustomItems.API;

namespace Bodytaker
{
    public class EntryPoint : Plugin<Config>
    {
        public override string Name => "bodytaker";
        public override string Author => "rust";
        public override Version Version => new Version(1, 0, 0);
        public override Version RequiredExiledVersion => new Version(9, 14, 2);

        public static EntryPoint Instance;
        public static bool Working = true;
        public static bool StaticCarry = false;

        internal CarryLogic carry;
        internal Encryptor096 glasses;
        internal Mask096 mask;
        internal TornMask096 torn;
        internal Minigun minigun;

        public override void OnEnabled()
        {
            Instance = this;
            Working = true;

            RustPlayer.Init(Config);

            carry = new CarryLogic(Config);
            carry.Hook();

            glasses = new Encryptor096();
            glasses.Register();

            torn = new TornMask096();
            torn.Register();

            mask = new Mask096();
            mask.Register();
            mask.Hook();

            minigun = new Minigun();
            minigun.Register();

            base.OnEnabled();
        }

        public override void OnDisabled()
        {
            mask.Unhook();
            minigun.Unregister();
            mask.Unregister();
            torn.Unregister();
            glasses.Unregister();

            carry.Unhook();
            carry = null;

            RustPlayer.Shutdown();

            Instance = null;
            base.OnDisabled();
        }
    }
}