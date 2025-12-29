using System;
using System.Linq;
using CommandSystem;
using Exiled.API.Features;
using Exiled.API.Interfaces;
using RemoteAdmin;

namespace me_do_ooc
{
    public class Plugin : Exiled.API.Features.Plugin<Config>
    {
        public override string Name => "me_do_ooc";
        public override string Author => "cinar";
        public override Version Version => new Version(0, 1, 0);
    }

    public class Config : IConfig
    {
        public bool IsEnabled { get; set; } = true;
        public bool Debug { get; set; } = false;
    }

    internal static class RpUtil
    {
        public static bool TryGetPlayer(ICommandSender sender, out Player player)
        {
            player = null;

            if (sender is PlayerCommandSender pcs)
            {
                player = Player.Get(pcs.ReferenceHub);
                return player != null;
            }

            return false;
        }

        public static string JoinArgs(ArraySegment<string> args)
        {
            // net48 uyumlu
            return string.Join(" ", args.ToArray()).Trim();
        }

        public static bool ValidateText(string text, out string response)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                response = "Usage: <command> <text>";
                return false;
            }

            response = "OK";
            return true;
        }

        public static void SendRp(Player p, string tag, string text)
        {
            // İstersen Map.Broadcast yerine p.ShowHint yapabiliriz.
            Map.Broadcast(4, $"{p.Nickname} ({tag}): {text}");
        }
    }

    // ========== CLIENT CONSOLE (~) ==========
    [CommandHandler(typeof(ClientCommandHandler))]
    public class MeClient : ICommand
    {
        public string Command => "me";
        public string[] Aliases => Array.Empty<string>();
        public string Description => "RP /me command";

        public bool Execute(ArraySegment<string> arguments, ICommandSender sender, out string response)
        {
            if (!RpUtil.TryGetPlayer(sender, out var p))
            {
                response = "Only players can use this.";
                return false;
            }

            var text = RpUtil.JoinArgs(arguments);
            if (!RpUtil.ValidateText(text, out response)) return false;

            RpUtil.SendRp(p, "me", text);
            return true;
        }
    }

    [CommandHandler(typeof(ClientCommandHandler))]
    public class DoClient : ICommand
    {
        public string Command => "do";
        public string[] Aliases => Array.Empty<string>();
        public string Description => "RP /do command";

        public bool Execute(ArraySegment<string> arguments, ICommandSender sender, out string response)
        {
            if (!RpUtil.TryGetPlayer(sender, out var p))
            {
                response = "Only players can use this.";
                return false;
            }

            var text = RpUtil.JoinArgs(arguments);
            if (!RpUtil.ValidateText(text, out response)) return false;

            RpUtil.SendRp(p, "do", text);
            return true;
        }
    }

    [CommandHandler(typeof(ClientCommandHandler))]
    public class OocClient : ICommand
    {
        public string Command => "ooc";
        public string[] Aliases => Array.Empty<string>();
        public string Description => "RP /ooc command";

        public bool Execute(ArraySegment<string> arguments, ICommandSender sender, out string response)
        {
            if (!RpUtil.TryGetPlayer(sender, out var p))
            {
                response = "Only players can use this.";
                return false;
            }

            var text = RpUtil.JoinArgs(arguments);
            if (!RpUtil.ValidateText(text, out response)) return false;

            RpUtil.SendRp(p, "ooc", text);
            return true;
        }
    }

    // ========== REMOTE ADMIN PANEL ==========
    [CommandHandler(typeof(RemoteAdminCommandHandler))]
    public class MeRA : ICommand
    {
        public string Command => "me";
        public string[] Aliases => Array.Empty<string>();
        public string Description => "RP /me (RemoteAdmin)";

        public bool Execute(ArraySegment<string> arguments, ICommandSender sender, out string response)
        {
            if (!RpUtil.TryGetPlayer(sender, out var p))
            {
                response = "Only players can use this.";
                return false;
            }

            var text = RpUtil.JoinArgs(arguments);
            if (!RpUtil.ValidateText(text, out response)) return false;

            RpUtil.SendRp(p, "me", text);
            return true;
        }
    }

    [CommandHandler(typeof(RemoteAdminCommandHandler))]
    public class DoRA : ICommand
    {
        public string Command => "do";
        public string[] Aliases => Array.Empty<string>();
        public string Description => "RP /do (RemoteAdmin)";

        public bool Execute(ArraySegment<string> arguments, ICommandSender sender, out string response)
        {
            if (!RpUtil.TryGetPlayer(sender, out var p))
            {
                response = "Only players can use this.";
                return false;
            }

            var text = RpUtil.JoinArgs(arguments);
            if (!RpUtil.ValidateText(text, out response)) return false;

            RpUtil.SendRp(p, "do", text);
            return true;
        }
    }

    [CommandHandler(typeof(RemoteAdminCommandHandler))]
    public class OocRA : ICommand
    {
        public string Command => "ooc";
        public string[] Aliases => Array.Empty<string>();
        public string Description => "RP /ooc (RemoteAdmin)";

        public bool Execute(ArraySegment<string> arguments, ICommandSender sender, out string response)
        {
            if (!RpUtil.TryGetPlayer(sender, out var p))
            {
                response = "Only players can use this.";
                return false;
            }

            var text = RpUtil.JoinArgs(arguments);
            if (!RpUtil.ValidateText(text, out response)) return false;

            RpUtil.SendRp(p, "ooc", text);
            return true;
        }
    }
}
