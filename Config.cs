using System.Collections.Generic;
using System.ComponentModel;
using Exiled.API.Interfaces;

namespace EventPlugin
{
    public class Config : IConfig
    {
        [Description("Включен ли плагин или нет.")]
        public bool IsEnabled { get; set; } = true;

        [Description("Режим отладки.")]
        public bool Debug { get; set; } = false;

        [Description("Ивент закончится, когда закончится раунд?")]
        public bool RoundDependence { get; set; } = true;

        [Description("URL Discord Webhook для отправки сообщений о начале/окончании ивента.")]
        public string WebhookUrl { get; set; } = "";

        [Description("Включить отправку сообщений в Discord Webhook?")]
        public bool EnableWebhook { get; set; } = true;

        [Description("ID или @упоминание роли для пинга при старте ивента.")]
        public string DiscordRolePing { get; set; } = "";

        [Description("Ссылка на сайт для плейсхолдера {site_link} в HUD.")]
        public string SiteLink { get; set; } = "inferno.com";

        [Description("Частота обновления HUD (в секундах).")]
        public float HudUpdateInterval { get; set; } = 1f;

        [Description("Шаблон отображения активного ивента.")]
        public string EventHintTemplate { get; set; } = "\n\n\n\n\n\n\n<align=right><size=90%><color=#FFD700>🎉 Идет ивент</color></size>\n<size=70%><color=#00FF00>👤 Проводит: {master}</color>\n<color=#2196F3>{rp_icon} РП: {rp}</color>\n<color=#FF69B4>🎮 Ивент: {name}</color>\n<color=#FF4500>⏰ {time}</color></size></align>";

        [Description("Шаблон отображения подготовки ивента.")]
        public string PreparationHintTemplate { get; set; } = "\n\n\n\n\n\n\n<align=right><size=90%><color=#FFD700>⚡ Подготовка ивента</color></size>\n<size=70%><color=#00FF00>👤 Проводит: {master}</color>\n<color=#2196F3>★ РП: {rp}</color>\n<color=#FF69B4>🎮 Название: {name}</color>\n<color=#FF4500>⏰ {time}</color></size></align>";

        [Description("Настройки HUD для НАБЛЮДАТЕЛЕЙ (подробный интерфейс). PosX - отступ слева в процентах, PosY - высота в em.")]
        public List<HudElement> SpectatorHudElements { get; set; } = new List<HudElement>
        {
            new HudElement { IsEnabled = true, Text = "<align=right><b><color=#FF0000>[R</color><color=#0000FF>U</color><color=#FF0000>S]</color> <color=#800080>Inferno</color> Project - Events</b></align>", PosX = 0f, PosY = 35f },
            new HudElement { IsEnabled = true, Text = "<align=right>Сайт: <b><color=#00FFFF>{site_link}</color></b></align>", PosX = 0f, PosY = 33f },
            new HudElement { IsEnabled = true, Text = "<align=right>ID: {id} | {name_format}</align>", PosX = 0f, PosY = 31f },
            new HudElement { IsEnabled = true, Text = "<align=right>Класс: {class_format}</align>", PosX = 0f, PosY = 29f }
        };

        [Description("Настройки HUD для ЖИВЫХ ИГРОКОВ (минималистичный интерфейс).")]
        public List<HudElement> AliveHudElements { get; set; } = new List<HudElement>
        {
            new HudElement { IsEnabled = true, Text = "<align=right><b><color=#800080>Inferno</color> Project</b></align>", PosX = 0f, PosY = 35f }
        };
    }

    public class HudElement
    {
        public bool IsEnabled { get; set; } = true;
        public string Text { get; set; } = "";
        public float PosX { get; set; } = 0f;
        public float PosY { get; set; } = 0f;
    }
}