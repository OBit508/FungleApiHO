using AmongUs.GameOptions;
using FungleApiHO.Roles;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FungleApiHO.Components
{
    public class CustomRoleHolder : PlayerComponent
    {
        public Dictionary<PlayerControl, RoleTypes> LocalOthersBaseRole = new Dictionary<PlayerControl, RoleTypes>();
        public PlayerHelper Helper;
        public CustomRole Role;
        public void Start()
        {
            Helper = GetComponent<PlayerHelper>();
        }
        public void Init(bool roleSelection = false)
        {
            if (roleSelection)
            {
                foreach (PlayerControl playerControl in PlayerControl.AllPlayerControls)
                {
                    if (playerControl == player) continue;

                    LocalOthersBaseRole[playerControl] = RoleTypes.Crewmate;
                }
            }
        }
    }
}
