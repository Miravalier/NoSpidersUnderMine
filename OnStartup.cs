using UnityEngine;
using Thor;
using HarmonyLib;

namespace NoSpidersUnderMine
{
    public class StartupPatcher
    {
        static Entity playerEntity = null;

        static void OnSpawnsAvatar(PlayerEvent playerEvent)
        {
            PlayerEvent.SpawnsAvatar spawnEvent = (PlayerEvent.SpawnsAvatar)playerEvent;
            Debug.Log("[NoSpiders] Avatar Spawned");
            playerEntity = spawnEvent.Avatar;
        }

        static void OnDestroysAvatar(PlayerEvent playerEvent)
        {
            Debug.Log("[NoSpiders] Avatar Destroyed");
            playerEntity = null;
        }

        [HarmonyPatch(typeof(HUD))]
        [HarmonyPatch("Initialize")]
        [HarmonyPostfix]
        public static void OnHUDStartup()
        {
            foreach (SimulationPlayer player in Game.Instance.Simulation.Players)
            {
                player.RegisterEvent(PlayerEvent.EventType.SpawnsAvatar, OnSpawnsAvatar);
                player.RegisterEvent(PlayerEvent.EventType.DestroysAvatar, OnDestroysAvatar);

            }
        }

        [HarmonyPatch(typeof(Entity))]
        [HarmonyPatch("Setup")]
        [HarmonyPostfix]
        public static void OnEntitySetup(Entity __instance)
        {
            var entity = __instance;

            if (playerEntity != null && entity.name.ToLower().Contains("spider"))
            {
                HealthExt healthExt = entity.gameObject.GetComponent<HealthExt>();
                if (healthExt == null)
                {
                    return;
                }


                var args = new HealthExt.ChangeHPArgs();
                args.origin = playerEntity;
                args.damageType = HealthExt.DamageType.Direct;
                args.delta = -healthExt.CurrentHP;
                args.ignoreGrace = true;
                args.silent = true;
                args.source = playerEntity;
                int unused;
                healthExt.ChangeHP(args, out unused);
                Debug.Log($"[NoSpiders] Killed a spider");
            }
        }
    }
}
