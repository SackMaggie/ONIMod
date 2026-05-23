using HarmonyLib;
using System;
using UnityEngine;
using Object = UnityEngine.Object;

namespace AttributeBasedPriority
{
    public class UIPatches
    {
        //private static bool hierarchyPrinted = false;

        [HarmonyPatch(typeof(JobsTableScreen), "RefreshRows")]
        public static class JobsTableScreen_RefreshRows_Patch
        {
            public static void Postfix(JobsTableScreen __instance)
            {
                // Put new buttons under this object
                var container = __instance.transform.Find("OptionsPanel");

                // Find the Advanced Mode row using Reflection
                const string autoUpdateButtonName = "AttributePriority_AutoUpdateButton";
                if (__instance.TryTraverse("toggleAdvancedModeButton", out KButton advancedModeBtn) && container.Find(autoUpdateButtonName) == null)
                {
                    var row = Object.Instantiate(advancedModeBtn.transform.parent.gameObject, container, false);
                    row.name = autoUpdateButtonName;
                    var kButton = row.GetComponentInChildren<KButton>();
                    kButton.ClearOnClick();
                    // Set initial state
                    kButton.fgImage.gameObject.SetActive(Mod.Settings.AutoUpdate);

                    kButton.onClick += () =>
                    {
                        Mod.LogWarning("AutoUpdate Checkbox (KButton) clicked!");
                        Mod.Settings.AutoUpdate = !Mod.Settings.AutoUpdate;
                        kButton.fgImage.gameObject.SetActive(Mod.Settings.AutoUpdate);
                        PeterHan.PLib.Options.POptions.WriteSettings(Mod.Settings);

                        if (Mod.Settings.AutoUpdate)
                        {
                            foreach (var minion in Components.MinionIdentities.Items)
                            {
                                var updater = minion.GetComponent<AttributePriorityUpdater>();
                                if (updater != null)
                                {
                                    updater.ForceUpdatePriorities();
                                }
                            }
                            HarmonyLib.Traverse.Create(__instance).Method("RefreshRows").GetValue();
                        }
                    };

                    kButton.FindAndSetTooltip(static () => "Automatically updates priorities every 4 seconds based on attributes.");
                    row.FindAndSetText("Auto-Update Priorities");
                }

                // Find the Reset button using Reflection
                const string forceUpdateButtonName = "AttributePriority_ForceUpdateButton";
                if (__instance.TryTraverse("resetSettingsButton", out KButton resetButton) && container.Find(forceUpdateButtonName) == null)
                {
                    var forceUpdateBtnGo = Object.Instantiate(resetButton.gameObject, container, false);
                    forceUpdateBtnGo.name = forceUpdateButtonName;

                    var forceUpdateBtn = forceUpdateBtnGo.GetComponent<KButton>();
                    forceUpdateBtn.ClearOnClick(); // Remove reset logic from our copy
                    forceUpdateBtn.onClick += () =>
                    {
                        // Loop through all duplicants and force update
                        foreach (var minion in Components.MinionIdentities.Items)
                        {
                            var updater = minion.GetComponent<AttributePriorityUpdater>();
                            if (updater != null)
                            {
                                updater.ForceUpdatePriorities();
                            }
                        }

                        // Force the UI grid to refresh so changes are visible instantly
                        HarmonyLib.Traverse.Create(__instance).Method("RefreshRows").GetValue();
                    };

                    forceUpdateBtn.FindAndSetTooltip(static () => "Force an immediate priority update based on current attributes.");
                    forceUpdateBtnGo.FindAndSetText("Update Priorities Now");
                }
            }
        }
    }

    public static class UIExtensions
    {
        public static void FindAndSetText(this GameObject gameObject, string V1)
        {
            try
            {
                var autoUpdateLocText = gameObject.GetComponentInChildren<LocText>(true);
                autoUpdateLocText.key = ""; // Clear translation key!
                autoUpdateLocText.text = V1;
            }
            catch (System.Exception e)
            {
                Mod.PrintToRoot(gameObject.transform);
                throw new ModException(e);
            }
        }

        public static void FindAndSetTooltip<K>(this K kMonoBehaviour, Func<string> func) where K : KMonoBehaviour
        {
            try
            {
                var tooltip = kMonoBehaviour.GetComponentInChildren<ToolTip>(true);
                tooltip.OnToolTip = func;
            }
            catch (System.Exception e)
            {
                Mod.PrintToRoot(kMonoBehaviour.transform);
                throw new ModException(e);
            }
        }

        public static bool TryTraverse<K, T>(this K instance, string fieldName, out T field) where K : KMonoBehaviour
        {
            try
            {
                Traverse<T> traverse = HarmonyLib.Traverse.Create(instance).Field<T>(fieldName);
                if (traverse.IsNullOrDestroyed())
                {
                    field = (T)(object)null;
                    return false;
                }
                else
                {
                    field = traverse.Value;
                    return true;
                }
            }
            catch (System.Exception e)
            {
                Mod.LogError($"TryTraverse<{typeof(K).Name}>{instance.name} field<{typeof(T).Name}> {fieldName}");
                throw new ModException(e);
            }
        }
    }
}
