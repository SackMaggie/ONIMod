using Newtonsoft.Json;
using PeterHan.PLib.Options;

namespace AttributeBasedPriority
{
    [JsonObject(MemberSerialization.OptIn)]
    [ModInfo("https://github.com/your-name/AttributeBasedPriority")]
    public class Config
    {
        [Option("Auto-Update Priorities", "If enabled, priorities will be recalculated automatically every 4 seconds based on current attributes.")]
        [JsonProperty]
        public bool AutoUpdate { get; set; } = false;

        [Option("Logging", "If enabled, log of the mod will be printed.")]
        [JsonProperty]
        public bool PrintLog { get; set; } = false;

        [Option("Include Temporary Buffs", "If checked, temporary buffs (food, sickness) will affect chore priorities. If unchecked, only permanent skills and traits will be counted.", "General")]
        [JsonProperty]
        public bool IncludeTemporaryBuffs { get; set; } = false;

        [Option("Custom/Modded Chores to Ignore", "Comma-separated list of extra chore IDs to ignore (if they don't have a checkbox below).", "General")]
        [JsonProperty]
        public string IgnoredChoreGroups { get; set; } = "";

        // --- Ignored Chores Category ---
        
        [Option("Ignore Combat", "Do not alter priorities for Combat", "Ignored Chores")]
        [JsonProperty]
        public bool IgnoreCombat { get; set; } = true;

        [Option("Ignore Life Support", "Do not alter priorities for Life Support", "Ignored Chores")]
        [JsonProperty]
        public bool IgnoreLifeSupport { get; set; } = true;

        [Option("Ignore Doctoring", "Do not alter priorities for MedicalAid", "Ignored Chores")]
        [JsonProperty]
        public bool IgnoreMedicalAid { get; set; } = false;

        [Option("Ignore Toggle", "Do not alter priorities for Toggle", "Ignored Chores")]
        [JsonProperty]
        public bool IgnoreToggle { get; set; } = false;

        [Option("Ignore Decorating", "Do not alter priorities for Art", "Ignored Chores")]
        [JsonProperty]
        public bool IgnoreArt { get; set; } = false;

        [Option("Ignore Operating", "Do not alter priorities for MachineOperate", "Ignored Chores")]
        [JsonProperty]
        public bool IgnoreMachineOperate { get; set; } = false;

        [Option("Ignore Farming", "Do not alter priorities for Farming", "Ignored Chores")]
        [JsonProperty]
        public bool IgnoreFarming { get; set; } = false;

        [Option("Ignore Ranching", "Do not alter priorities for Ranching", "Ignored Chores")]
        [JsonProperty]
        public bool IgnoreRanching { get; set; } = false;

        [Option("Ignore Building", "Do not alter priorities for Build", "Ignored Chores")]
        [JsonProperty]
        public bool IgnoreBuild { get; set; } = false;

        [Option("Ignore Digging", "Do not alter priorities for Dig", "Ignored Chores")]
        [JsonProperty]
        public bool IgnoreDig { get; set; } = false;

        [Option("Ignore Researching", "Do not alter priorities for Research", "Ignored Chores")]
        [JsonProperty]
        public bool IgnoreResearch { get; set; } = false;

        [Option("Ignore Cooking", "Do not alter priorities for Cook", "Ignored Chores")]
        [JsonProperty]
        public bool IgnoreCook { get; set; } = false;

        [Option("Ignore Tidying", "Do not alter priorities for Tidy", "Ignored Chores")]
        [JsonProperty]
        public bool IgnoreTidy { get; set; } = false;

        [Option("Ignore Storing", "Do not alter priorities for Storage", "Ignored Chores")]
        [JsonProperty]
        public bool IgnoreStorage { get; set; } = false;

        [Option("Ignore Supplying", "Do not alter priorities for Supply", "Ignored Chores")]
        [JsonProperty]
        public bool IgnoreSupply { get; set; } = false;

        public Config()
        {
            IncludeTemporaryBuffs = false;
            IgnoredChoreGroups = "";
            IgnoreCombat = true;
            IgnoreLifeSupport = true;
        }
    }
}
