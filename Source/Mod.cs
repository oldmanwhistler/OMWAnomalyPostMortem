using UnityEngine;
using Verse;

namespace OMWAnomalyPostMortem
{
    public class OMWAnomalyPostMortemMod : Mod
    {
        private static OMWAnomalyPostMortemMod? instance;
        private OMWAutopsySettings? settings;

        public static OMWAnomalyPostMortemMod? Instance => instance;
        public OMWAutopsySettings Settings => settings ??= GetSettings<OMWAutopsySettings>()!;

        public OMWAnomalyPostMortemMod(ModContentPack content) : base(content)
        {
            instance = this;
        }

        public override string SettingsCategory()
        {
            return "OMW_SettingsCategory".Translate();
        }

        public override void DoSettingsWindowContents(Rect inRect)
        {
            Settings.DoWindowContents(inRect, this);
        }

        public override void WriteSettings()
        {
            Settings.Write();
            base.WriteSettings();
        }
    }
}
