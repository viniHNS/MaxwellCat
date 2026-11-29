using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using UnityEngine;
using viniHNS.MaxwellCat.Patches;

namespace viniHNS.MaxwellCat
{
    [BepInPlugin("viniHNS.MaxwellCat", "MaxwellCat", "1.0.0")]
    public class Plugin : BaseUnityPlugin
    {
        // Same id as Server/db/maxwell_quest.json.
        public const string QuestId = "6b0b424294828b7208100000";

        public static ManualLogSource LogSource;

        public static ConfigEntry<float> Volume;
        public static ConfigEntry<bool> LoopMusic;
        public static ConfigEntry<bool> UseGameMixer;

        public static ConfigEntry<float> Bpm;
        public static ConfigEntry<float> BeatOffset;
        public static ConfigEntry<float> SwayAngle;
        public static ConfigEntry<float> SwaySnap;
        public static ConfigEntry<float> Squash;

        public static ConfigEntry<Vector3> PositionOffset;
        public static ConfigEntry<float> YawOffset;
        public static ConfigEntry<float> Scale;

        public static ConfigEntry<bool> ForceUnlock;
        public static ConfigEntry<bool> OverridePosition;
        public static ConfigEntry<Vector3> OverridePositionValue;
        public static ConfigEntry<float> OverrideYaw;

        private void Awake()
        {
            LogSource = Logger;
            BindConfig();

            new HideoutAwakePatch().Enable();
            new HideoutActionsPatch().Enable();
            new HideHideoutPatch().Enable();

            StartCoroutine(MaxwellBundle.Load());
        }

        private void OnDestroy()
        {
            MaxwellBundle.Unload();
        }

        private void BindConfig()
        {
            const string music = "1. Music";
            Volume = Config.Bind(music, "Volume", 0.6f,
                new ConfigDescription("Volume of Maxwell's song.", new AcceptableValueRange<float>(0f, 1f)));
            LoopMusic = Config.Bind(music, "Loop", true,
                "Keep the song looping until you interact again. Off: Maxwell stops by himself when the song ends.");
            UseGameMixer = Config.Bind(music, "Use game mixer", true,
                "Route the song through the game's audio mixer, so it follows the game volume. Turn off if the song sounds muffled or silent. Applies on the next hideout load.");

            const string dance = "2. Dance";
            Bpm = Config.Bind(dance, "BPM", 134f,
                new ConfigDescription("Beats per minute of the song. Maxwell tips to one side on every beat. 134 matches his song.",
                    new AcceptableValueRange<float>(30f, 240f)));
            BeatOffset = Config.Bind(dance, "Beat offset", 0f,
                new ConfigDescription("Seconds to shift the dance if it lands early or late against the song.",
                    new AcceptableValueRange<float>(-1f, 1f)));
            SwayAngle = Config.Bind(dance, "Sway angle", 16f,
                new ConfigDescription("How far he tips to each side, in degrees.", new AcceptableValueRange<float>(0f, 45f)));
            SwaySnap = Config.Bind(dance, "Sway snap", 0.4f,
                new ConfigDescription("0 is a smooth sway; higher values make him linger on each side and switch faster.",
                    new AcceptableValueRange<float>(0f, 1f)));
            Squash = Config.Bind(dance, "Squash", 0.06f,
                new ConfigDescription("How much he flattens when settling on each side.", new AcceptableValueRange<float>(0f, 0.25f)));

            const string place = "3. Placement";
            PositionOffset = Config.Bind(place, "Position offset", Vector3.zero,
                "Nudges Maxwell from his default spot, in meters (Y is height). Applies immediately.");
            YawOffset = Config.Bind(place, "Rotation offset", 0f,
                new ConfigDescription("Turns Maxwell around, in degrees.", new AcceptableValueRange<float>(-180f, 180f)));
            Scale = Config.Bind(place, "Scale", 1f,
                new ConfigDescription("Size multiplier (1 is a 40 cm cat).", new AcceptableValueRange<float>(0.3f, 3f)));

            const string debug = "4. Debug";
            ForceUnlock = Config.Bind(debug, "Force unlock", false,
                "Show Maxwell without finishing the quest.");
            OverridePosition = Config.Bind(debug, "Override position", false,
                "Ignore the default spot and use the position and rotation below (hideout world coordinates).");
            OverridePositionValue = Config.Bind(debug, "Override position value", Vector3.zero,
                "Absolute position in the hideout. Only used with 'Override position'.");
            OverrideYaw = Config.Bind(debug, "Override rotation value", 0f,
                new ConfigDescription("Absolute rotation in degrees. Only used with 'Override position'.",
                    new AcceptableValueRange<float>(-180f, 180f)));
        }
    }
}
