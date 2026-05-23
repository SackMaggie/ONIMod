using HarmonyLib;
using System;
using UnityEngine;
using Object = UnityEngine.Object;

namespace AttributeBasedPriority
{
    public class UIPatches
    {
        //private static bool hierarchyPrinted = false;

        [HarmonyPatch(typeof(JobsTableScreen), "OnActivate")]
        public static class JobsTableScreen_OnActivate_Patch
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
                        foreach (var minion in Components.LiveMinionIdentities.Items)
                        {
                            var updater = minion.GetComponent<AttributePriorityUpdater>();
                            if (updater != null)
                            {
                                if (updater.UpdatePriorities())
                                {
                                    MinionResume minionResume = minion.GetComponent<MinionResume>();
                                    __instance.Refresh(minionResume);
                                }
                            }
                        }
                    };

                    forceUpdateBtn.FindAndSetTooltip(static () => "Force an immediate priority update based on current attributes.");
                    forceUpdateBtnGo.FindAndSetText("Update Priorities Now");
                }
            }
        }

        [HarmonyPatch(typeof(ScheduleScreen), "OnSpawn")]
        public static class ScheduleScreen_OnSpawn_Patch
        {
            public static void Postfix(ScheduleScreen __instance)
            {
                if (__instance.TryTraverse("addScheduleButton", out KButton addScheduleButton))
                {
                    var container = addScheduleButton.transform.parent;
                    const string distributeBtnName = "AttributePriority_DistributeButton";
                    if (container.Find(distributeBtnName) == null)
                    {
                        var distributeBtnGo = Object.Instantiate(addScheduleButton.gameObject, container, false);
                        distributeBtnGo.name = distributeBtnName;

                        var kButton = distributeBtnGo.GetComponent<KButton>();
                        kButton.ClearOnClick();
                        kButton.onClick += ScheduleDistributor.DistributeAll;

                        distributeBtnGo.FindAndSetText("Distribute Dups");
                        kButton.FindAndSetTooltip(static () => "Automatically distribute duplicants across schedules based on priority stats.");
                    }
                }
            }
        }

        [HarmonyPatch(typeof(ConsumablesTableScreen), "on_load_consumable_info")]
        public static class ConsumablesTableScreen_on_load_consumable_info_Patch
        {
            public static System.Collections.Generic.IEnumerable<CodeInstruction> Transpiler(System.Collections.Generic.IEnumerable<CodeInstruction> instructions)
            {
                var codes = new System.Collections.Generic.List<CodeInstruction>(instructions);
                var targetMethod = AccessTools.Method(typeof(ConsumablesTableScreen), "refresh_scrollers");

                if (targetMethod == null)
                {
                    Mod.LogError("Could not find ConsumablesTableScreen.refresh_scrollers method");
                    return codes;
                }

                bool found = false;
                for (int i = 0; i < codes.Count; i++)
                {
                    if (codes[i].Calls(targetMethod))
                    {
                        // Replace the call with Pop.
                        // Because refresh_scrollers is an instance method, 'this' was pushed to the stack.
                        // If we just Nop the call, 'this' is left dangling on the stack causing Invalid IL!
                        codes[i].opcode = System.Reflection.Emit.OpCodes.Pop;
                        codes[i].operand = null;
                        found = true;
                    }
                }

                if (!found) Mod.LogError("Could not patch ConsumablesTableScreen.on_load_consumable_info");
                return codes;
            }
        }

        [HarmonyPatch(typeof(TableScreen), "RefreshRows")]
        public static class TableScreen_RefreshRows_Patch
        {
            public static void Postfix(TableScreen __instance)
            {
                if (__instance is ConsumablesTableScreen consumablesScreen)
                {
                    Traverse.Create(consumablesScreen).Method("refresh_scrollers").GetValue();
                }
                KScrollRect[] kScrollRects = __instance.GetComponentsInChildren<KScrollRect>();
                foreach (var item in kScrollRects)
                {
                    item.enabled = item.horizontal || item.vertical;
                    Mod.Log($"KScrollRect {item.enabled}");
                    Mod.PrintToRoot(item.transform, false);
                }
                Mod.PrintToRoot(__instance.transform);
            }
        }

        [HarmonyPatch(typeof(TableScreen), "OnShow")]
        public static class TableScreen_OnShow_Patch
        {
            public static void Postfix(TableScreen __instance, bool show)
            {
                if (!show)
                {
                    // Clean up all rows to free memory and stop Layout recalculations
                    foreach (var row in __instance.rows)
                    {
                        if (row != null) row.Clear();
                    }
                    __instance.rows.Clear();
                    __instance.all_sortable_rows.Clear();

                    var tr = Traverse.Create(__instance);

                    var headerRowObj = tr.Field<GameObject>("header_row").Value;
                    if (headerRowObj != null)
                    {
                        headerRowObj.GetComponent<TableRow>()?.Clear();
                        tr.Field("header_row").SetValue(null);
                    }

                    var defaultRowObj = tr.Field<GameObject>("default_row").Value;
                    if (defaultRowObj != null)
                    {
                        defaultRowObj.GetComponent<TableRow>()?.Clear();
                        tr.Field("default_row").SetValue(null);
                    }

                    foreach (var divider in __instance.worldDividers.Values)
                    {
                        if (divider != null) Object.Destroy(divider);
                    }
                    __instance.worldDividers.Clear();

                    // Force the screen to rebuild next time it opens
                    Traverse.Create(__instance).Field<bool>("rows_dirty").Value = true;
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
