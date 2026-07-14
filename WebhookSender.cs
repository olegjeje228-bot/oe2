using System;
using System.IO;
using Newtonsoft.Json;
using Exiled.API.Features;

namespace EventPlugin
{
    public static class WebhookSender
    {
        // Файл будет создаваться в корневом каталоге сервера SCP:SL (рядом с LocalAdmin / EXILED)
        private static readonly string FilePath = Path.Combine(Paths.Plugins, "event_webhook.json");

        private static void WriteToFile(object payload)
        {
            try
            {
                string jsonString = JsonConvert.SerializeObject(payload, Formatting.Indented);
                // File.WriteAllText полностью перезаписывает файл, удаляя старое содержимое
                File.WriteAllText(FilePath, jsonString);
            }
            catch (Exception e)
            {
                Log.Error($"[EventPlugin-Bridge] Ошибка записи в файл-мост: {e.Message}");
            }
        }

        public static void SendPrepare(string master, string rp, string name, int players, string url, string steamid)
        {
            var json = new
            {
                type = "prepare",
                webhook_url = url,
                master = master,
                rp = rp,
                name = name,
                players = players,
                steamid = steamid,
                timestamp = DateTime.UtcNow.ToString("o") // Для отслеживания уникальности
            };
            WriteToFile(json);
        }

        public static void SendStart(string master, string rp, string name, int players, string adminNick, string url, string rolePing, TimeSpan? preparationTime)
        {
            string prepStr = "0:00";
            if (preparationTime.HasValue)
            {
                prepStr = preparationTime.Value.TotalHours >= 1 ?
                    string.Format("{0}:{1:D2}:{2:D2}", (int)preparationTime.Value.TotalHours, preparationTime.Value.Minutes, preparationTime.Value.Seconds) :
                    string.Format("{0}:{1:D2}", (int)preparationTime.Value.TotalMinutes, preparationTime.Value.Seconds);
            }

            var json = new
            {
                type = "start",
                webhook_url = url,
                role_ping = rolePing,
                master = master,
                rp = rp,
                name = name,
                players = players,
                admin_nick = adminNick,
                prep_time = prepStr,
                timestamp = DateTime.UtcNow.ToString("o")
            };
            WriteToFile(json);
        }

        public static void SendStop(string master, string rp, string name, int startPlayers, int stopPlayers, string startNick, string stopNick, TimeSpan duration, string url)
        {
            string durationStr = duration.TotalHours >= 1 ?
                string.Format("{0}:{1:D2}:{2:D2}", (int)duration.TotalHours, duration.Minutes, duration.Seconds) :
                string.Format("{0}:{1:D2}", (int)duration.TotalMinutes, duration.Seconds);

            var json = new
            {
                type = "stop",
                webhook_url = url,
                master = master,
                rp = rp,
                name = name,
                start_players = startPlayers,
                stop_players = stopPlayers,
                start_nick = startNick,
                stop_nick = stopNick,
                duration = durationStr,
                timestamp = DateTime.UtcNow.ToString("o")
            };
            WriteToFile(json);
        }
    }
}