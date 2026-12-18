using FungleApiHO.Components;
using FungleApiHO.Extensions;
using FungleApiHO.PlayerTags;
using FungleApiHO.Roles;
using FungleApiHO.Roles.Patches;
using FungleApiHO.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FungleApiHO.Chat.DefaultCmds
{
    internal class SetRoleCommand : BaseChatCommand
    {
        public override string CommandName => "setrole";
        public override string[] Arguments { get; } = new string[] { "id", "role" };
        public override void ExecuteCommand(IEnumerable<string> args, PlayerControl pc)
        {
            if (!AmongUsClient.Instance.AmHost) return;

            if (!pc.HasPermission("SetRole") || !pc.HasPermission("Host"))
            {
                ChatManager.SendSystemMessage(pc, ChatTranslations.NoPermissionError.GetString());
                return;
            }

            if (LobbyBehaviour.Instance == null)
            {
                ChatManager.SendSystemMessage(pc, ChatTranslations.OnlyLobbyCmdMessage.GetString());
                return;
            }


            if (args.Count() > 0)
            {
                if (byte.TryParse(args.ElementAt(0), out byte rs))
                {
                    PlayerControl playerControl = PlayerControl.AllPlayerControls.FirstOrDefault(p => p.PlayerId == rs);

                    if (playerControl == null)
                    {
                        ChatManager.SendSystemMessage(pc, ChatTranslations.InvalidArgumentsError.GetString());
                        return;
                    }

                    string rl = string.Join(" ", args.Skip(1)).ToLower();
                    CustomRole customRole = CustomRoleManager.AllRoles.Values.FirstOrDefault(c => c.RoleName.GetString().ToLower() == rl);
                    if (customRole != null && pc.TryGetComponent(out PlayerHelper playerHelper))
                    {
                        RoleManagerPatch.ForcedRoles[playerControl] = customRole;
                        ChatManager.SendSystemMessage(pc, string.Format(ChatTranslations.SetRoleMessage.GetString(), playerControl.GetComponent<PlayerHelper>().OriginalPlayerName, customRole.RoleName.GetString()));
                        return;
                    }
                }
                ChatManager.SendSystemMessage(pc, ChatTranslations.InvalidArgumentsError.GetString());
            }
        }
    }
}
