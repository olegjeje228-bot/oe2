using System;
using CommandSystem;
using Exiled.API.Features;
using Exiled.CustomItems.API.Features;

namespace Bodytaker
{
    [CommandHandler(typeof(ClientCommandHandler))]
    public class Mask096Command : ICommand
    {
        public string Command => "096mask";
        public string[] Aliases => Array.Empty<string>();
        public string Description => "Надеть маску на 096.";

        public bool Execute(ArraySegment<string> arguments, ICommandSender sender, out string response)
        {
            Player p = Player.Get(sender);
            if (p == null)
            {
                response = "Команда только для игроков.";
                return false;
            }
            if (arguments.Count < 1 || arguments.At(0).ToLowerInvariant() != "use")
            {
                response = "Использование: .096mask use";
                return false;
            }
            if (!(CustomItem.Get(501) is Mask096 mask))
            {
                response = "Маска не зарегистрирована.";
                return false;
            }
            if (!mask.TryUse(p, out string why))
            {
                response = why;
                return false;
            }
            response = "Надеваем маску...";
            return true;
        }
    }
}