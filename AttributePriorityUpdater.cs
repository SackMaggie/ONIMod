using Klei.AI;

namespace AttributeBasedPriority
{
    public class AttributePriorityUpdater : KMonoBehaviour, ISim4000ms
    {
        public ChoreConsumer choreConsumer;
        public MinionModifiers modifiers;
        public Traits traits;
        public MinionResume minionResume;
        public MinionIdentity minion;

        protected override void OnSpawn()
        {
            base.OnSpawn();
            choreConsumer = GetComponent<ChoreConsumer>();
            modifiers = GetComponent<MinionModifiers>();
            traits = GetComponent<Traits>();
            minionResume = GetComponent<MinionResume>();
            minion = GetComponent<MinionIdentity>();
            Mod.PrintComponent(transform);
        }

        public void Sim4000ms(float dt)
        {
            if (Mod.Settings != null && Mod.Settings.AutoUpdate)
            {
                UpdatePriorities(choreConsumer, modifiers, minion, traits);
            }
        }

        public bool UpdatePriorities()
        {
            return UpdatePriorities(choreConsumer, modifiers, minion, traits);
        }

        public static bool UpdatePriorities(MinionIdentity minion)
        {
            var choreConsumer = minion.GetComponent<ChoreConsumer>();
            var modifiers = minion.GetComponent<MinionModifiers>();
            var traits = minion.GetComponent<Traits>();
            return UpdatePriorities(choreConsumer, modifiers, minion, traits);
        }

        public static bool UpdatePriorities(ChoreConsumer choreConsumer, MinionModifiers modifiers, MinionIdentity minion, Traits traits)
        {
            if (choreConsumer == null || modifiers == null) return false;
            if (Db.Get() == null || Db.Get().ChoreGroups == null) return false;

            if (minion == null) return false;

            bool isChanged = false;
            foreach (ChoreGroup group in Db.Get().ChoreGroups.resources)
            {
                if (choreConsumer.IsChoreGroupDisabled(group))
                    continue;
                if (IsModSettingIgnore(group))
                    continue;
                int prevPriority = choreConsumer.GetPersonalPriority(group);
                if (prevPriority == ChoreConsumer.PRIORITY_DISABLED)
                    continue;
                var priorityManager = (IPersonalPriorityManager)Immigration.Instance;
                var defaultPriority = priorityManager.GetPersonalPriority(group);
                if (defaultPriority == ChoreConsumer.PRIORITY_DISABLED)
                    continue;

                int newPriority = CalculatePriorityForGroup(group, minion, traits, modifiers);

                if (newPriority != -1 && prevPriority != newPriority)
                {
                    isChanged = true;
                    Mod.Log($"{minion.GetProperName()} Set {group.Id} from {prevPriority} to {newPriority}");
                    choreConsumer.SetPersonalPriority(group, newPriority);
                }
            }
            return isChanged;
        }

        public static int CalculatePriorityForGroup(ChoreGroup group, MinionIdentity minion, Traits traits, MinionModifiers modifiers)
        {
            // Determine which attribute maps to this group
            Klei.AI.Attribute targetAttribute = group.attribute;

            var attrInstance = modifiers.attributes.Get(targetAttribute);

            // Get total value
            float statValue = attrInstance.GetTotalValue();

            // Map the stat to the efficiency level
            int efficiency = DetermineEfficiency(statValue);
            int newPriority;

            if (efficiency == ChoreConsumer.DEFAULT_PERSONAL_CHORE_PRIORITY)
            {
                // For Normal efficiency, read the "New Duplicants" default value
                var priorityManager = (IPersonalPriorityManager)Immigration.Instance;
                var defaultPriority = priorityManager.GetPersonalPriority(group);

                newPriority = defaultPriority;
            }
            else
            {
                newPriority = (int)efficiency;
            }

            return newPriority;
        }

        private static bool IsModSettingIgnore(ChoreGroup group)
        {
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
                    case "MachineOperating": ignore = Mod.Settings.IgnoreMachineOperate; break;
                    case "Farming": ignore = Mod.Settings.IgnoreFarming; break;
                    case "Ranching": ignore = Mod.Settings.IgnoreRanching; break;
                    case "Build": ignore = Mod.Settings.IgnoreBuild; break;
                    case "Dig": ignore = Mod.Settings.IgnoreDig; break;
                    case "Research": ignore = Mod.Settings.IgnoreResearch; break;
                    case "Cook": ignore = Mod.Settings.IgnoreCook; break;
                    case "Basekeeping": ignore = Mod.Settings.IgnoreTidy; break;
                    case "Storage": ignore = Mod.Settings.IgnoreStorage; break;
                    case "Hauling": ignore = Mod.Settings.IgnoreSupply; break;
                }
                return ignore;
            }

            return false;
        }

        public static int DetermineEfficiency(float statValue) => statValue switch
        {
            >= 10 => ChoreConsumer.PRIORITY_VERYHIGH,
            >= 5 => ChoreConsumer.PRIORITY_HIGH,
            >= -2 => ChoreConsumer.PRIORITY_FLAT,
            <= -5 => ChoreConsumer.PRIORITY_DISABLED,
            <= -4 => ChoreConsumer.PRIORITY_VERYLOW,
            <= -3 => ChoreConsumer.PRIORITY_LOW,
            _ => ChoreConsumer.PRIORITY_FLAT
        };
    }
}
