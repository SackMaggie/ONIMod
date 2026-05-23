using HarmonyLib;
using UnityEngine;

namespace AttributeBasedPriority
{
    public class UIPatches
    {
        public class AttributePriorityUIInitialized : UnityEngine.MonoBehaviour { }

        [HarmonyPatch(typeof(JobsTableScreen), "RefreshRows")]
        public static class JobsTableScreen_RefreshRows_Patch
        {
            public static void Postfix(JobsTableScreen __instance)
            {
                try
                {
                    // Extremely fast and reliable check to prevent duplicate injection
                    if (__instance.gameObject.GetComponent<AttributePriorityUIInitialized>() != null)
                        return;

                    __instance.gameObject.AddComponent<AttributePriorityUIInitialized>();

                    // Find the Proximity Text
                    LocText proximityText = null;
                    foreach (var text in __instance.GetComponentsInChildren<LocText>(true))
                    {
                        if (text.text != null && text.text.Contains("Proximity"))
                        {
                            proximityText = text;
                            break;
                        }
                    }

                    if (proximityText != null)
                    {
                        // Clone the whole row (parent of the text) to get both Checkbox and Label
                        var rowPrefab = proximityText.transform.parent.gameObject;
                        var autoUpdateRow = Object.Instantiate(rowPrefab, rowPrefab.transform.parent);
                        autoUpdateRow.name = "AttributePriority_AutoUpdateRow";
                        
                        var autoUpdateToggle = autoUpdateRow.GetComponentInChildren<KToggle>(true);
                        if (autoUpdateToggle != null)
                        {
                            autoUpdateToggle.ClearOnClick(); // Remove proximity logic from our copy
                            autoUpdateToggle.isOn = Mod.Settings.AutoUpdate;
                            
                            autoUpdateToggle.onClick += () =>
                            {
                                Mod.Settings.AutoUpdate = !Mod.Settings.AutoUpdate;
                                autoUpdateToggle.isOn = Mod.Settings.AutoUpdate;
                                PeterHan.PLib.Options.POptions.WriteSettings(Mod.Settings);
                            };
                        }

                        var autoUpdateLocText = autoUpdateRow.GetComponentInChildren<LocText>(true);
                        if (autoUpdateLocText != null)
                        {
                            autoUpdateLocText.key = ""; // Clear translation key!
                            autoUpdateLocText.text = "Auto-Update Priorities";
                        }
                    }

                    // Find the Reset button
                    var buttons = __instance.GetComponentsInChildren<KButton>(true);
                    KButton resetButton = null;
                    foreach (var b in buttons)
                    {
                        var locText = b.GetComponentInChildren<LocText>(true);
                        if (locText != null && locText.text != null && locText.text.Contains("Reset"))
                        {
                            resetButton = b;
                            break;
                        }
                    }

                    if (resetButton != null)
                    {
                        var forceUpdateBtnGo = Object.Instantiate(resetButton.gameObject, resetButton.transform.parent);
                        forceUpdateBtnGo.name = "AttributePriority_ForceUpdateButton";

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
                        };

                        var btnText = forceUpdateBtnGo.GetComponentInChildren<LocText>(true);
                        if (btnText != null)
                        {
                            btnText.key = ""; // Clear translation key!
                            btnText.text = "Update Priorities Now";
                        }
                    }
                }
                catch (System.Exception e)
                {
                    Debug.LogError("[AttributeBasedPriority] Error in UIPatches: " + e.ToString());
                }
            }
        }
    }
}
