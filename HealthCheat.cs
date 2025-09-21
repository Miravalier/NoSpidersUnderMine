using HarmonyLib;
using Thor;

namespace NoSpidersUnderMine
{
    [HarmonyPatch(typeof(HealthExt), nameof(HealthExt.ChangeHP))]
    public class HealthCheat
    {
        static void Prefix(HealthExt __instance, ref HealthExt.ChangeHPArgs args)
        {
            bool isPlayer = false;
            foreach (SimulationPlayer player in Game.Instance.Simulation.Players)
            {
                if (!player.Avatar) break;
                if (player.Avatar != __instance.Entity) break;

                isPlayer = true;
            }

            if (isPlayer)
            {
                if (args.delta < 0)
                {
                    args.delta = 0;
                }
            }
            else
            {
                args.delta *= 100;
            }
        }
    }
}
