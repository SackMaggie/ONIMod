using UnityEngine;
using Klei.AI;
using System.Linq;

namespace AttributeBasedPriority
{
    public enum ChoreEfficiency
    {
        Disabled = 0,
        Lowest = 1,
        Low = 2,
        Normal = 3,
        High = 4,
        VeryHigh = 5
    }

    public class AttributePriorityUpdater : KMonoBehaviour, ISim4000ms
    {
        private ChoreConsumer choreConsumer;
        private MinionModifiers modifiers;

        protected override void OnSpawn()
        {
            base.OnSpawn();
            choreConsumer = GetComponent<ChoreConsumer>();
            modifiers = GetComponent<MinionModifiers>();
        }

        public void Sim4000ms(float dt)
        {
            if (Mod.Settings != null && Mod.Settings.AutoUpdate)
            {
                UpdatePriorities();
            }
        }

        public void ForceUpdatePriorities()
        {
            UpdatePriorities();
        }

        private void UpdatePriorities()
        {
            if (choreConsumer == null || modifiers == null) return;
            if (Db.Get() == null || Db.Get().ChoreGroups == null) return;

            Traits traits = GetComponent<Traits>();

            foreach (ChoreGroup group in Db.Get().ChoreGroups.resources)
            {
                // 1. Check if the duplicant's traits disable this chore group
                if (traits != null && traits.TraitList != null)
                {
                    bool isDisabled = false;
                    foreach (var trait in traits.TraitList)
                    {
                        if (trait.disabledChoreGroups != null && trait.disabledChoreGroups.Contains(group))
                        {
                            isDisabled = true;
                            break;
                        }
                    }
                    if (isDisabled) continue; // Leave it grayed out natively
                }

                // Check user's custom ignore list
                if (Mod.Settings != null)
                {
                    bool ignore = false;
                    switch (group.Id)
                    {
                        case "Combat": ignore = Mod.Settings.IgnoreCombat; break;
                        case "LifeSupport": ignore = Mod.Settings.IgnoreLifeSupport; break;
                        case "MedicalAid": ignore = Mod.Settings.IgnoreMedicalAid; break;
                        case "Toggle": ignore = Mod.Settings.IgnoreToggle; break;
                        case "Art": ignore = Mod.Settings.IgnoreArt; break;
                        case "MachineOperate": ignore = Mod.Settings.IgnoreMachineOperate; break;
                        case "Farming": ignore = Mod.Settings.IgnoreFarming; break;
                        case "Ranching": ignore = Mod.Settings.IgnoreRanching; break;
                        case "Build": ignore = Mod.Settings.IgnoreBuild; break;
                        case "Dig": ignore = Mod.Settings.IgnoreDig; break;
                        case "Research": ignore = Mod.Settings.IgnoreResearch; break;
                        case "Cook": ignore = Mod.Settings.IgnoreCook; break;
                        case "Tidy": ignore = Mod.Settings.IgnoreTidy; break;
                        case "Storage": ignore = Mod.Settings.IgnoreStorage; break;
                        case "Supply": ignore = Mod.Settings.IgnoreSupply; break;
                    }
                    if (ignore) continue;

                    if (!string.IsNullOrEmpty(Mod.Settings.IgnoredChoreGroups))
                    {
                        var ignoredList = Mod.Settings.IgnoredChoreGroups.Split(',').Select(s => s.Trim()).ToList();
                        if (ignoredList.Contains(group.Id))
                        {
                            continue;
                        }
                    }
                }

                // 2. Hardcode Toggle to Highest (5)
                if (group.Id == "Toggle")
                {
                    choreConsumer.SetPersonalPriority(group, 5);
                    continue;
                }

                // 3. Determine which attribute maps to this group
                Klei.AI.Attribute targetAttribute = group.attribute;

                // Override Storage, Supply, and Tidy to use Strength instead of whatever is default
                if (group.Id == "Storage" || group.Id == "Supply" || group.Id == "Tidy")
                {
                    targetAttribute = Db.Get().Attributes.Strength;
                }

                if (targetAttribute == null) continue;

                var attrInstance = modifiers.attributes.Get(targetAttribute);
                if (attrInstance == null) continue;

                // 4. Calculate the stat value (filtering temporary buffs if configured)
                float statValue = 0f;
                if (Mod.Settings != null && Mod.Settings.IncludeTemporaryBuffs)
                {
                    statValue = attrInstance.GetTotalValue();
                }
                else
                {
                    statValue = CalculatePermanentStat(attrInstance);
                }

                // 5. Map the stat to the efficiency level
                ChoreEfficiency efficiency = DetermineEfficiency(statValue);
                int newPriority = 3;

                if (efficiency == ChoreEfficiency.Normal)
                {
                    // For Normal efficiency, read the "New Duplicants" default value
                    newPriority = 3; // safe fallback
                    if (Immigration.Instance != null)
                    {
                        var priorityManager = (IPersonalPriorityManager)Immigration.Instance;
                        newPriority = priorityManager.GetPersonalPriority(group);
                    }
                }
                else
                {
                    newPriority = (int)efficiency;
                }

                choreConsumer.SetPersonalPriority(group, newPriority);
            }
        }

        private float CalculatePermanentStat(Klei.AI.AttributeInstance attrInstance)
        {
            float total = attrInstance.GetBaseValue();
            
            // Iterate through all modifiers (Skills, Traits, Buffs, Sickness, etc.)
            for (int i = 0; i < attrInstance.Modifiers.Count; i++)
            {
                var mod = attrInstance.Modifiers[i];
                string description = mod.GetDescription().ToLower();
                
                // Exclude modifiers that look like temporary buffs or debuffs
                if (description.Contains("food") || 
                    description.Contains("sick") || 
                    description.Contains("disease") || 
                    description.Contains("buff") ||
                    description.Contains("yucky") ||
                    description.Contains("bonus"))
                {
                    continue; 
                }
                
                total += mod.Value;
            }
            return total;
        }

        private ChoreEfficiency DetermineEfficiency(float statValue)
        {
            if (statValue >= 10) return ChoreEfficiency.VeryHigh;
            if (statValue >= 5)  return ChoreEfficiency.High;
            if (statValue >= -2) return ChoreEfficiency.Normal;
            if (statValue <= -5) return ChoreEfficiency.Disabled;
            if (statValue <= -4) return ChoreEfficiency.Lowest;
            if (statValue <= -3) return ChoreEfficiency.Low;
            return ChoreEfficiency.Normal; // Fallback
        }
    }
}
