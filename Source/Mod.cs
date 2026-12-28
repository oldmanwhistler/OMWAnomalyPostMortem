using UnityEngine;
using Verse;

namespace OMWEntityDissection
{
    public class OMWEntityDissectionMod : Mod
    {
        private static OMWEntityDissectionMod? instance;
        private OMWEntityDissectionSettings? settings;

        public static OMWEntityDissectionMod? Instance => instance;
        public OMWEntityDissectionSettings Settings => settings ??= GetSettings<OMWEntityDissectionSettings>()!;

        public OMWEntityDissectionMod(ModContentPack content) : base(content)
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
