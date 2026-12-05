namespace ET
{
    /// <summary>
    /// 技能伤害判定。命中/暴击走自身 66/70（职业/怪/宠初始 950、50，/1000，即默认 95% / 5%）。
    /// 命中、暴击、重击的等级项与伤害二次项相同：a×Lv² + b×Lv + c，和对应属性同一单位后再 /1000。技能加成 /10000。重击另有默认 0.05。
    /// </summary>
    public static class SkillEditorContionHelper
    {
        private const double DefaultCritRate = 0.05d;

        //E:\LDYQU3DProject\trunk\Server\Hotfix\Danger\Skill\SkillEditor\Document\技能编辑器暴击和命中
        public static long EvaluateDirectHit(
            SkillEditorFunctionContext ctx,
            Unit caster,
            Unit target,
            int skillId,
            bool canCrit,
            bool canHeavy,
            bool canDodge,
            int critRateAdd,
            int heavyRateAdd,
            int hitRateAdd,
            int skillLevel,
            double critQuad,
            double critLinear,
            double critConst,
            double heavyQuad,
            double heavyLinear,
            double heavyConst,
            double hitQuad,
            double hitLinear,
            double hitConst,
            float hateInit,
            float hateGrowth,
            bool sendHitMsg)
        {
            if (caster == null || target == null || caster.IsDisposed || target.IsDisposed)
            {
                return (long)SkillEditorHitResult.Miss;
            }

            if (!caster.IsCanAttackUnit(target, false, false))
            {
                return (long)SkillEditorHitResult.Miss;
            }

            NumericComponent casterNumeric = caster.GetComponent<NumericComponent>();
            NumericComponent targetNumeric = target.GetComponent<NumericComponent>();
            int x = RandomHelper.RandomNumber(0, 10001);

            if (canDodge)
            {
                // 默认 95%：命中初始 950/1000。等级项 a×Lv²+b×Lv+c 与命中、闪避同单位，再 /1000。命中加成 /10000。
                double hitGrowth = EvalLevelGrowth(skillLevel, hitQuad, hitLinear, hitConst);
                double hitRate = (Attr(casterNumeric, NumericType.P_HIT_Fixed_66) + hitGrowth
                    - Attr(targetNumeric, NumericType.P_DODGE_Fixed_68)) / 1000d
                    + hitRateAdd / 10000d;
                if (x > hitRate * 10000d)
                {
                    return (long)SkillEditorHitResult.Dodge;
                }
            }

            long result = (long)SkillEditorHitResult.Hit;
            if (canCrit)
            {
                // 默认 5%：暴击初始 50/1000。等级项与暴击、抗暴同单位，再 /1000。暴击加成 /10000。
                double critGrowth = EvalLevelGrowth(skillLevel, critQuad, critLinear, critConst);
                double critRate = (Attr(casterNumeric, NumericType.P_CRI_Fixed_70) + critGrowth
                    - Attr(targetNumeric, NumericType.P_CRI_RES_Fixed_74)) / 1000d
                    + critRateAdd / 10000d;
                if (x <= critRate * 10000d)
                {
                    result = (long)SkillEditorHitResult.Crit;
                }
            }

            if (result == (long)SkillEditorHitResult.Hit && canHeavy)
            {
                // 默认 5% 写在 DefaultCritRate。等级项与重击、化解同单位，再 /1000。重击加成 /10000。
                double heavyGrowth = EvalLevelGrowth(skillLevel, heavyQuad, heavyLinear, heavyConst);
                double heavyRate = DefaultCritRate
                    + (Attr(casterNumeric, NumericType.SMASH_Fixed_80) + heavyGrowth
                        - Attr(targetNumeric, NumericType.SMASH_RES_Fixed_82)) / 1000d
                    + heavyRateAdd / 10000d;
                if (x <= heavyRate * 10000d)
                {
                    result = (long)SkillEditorHitResult.Heavy;
                }
            }

            if (result == (long)SkillEditorHitResult.Crit)
            {
                // 暴击才触发受击打断；读条与已出手前摇分别检查自身 Interrupt_2 配置。
                SkillManagerComponent skillManager = target.GetComponent<SkillManagerComponent>();
                skillManager?.InterruptPendingSing();
                skillManager?.InterruptSkillsBeforeTime1();
            }

            ApplyHate(caster, target, hateInit, hateGrowth, skillLevel);
            if (sendHitMsg && Log.IsDebugEnabled)
            {
                Log.Debug($"SkillEditor hit skill={skillId} caster={caster.Id} target={target.Id} x={x} rs={result}");
            }

            return result;
        }

        public static bool RollCrit(Unit caster, Unit target, int critRateAdd)
        {
            NumericComponent casterNumeric = caster?.GetComponent<NumericComponent>();
            NumericComponent targetNumeric = target?.GetComponent<NumericComponent>();
            double critRate = critRateAdd / 10000d
                + Attr(casterNumeric, NumericType.P_CRI_Fixed_70) / 1000d
                - Attr(targetNumeric, NumericType.P_CRI_RES_Fixed_74) / 1000d;
            int x = RandomHelper.RandomNumber(0, 10001);
            return x <= critRate * 10000d;
        }

        /// <summary>等级成长：a×Lv² + b×Lv + c。Lv 为技能等级。</summary>
        private static double EvalLevelGrowth(int level, double quad, double linear, double constant)
        {
            double lv = level < 0 ? 0d : level;
            return quad * lv * lv + linear * lv + constant;
        }

        private static long Attr(NumericComponent numeric, int attrId)
        {
            return numeric?.GetAsLong(attrId) ?? 0;
        }

        private static void ApplyHate(Unit caster, Unit target, float hateInit, float hateGrowth, int skillLevel)
        {
            if (hateInit <= 0f && hateGrowth <= 0f)
            {
                return;
            }

            float hate = hateInit + hateGrowth * (skillLevel - 1);
            if (hate <= 0f)
            {
                return;
            }

            long hateValue = (long)hate;
            if (hateValue <= 0)
            {
                hateValue = 1;
            }
            target.GetComponent<AttackRecordComponent>()?.BeAttacking(caster, -hateValue);
            if (Log.IsDebugEnabled)
            {
                Log.Debug($"SkillEditor hate caster={caster.Id} target={target.Id} value={hate}");
            }
        }
    }
}
