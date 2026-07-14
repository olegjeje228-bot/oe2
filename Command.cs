using CommandSystem;
using Exiled.Permissions.Extensions;
using MEC;
using System;
using System.Linq;
using Exiled.API.Features;

namespace EventPlugin
{
    [CommandHandler(typeof(RemoteAdminCommandHandler))]
    public class EventCommand : ICommand
    {
        public string Command => "evt";
        public string[] Aliases { get; } = { "eventtoggle" };
        public string Description => "Управление ивентом. (evt [prepare/start/stop] [RP Уровень] [Название ивента])";

        public bool Execute(ArraySegment<string> arguments, ICommandSender sender, out string response)
        {
            if (!((CommandSender)sender).CheckPermission("ev.command"))
            {
                response = "\n<size=30><align=center><color=#FF0000><b>❌ У вас нет прав для этой команды.</b></color></align></size>";
                return false;
            }

            string subcommand = arguments.Count > 0 ? arguments.Array[arguments.Offset].ToLower() : "";

            if (subcommand == "prepare" || subcommand == "подготовка")
            {
                if (EventAnnounce.EventMode)
                {
                    response = "\n<size=30><align=center><color=#2196F3><b>❌ Ивент уже запущен! Подготовка невозможна.</b></color></align></size>";
                    return false;
                }

                EventAnnounce.PreparedMaster = ((CommandSender)sender).Nickname;
                EventAnnounce.PreparedRP = arguments.Count > 1 ? arguments.Array[arguments.Offset + 1] : "Не указано";
                EventAnnounce.PreparedName = arguments.Count > 2 ? string.Join(" ", arguments.Array.Skip(arguments.Offset + 2).Take(arguments.Count - 2)) : "Не указано";

                EventAnnounce.EventPrepared = true;
                EventAnnounce.PreparationStartTime = DateTime.Now;
                EventAnnounce.PreparationTime = new TimeSpan(0, 0, 0);

                response = "\n<size=30><align=center><color=#2196F3><b>⚡ Подготовка ивента начата!</b></color></align></size>"
                    + "\n<size=24><align=center><color=#00FF00>👤 <b>Проводящий:</b> " + EventAnnounce.PreparedMaster + "</color></align></size>"
                    + "\n<size=24><align=center><color=#FFD700>⭐ <b>RP:</b> " + EventAnnounce.PreparedRP + "</color></align></size>"
                    + "\n<size=24><align=center><color=#FF69B4>🎮 <b>Название:</b> " + EventAnnounce.PreparedName + "</color></align></size>";

                if (EventAnnounce.plugin.Config.EnableWebhook)
                    WebhookSender.SendPrepare(EventAnnounce.PreparedMaster, EventAnnounce.PreparedRP, EventAnnounce.PreparedName, Player.List.Count(), EventAnnounce.plugin.Config.WebhookUrl, EventAnnounce.StartAdminSteamId);

                return true;
            }

            if (subcommand == "start" || subcommand == "старт")
            {
                if (EventAnnounce.EventMode)
                {
                    response = "\n<size=30><align=center><color=#2196F3><b>❌ Ивент уже запущен!</b></color></align></size>";
                    return false;
                }

                if (EventAnnounce.EventPrepared)
                {
                    EventAnnounce.EventMaster = EventAnnounce.PreparedMaster;
                    EventAnnounce.EventRP = EventAnnounce.PreparedRP;
                    EventAnnounce.EventName = EventAnnounce.PreparedName;
                }
                else
                {
                    EventAnnounce.EventMaster = ((CommandSender)sender).Nickname;
                    EventAnnounce.EventRP = arguments.Count > 1 ? arguments.Array[arguments.Offset + 1] : "RP не указано";
                    EventAnnounce.EventName = arguments.Count > 2 ? string.Join(" ", arguments.Array.Skip(arguments.Offset + 2).Take(arguments.Count - 2)) : "Название не указано";
                }

                EventAnnounce.EventPrepared = false;
                EventAnnounce.EventMode = true;
                EventAnnounce.StartAdminNick = ((CommandSender)sender).Nickname;
                EventAnnounce.StartAdminSteamId = ((CommandSender)sender).SenderId;
                EventAnnounce.StartPlayerCount = Player.List.Count();
                EventAnnounce.EventStartTime = DateTime.Now;

                TimeSpan? prepTime = null;
                if (EventAnnounce.PreparationStartTime != default(DateTime))
                {
                    prepTime = EventAnnounce.EventStartTime - EventAnnounce.PreparationStartTime;
                    EventAnnounce.PreparationStartTime = default(DateTime);
                }

                EventAnnounce.time = new TimeSpan(0, 0, 0); 
                EventAnnounce.PreparationTime = new TimeSpan(0, 0, 0);

                int prepSeconds = prepTime.HasValue ? (int)prepTime.Value.TotalSeconds : 0;
                string prepTimeStr = prepTime.HasValue ? $"\n<size=24><align=center><color=#FFD700>⏱️ <b>Время подготовки:</b> {(prepSeconds / 60)}:{(prepSeconds % 60):D2}</color></align></size>" : "";

                response = "\n<size=40><align=center><color=#2196F3><b>🏁 Ивент начался!</b></color></align></size>"
                    + prepTimeStr
                    + "\n<size=24><align=center><color=#00FF00>👤 <b>Проводящий:</b> " + EventAnnounce.EventMaster + "</color></align></size>"
                    + "\n<size=24><align=center><color=#FFD700>⭐ <b>RP:</b> " + EventAnnounce.EventRP + "</color></align></size>"
                    + "\n<size=24><align=center><color=#FF69B4>🎮 <b>Название:</b> " + EventAnnounce.EventName + "</color></align></size>";

                if (EventAnnounce.plugin.Config.EnableWebhook)
                    WebhookSender.SendStart(EventAnnounce.EventMaster, EventAnnounce.EventRP, EventAnnounce.EventName, EventAnnounce.StartPlayerCount, EventAnnounce.StartAdminNick, EventAnnounce.plugin.Config.WebhookUrl, EventAnnounce.plugin.Config.DiscordRolePing, prepTime);

                string ServerName = Server.Name;
                EventAnnounce.OriginalServerName = ServerName;
                Server.Name = $"{ServerName}\n[{EventAnnounce.EventName} | РП: {EventAnnounce.EventRP}]";

                return true;
            }

            if (subcommand == "stop" || subcommand == "стоп")
            {
                if (!EventAnnounce.EventMode)
                {
                    response = "\n<size=30><align=center><color=#2196F3><b>❌ Ивент не запущен!</b></color></align></size>";
                    return false;
                }

                string master = string.IsNullOrWhiteSpace(EventAnnounce.EventMaster) || EventAnnounce.EventMaster == "Не указано" ? ((CommandSender)sender).Nickname : EventAnnounce.EventMaster;
                string rp = string.IsNullOrWhiteSpace(EventAnnounce.EventRP) || EventAnnounce.EventRP == "Не указано" ? "RP не указано" : EventAnnounce.EventRP;
                string name = string.IsNullOrWhiteSpace(EventAnnounce.EventName) || EventAnnounce.EventName == "Не указано" ? "Название не указано" : EventAnnounce.EventName;

                EventAnnounce.EventMode = false;
                EventAnnounce.EventPrepared = false;
                EventAnnounce.PreparationStartTime = default(DateTime);
                EventAnnounce.PreparationTime = new TimeSpan(0, 0, 0);

                string stopNick = ((CommandSender)sender).Nickname;
                string stopSteamId = ((CommandSender)sender).SenderId;

                response = "\n<size=30><align=center><color=#2196F3><b>🏁 Ивент окончен!</b></color></align></size>"
                    + "\n<size=24><align=center><color=#00FF00>👤 <b>Проводящий:</b> " + master + "</color></align></size>"
                    + "\n<size=24><align=center><color=#FFD700>⭐ <b>RP:</b> " + rp + "</color></align></size>"
                    + "\n<size=24><align=center><color=#FF69B4>🎮 <b>Название:</b> " + name + "</color></align></size>";

                if (EventAnnounce.plugin.Config.EnableWebhook)
                    WebhookSender.SendStop(master, rp, name, EventAnnounce.StartPlayerCount, Player.List.Count(), EventAnnounce.StartAdminNick, stopNick, (DateTime.Now - EventAnnounce.EventStartTime), EventAnnounce.plugin.Config.WebhookUrl);

                EventAnnounce.EventRP = "Не указано";
                EventAnnounce.EventName = "Не указано";
                EventAnnounce.EventMaster = "Не указано";
                EventAnnounce.time = new TimeSpan(0, 0, 0);

                if (EventAnnounce.OriginalServerName != null)
                {
                    Server.Name = EventAnnounce.OriginalServerName;
                    EventAnnounce.OriginalServerName = null; 
                }

                return true;
            }

            response = "\n<size=30><align=center><color=#2196F3><b>Использование:</b> evt [prepare/start/stop] [RP Уровень] [Название]</color></align></size>";
            return false;
        }
    }
}