using System.Reflection;
using RimWorld;
using UnityEngine;
using Verse;

namespace OMWAnomalyPostMortem
{
    public static class EntityDissectionCalculations
    {


        public static float StudyAmount(string entityDefName)
        {
            // VU entity dissection study = comp.AnomalyKnowledge / 4f
            return TotalStudyAmount(entityDefName) / 4f;
        }

        public static int TwistedMeatCount(string entityDefName, float skillFactor)
        {
            float bodySize = DefDatabase<ThingDef>.GetNamed(entityDefName).race?.baseBodySize ?? 1f;
            // Log.Message($"OMW_DissectDebugLog: TwistedMeatCount | Entity {entityDefName} | Body size {bodySize} | Skill factor {skillFactor} | Result {Mathf.RoundToInt(30f * Mathf.Max(0f, bodySize) * skillFactor)}");    
            return Mathf.RoundToInt(10f * Mathf.Max(0f, bodySize) * skillFactor);
        }

        public static int BioferriteCount(string entityDefName, float efficiencyFactor = 1f)
        {
            // bioferrite extractor bioferrite per day = pawn’s current body size × its bioferriteDensity
            float bodySize = DefDatabase<ThingDef>.GetNamed(entityDefName).race?.baseBodySize ?? 1f;
            CompProperties_ProducesBioferrite? bioferriteComp = DefDatabase<ThingDef>.GetNamed(entityDefName).GetCompProperties<CompProperties_ProducesBioferrite>();
            float bioferriteDensity = bioferriteComp?.bioferriteDensity ?? 1f;

            return Mathf.RoundToInt(bodySize * bioferriteDensity * efficiencyFactor);
        }

        public static float TotalStudyAmount(string entityDefName)
        {
            ThingDef entity = DefDatabase<ThingDef>.GetNamed(entityDefName);
            CompProperties_Studiable comp = entity.GetCompProperties<CompProperties_Studiable>();
            object? configuredAmount = comp == null
                ? null
                : typeof(CompProperties_Studiable)
                    .GetField("anomalyKnowledge", BindingFlags.Instance | BindingFlags.NonPublic)?.GetValue(comp);           
            return configuredAmount is float amount ? amount : entity.race?.anomalyKnowledge ?? 0f;
        }

    }
}
