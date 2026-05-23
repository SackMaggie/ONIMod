using HarmonyLib;
using KMod;
using PeterHan.PLib.Core;
using PeterHan.PLib.Options;

namespace AttributeBasedPriority
{
    public class Mod : UserMod2
    {
        public static Config Settings { get; private set; }

        public override void OnLoad(Harmony harmony)
        {
            base.OnLoad(harmony);
            
            // Initialize PLib Core and Options
            PUtil.InitLibrary();
            new POptions().RegisterOptions(this, typeof(Config));
            
            // Load settings
            Settings = POptions.ReadSettings<Config>() ?? new Config();
            
            Debug.Log("[AttributeBasedPriority] Mod loaded successfully with PLib!");
        }
    }
}
