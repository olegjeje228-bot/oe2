using System;
using CommandSystem;
using Exiled.Permissions.Extensions;

namespace Bodytaker
{
    [CommandHandler(typeof(RemoteAdminCommandHandler))]
    public class ToggleCommand : ICommand
    {
        public string Command => "bodytaker";
        public string[] Aliases => Array.Empty<string>();
        public string Description => "Управление переносом трупов.";

        public bool Execute(ArraySegment<string> arguments, ICommandSender sender, out string response)
        {
            if (!sender.CheckPermission("bodytaker.admin"))
            {
                response = "Недостаточно прав.";
                return false;
            }
            if (arguments.Count >= 1)
            {
                string arg = arguments.At(0).ToLowerInvariant();
                if (arg == "on")
                {
                    EntryPoint.Working = true;
                    response = "Bodytaker включен.";
                    return true;
                }
                if (arg == "off")
                {
                    EntryPoint.Working = false;
                    response = "Bodytaker выключен.";
                    return true;
                }
                if (arg == "mode" && arguments.Count >= 2)
                {
                    string mode = arguments.At(1).ToLowerInvariant();
                    if (mode == "static")
                    {
                        EntryPoint.StaticCarry = true;
                        response = "Режим переноса: static (за спиной).";
                        return true;
                    }
                    if (mode == "dynamic")
                    {
                        EntryPoint.StaticCarry = false;
                        response = "Режим переноса: dynamic.";
                        return true;
                    }
                }
            }
            response = "Использование: bodytaker on/off | bodytaker mode static/dynamic";
            return false;
        }
    }
}