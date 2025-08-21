using BepInEx;
using HarmonyLib;

namespace StickAI
{
    [BepInPlugin(PluginInfo.PLUGIN_GUID, PluginInfo.PLUGIN_NAME, PluginInfo.PLUGIN_VERSION)]
    public class Plugin : BaseUnityPlugin
    {
        public static Plugin Instance;
        private void Awake()
        {
            // Plugin startup logic
            Logger.LogInfo($"Plugin {PluginInfo.PLUGIN_GUID} is loaded!");
            Logger.LogInfo($"Plugin Class Is Calling from " + this.gameObject.name);

            new Harmony("editorPatch").PatchAll(typeof(EditorHack));

            this.Init();


        }

        private void Init()
        {
            Plugin.Instance = this;
            Main.Setup();
        }
    }
}
