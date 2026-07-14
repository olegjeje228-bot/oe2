using Exiled.API.Features;
using Exiled.Events.EventArgs.Server;
using MEC;
using System;
using System.Collections.Generic;

namespace EventPlugin
{
    public class EventAnnounce : Plugin<Config>
    {
        public override string Prefix => "EventAnnouncement";
        public override string Name => "Event Announcement";
        public override string Author => "Inferno Project";
        public override System.Version Version { get; } = new Version(1, 0, 4);

        public static EventAnnounce plugin;
        public static CoroutineHandle GlobalHintCoroutineHandle;

        public static bool EventMode = false;
        public static string EventMaster = "Не задан";
        public static string EventName = "Не задан";
        public static string EventRP = "Не задан";
        public static TimeSpan time = new TimeSpan(0, 0, 0);
        public static TimeSpan PreparationTime = new TimeSpan(0, 0, 0);
        public static string StartAdminNick = "Не задан";
        public static string StartAdminSteamId = "Не задан";
        public static int StartPlayerCount = 0;
        public static DateTime EventStartTime;
        public static DateTime PreparationStartTime;
        public static string OriginalServerName = null;

        public static bool EventPrepared = false;
        public static string PreparedMaster = "Не задан";
        public static string PreparedRP = "Не задан";
        public static string PreparedName = "Не задан";

        public override void OnEnabled()
        {
            base.OnEnabled();
            plugin = this;
            Exiled.Events.Handlers.Server.RoundEnded += OnEnded;
            GlobalHintCoroutineHandle = Timing.RunCoroutine(GlobalHintCoroutine());
        }

        public static void OnEnded(RoundEndedEventArgs ev)
        {
            if (plugin.Config.RoundDependence && EventMode == true)
            {
                TimeSpan eventDuration = DateTime.Now - EventStartTime;
                int count = Player.List.Count;
                if (plugin.Config.EnableWebhook)
                    WebhookSender.SendStop(EventName, EventRP, EventName, StartPlayerCount, count, StartAdminNick, "Система", eventDuration, plugin.Config.WebhookUrl);

                EventMode = false;
                time = new TimeSpan(0, 0, 0);
                StartAdminNick = "Не задан";
                StartAdminSteamId = "Не задан";
                StartPlayerCount = 0;

                if (OriginalServerName != null)
                {
                    Server.Name = OriginalServerName;
                    OriginalServerName = null;
                }
            }
        }

        private static string GetRPIcon(string rpLevel)
        {
            if (string.IsNullOrEmpty(rpLevel)) return "★";
            switch (rpLevel.ToUpper())
            {
                case "LRP": return "●";
                case "MRP": return "◆";
                case "HRP": return "■";
                case "SRP": return "▲";
                default: return "★";
            }
        }

        private static string WrapText(string text, int maxLineLength, out int lineBreaks)
        {
            lineBreaks = 0;
            if (string.IsNullOrEmpty(text)) return text;

            var result = new System.Text.StringBuilder();
            int currentLineLength = 0;
            bool inTag = false;

            string[] words = text.Split(new[] { ' ' }, StringSplitOptions.None);
            for (int i = 0; i < words.Length; i++)
            {
                string word = words[i];
                int wordVisibleLength = 0;

                foreach (char c in word)
                {
                    if (c == '<') inTag = true;
                    else if (c == '>') inTag = false;
                    else if (!inTag) wordVisibleLength++;
                }

                if (currentLineLength + wordVisibleLength > maxLineLength && currentLineLength > 0)
                {
                    result.Append("\n");
                    lineBreaks++;
                    currentLineLength = 0;
                }
                else if (i > 0)
                {
                    result.Append(" ");
                    currentLineLength++;
                }

                result.Append(word);
                currentLineLength += wordVisibleLength;

                int existingNewlines = word.Split('\n').Length - 1;
                if (existingNewlines > 0)
                {
                    lineBreaks += existingNewlines;
                    string lastPart = word.Substring(word.LastIndexOf('\n') + 1);
                    currentLineLength = 0;
                    inTag = false;
                    foreach (char c in lastPart)
                    {
                        if (c == '<') inTag = true;
                        else if (c == '>') inTag = false;
                        else if (!inTag) currentLineLength++;
                    }
                }
            }

            return result.ToString();
        }

