using System.ComponentModel;
using Exiled.API.Interfaces;

namespace Bodytaker
{
    public class SoundEntry
    {
        public string File { get; set; } = "soundname.ogg";
        public float Speed { get; set; } = 1f;
        public float Volume { get; set; } = 1f;

        [Description("метры")]
        public float Range { get; set; } = 15f;

        public bool Spatial { get; set; } = true;
    }

    public class AudioSoundsSection
    {
        public SoundEntry BodytakerTake { get; set; } = new SoundEntry { File = "bodytaker_take.ogg" };
        public SoundEntry BodytakerDrop { get; set; } = new SoundEntry { File = "bodytaker_drop.ogg" };
        public SoundEntry BodytakerThrow { get; set; } = new SoundEntry { File = "bodytaker_throw.ogg" };
        public SoundEntry GlassesOn { get; set; } = new SoundEntry { File = "glasses_on.ogg", Range = 8f };

        [Description("звук 096 маски")]
        public SoundEntry Mask096Sound { get; set; } = new SoundEntry { File = "096mask.ogg", Range = 20f };

        public SoundEntry Mask096Remove { get; set; } = new SoundEntry { File = "096mask_remove.ogg", Range = 20f };
        public SoundEntry MinigunSound { get; set; } = new SoundEntry { File = "minigun.ogg", Range = 25f };
    }

    public class Config : IConfig
    {
        public bool IsEnabled { get; set; } = true;
        public bool Debug { get; set; } = false;

        [Description("папка откуда rustplayer грузит ogg файлы, кидать сконверченные под 48000hz mono")]
        public string AudioFolder { get; set; } = "bodytaker_audio";

        public int CarryKeybindId { get; set; } = 4501;
        public int MaskKeybindId { get; set; } = 4503;

        [Description("с какого расстояния можно взять труп")]
        public float GrabDistance { get; set; } = 3f;

        public byte CarrySlowness { get; set; } = 45;

        [Description("процент стамины за каждый метр переноски")]
        public float StaminaPerMeter { get; set; } = 5f;

        public float ThrowDelay { get; set; } = 1f;
        public float ThrowCooldown { get; set; } = 5f;
        public byte ThrowSlowness { get; set; } = 95;

        [Description("процент стамины который снимается после броска")]
        public float ThrowStamina { get; set; } = 50f;

        public float ThrowForce { get; set; } = 10f;

        [Description("коэффициент сглаживания переноски трупа (0.1 — резиновый, 1 — жёстко)")]
        public float CarrySmoothing { get; set; } = 0.35f;

        [Description("дистанция удержания трупа перед камерой")]
        public float CarryHoldDistance { get; set; } = 1.5f;

        [Description("минимальная дистанция удержания трупа (зум колёсиком)")]
        public float CarryMinDistance { get; set; } = 0.2f;

        [Description("максимальная дистанция удержания трупа (зум колёсиком)")]
        public float CarryMaxDistance { get; set; } = 2f;

        [Description("шаг зума за один щелчок колёсика")]
        public float ZoomStep { get; set; } = 0.15f;

        [Description("радиус щита трупом (пули в эту зону блокируются)")]
        public float ShieldRadius { get; set; } = 0.6f;

        public byte StaticSlowness { get; set; } = 50;

        public byte GlassesBlindness { get; set; } = 45;

        [Description("задержка перед тем как эффект от очков реально применится")]
        public float GlassesEquipDelay { get; set; } = 0.4f;

        [Description("сколько секунд надевается маска на 096")]
        public float MaskPutTime { get; set; } = 10f;

        [Description("урон одной пули минигана, логичер бьет примерно 24, ставь половину")]
        public float MinigunDamage { get; set; } = 12f;

        [Description("rustplayer - Инструкция: все звуки ниже проигрываются через AudioPlayer, у каждого звука file это имя ogg файла из audio_folder, speed скорость, volume громкость, range дальность в метрах, spatial объемный звук или нет")]
        public AudioSoundsSection AudioSounds { get; set; } = new AudioSoundsSection();
    }
}