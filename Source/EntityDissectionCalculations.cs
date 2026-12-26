using System.Reflection;
using RimWorld;
using UnityEngine;
using Verse;

namespace OMWAnomalyPostMortem
{
    public static class EntityDissectionCalculations
    {
        public static int SkillBonusFromWorkbench(ThingDef? workbenchStuff)
        {
            switch (workbenchStuff?.defName)
            {
                case "BlocksGranite":
                case "BlocksLimestone":
                case "BlocksMarble":
                case "BlocksSandstone":
                case "BlocksSlate":
                case "BlocksVacstone":
                    return -5;                
                case "Steel":
                    return -3;
                case "Obsidian":
                    return 0;
                case "Silver":
                case "Gold":
                case "Jade":
                    return 3;
                case "Uranium":
                case "Plasteel":
                    return 5;
                case "Bioferrite":
                    return 10;
                default:
                    return 0;
            }
        }

        public static float SkillFactor(int intellectualLevel)
        {
            float skill = Mathf.Clamp(intellectualLevel, -10, 30);
            return Mathf.Clamp(0.4f + (0.0875f * skill), 0f, 3f);
        }

        public static float StudyAmount(string entityDefName, float skillFactor)
        {
            return TotalStudyAmount(entityDefName) / 5f * skillFactor;
        }

        public static int TwistedMeatCount(string entityDefName, float skillFactor)
        {
            float bodySize = DefDatabase<ThingDef>.GetNamed(entityDefName).race?.baseBodySize ?? 1f;
            // Log.Message($"OMW_DissectDebugLog: TwistedMeatCount | Entity {entityDefName} | Body size {bodySize} | Skill factor {skillFactor} | Result {Mathf.RoundToInt(30f * Mathf.Max(0f, bodySize) * skillFactor)}");    
            return Mathf.RoundToInt(30f * Mathf.Max(0f, bodySize) * skillFactor);
        }

        public static int BioferriteCount(string entityDefName, float skillFactor)
        {
            // bioferrite extractor bioferrite per day = pawn’s current body size × its bioferriteDensity
            float bodySize = DefDatabase<ThingDef>.GetNamed(entityDefName).race?.baseBodySize ?? 1f;
            CompProperties_ProducesBioferrite? bioferriteComp = DefDatabase<ThingDef>.GetNamed(entityDefName).GetCompProperties<CompProperties_ProducesBioferrite>();
            float bioferriteDensity = bioferriteComp?.bioferriteDensity ?? 1f;

            // Log.Message($"OMW_DissectDebugLog: BioferriteCount | Entity {entityDefName} | Body size {bodySize} | Bioferrite density {bioferriteDensity} | Skill factor {skillFactor} | Result {Mathf.RoundToInt(bodySize * bioferriteDensity * skillFactor)}"); 
            return Mathf.RoundToInt(bodySize * bioferriteDensity * skillFactor);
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