        public static IEnumerator<float> GlobalHintCoroutine()
        {
            while (true)
            {
                yield return Timing.WaitForSeconds(1f);

                if (EventMode) time = time.Add(TimeSpan.FromSeconds(1));
                else if (EventPrepared && !EventMode) PreparationTime = PreparationTime.Add(TimeSpan.FromSeconds(1));

                string eventBlock = "";
                if (EventMode || EventPrepared)
                {
                    bool isRunning = EventMode;
                    string statusText = isRunning ? "🎉 Идет ивент" : "⚡ Подготовка ивента";
                    string master = isRunning ? EventMaster : PreparedMaster;
                    string rp = isRunning ? EventRP : PreparedRP;
                    string name = isRunning ? EventName : PreparedName;
                    TimeSpan currentTime = isRunning ? time : PreparationTime;

                    int isec = (int)currentTime.TotalSeconds % 60;
                    int imin = ((int)currentTime.TotalSeconds / 60) % 60;
                    int ihr = (int)currentTime.TotalSeconds / 3600;
                    string timeStr = ihr > 0 ? $"{ihr:D2}:{imin:D2}:{isec:D2}" : $"{imin:D2}:{isec:D2}";
                    string rp_icon = GetRPIcon(rp);

                    eventBlock = $"\n<size=80%><color=#FFD700>{statusText}</color></size>\n" +
                                 $"<size=60%><color=#00FF00>👤 Проводит: {master}</color>\n" +
                                 $"<color=#2196F3>{rp_icon} Уровень РП: {rp}</color>\n" +
                                 $"<color=#FF69B4>🎮 Ивент: {name}</color>\n" +
                                 $"<color=#FF4500>⏰ {timeStr}</color></size>";
                }

                foreach (Player player in Player.List)
                {
                    string displayNick = !string.IsNullOrEmpty(player.CustomName) ? $"{player.CustomName} ({player.Nickname})" : player.Nickname;

                    int addedLines = 0;
                    string cInfoValue = player.CustomInfo;
                    if (!string.IsNullOrEmpty(cInfoValue))
                    {
                        cInfoValue = WrapText(cInfoValue, 45, out addedLines); 
                    }

                    string displayRole = !string.IsNullOrEmpty(cInfoValue)
                        ? $"{player.Role.Type.ToRussian()} | {cInfoValue}"
                        : player.Role.Type.ToRussian();
                   string serverBlock = $"<align=right><size=65%><b><color=#FFFFFF>[</color><color=#FFFFFF>R</color><color=#0055A4>U</color><color=#D52B1E>S</color><color=#FFFFFF>]</color> <color=#78E7A4>I</color><color=#5CE1E6>n</color><color=#40DBFF>f</color><color=#24D5FF>e</color><color=#08CFFF>r</color><color=#00C3FF>n</color><color=#00B7FF>o</color> <color=#FFB74D>E</color><color=#FF9800>v</color><color=#F57C00>e</color><color=#EF6C00>n</color><color=#E65100>t</color><color=#BF360C>s</color></b>\n" +
                                         $"<color=#d760ff>www.inferno-project.online</color>\n" +
                                         $"<color=#888888>ID:</color> <color=#FFFFFF><b>{player.Id}</b></color>  " +
                                         $"<color=#555555>•</color>  " +
                                         $"<color=#EEEEEE>{displayNick}</color>\n" +
                                         $"<color=#FFFFFF>Класс: {displayRole}</color></size></align>";

                    int baseNewlines = 13;
                    int actualNewlines = Math.Max(0, baseNewlines - addedLines);

                    string fullHint = serverBlock + new string('\n', actualNewlines) + eventBlock;

                    player.ShowHint(fullHint, 1.1f);
                }
            }
        }

        public override void OnDisabled()
        {
            base.OnDisabled();
            plugin = null;
            Exiled.Events.Handlers.Server.RoundEnded -= OnEnded;
            Timing.KillCoroutines(GlobalHintCoroutineHandle);
        }
    }
}