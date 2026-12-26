using System.Reflection;
using RimWorld;
using UnityEngine;
using Verse;

namespace OMWAnomalyPostMortem
{
    public static class EntityDissectionCalculations
    {
        public static float SkillFactor(int intellectualLevel)
        {
            return 0.25f + 0.05f * Mathf.Clamp(intellectualLevel, 0, 20);
        }

        public static float StudyAmount(string entityDefName, float skillFactor)
        {
            return TotalStudyAmount(entityDefName) / 5f * skillFactor;
        }

        public static int TwistedMeatCount(string entityDefName, float skillFactor)
        {
            return Mathf.RoundToInt(30f * Mathf.Max(0f, BaseBodySize(entityDefName)) * skillFactor);
        }

        public static int BioferriteCount(string entityDefName, float skillFactor)
        {
            return Mathf.RoundToInt(15f * Mathf.Max(0f, BaseBodySize(entityDefName)) * skillFactor);
        }

        public static float TotalStudyAmount(string entityDefName)
        {
            ThingDef entity = DefDatabase<ThingDef>.GetNamed(entityDefName);
            CompProperties_Studiable comp = entity.GetCompProperties<CompProperties_Studiable>();
            object? configuredAmount = comp == null
                ? null
                : typeof(CompProperties_Studiable).GetField("anomalyKnowledge", BindingFlags.Instance | BindingFlags.NonPublic)?.GetValue(comp);
            return configuredAmount is float amount ? amount : entity.race?.anomalyKnowledge ?? 0f;
        }

        private static float BaseBodySize(string entityDefName)
        {
            return DefDatabase<ThingDef>.GetNamed(entityDefName).race?.baseBodySize ?? 1f;
        }
    }
}
