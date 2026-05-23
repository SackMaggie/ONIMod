using HarmonyLib;
using KMod;
using PeterHan.PLib.Core;
using PeterHan.PLib.Options;
using System;
using System.Runtime.Serialization;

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

            Mod.Log("Mod loaded successfully with PLib!");
        }

        public static void Log(string log)
        {
            if (Settings == null || Settings.PrintLog)
                Debug.Log($"[AttributeBasedPriority] {log}");
        }

        public static void LogWarning(string log)
        {
            if (Settings == null || Settings.PrintLog)
                Debug.LogWarning($"[AttributeBasedPriority] {log}");
        }

        public static void LogError(System.Exception exception)
        {
            Debug.LogException(exception);
        }

        private static void PrintHierarchy(UnityEngine.Transform t, string indent)
        {
            var comps = t.GetComponents<UnityEngine.Component>();
            string compStr = "";
            foreach (var c in comps)
            {
                if (c != null)
                {
                    compStr += c.GetType().Name + ", ";
                }
            }
            if (compStr.Length > 0) compStr = compStr.Substring(0, compStr.Length - 2);
            Mod.Log(indent + t.name + " [" + compStr + "]");
            foreach (UnityEngine.Transform child in t)
            {
                PrintHierarchy(child, indent + "  ");
            }
        }

        public static void PrintToRoot(UnityEngine.Transform transform)
        {
            if (transform == null) return;
            Mod.Log("-----------------------------------------------------------");
            var original = transform;
            string path = transform.name;
            while (transform.parent != null)
            {
                transform = transform.parent;
                path = transform.name + "/" + path;
            }
            Mod.Log(path);
            PrintHierarchy(original, "");
            Mod.Log("-----------------------------------------------------------");
        }

    }

    public class ModException : Exception
    {
        public ModException() : base()
        {
        }

        public ModException(string message) : base($"[AttributeBasedPriority] {message}")
        {
        }

        public ModException(string message, Exception innerException) : base($"[AttributeBasedPriority] {message}", innerException)
        {
        }

        public ModException(Exception innerException) : base($"[AttributeBasedPriority] {innerException.Message}", innerException)
        {
        }

        protected ModException(SerializationInfo info, StreamingContext context) : base(info, context)
        {
        }
    }
}
