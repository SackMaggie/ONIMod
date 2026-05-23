using HarmonyLib;

namespace AttributeBasedPriority
{
    public class Patches
    {
        [HarmonyPatch(typeof(MinionIdentity), "OnSpawn")]
        public static class MinionIdentity_OnSpawn_Patch
        {
            public static void Postfix(MinionIdentity __instance)
            {
                // Attach our custom component to the minion
                if (__instance.gameObject.GetComponent<AttributePriorityUpdater>() == null)
                {
                    __instance.gameObject.AddComponent<AttributePriorityUpdater>();
                }
            }
        }
    }
}
