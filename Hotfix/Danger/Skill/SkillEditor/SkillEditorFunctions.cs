using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEngine;

namespace ET
{
    /// <summary>
    /// SkillEditor function handlers。顺序与 DocEditor界面配置.xml 的 function_list 一致。
    /// </summary>
    public static class SkillEditorFunctions
    {
        /// <summary>
        /// 按 DocEditor界面配置.xml 的 function_list 顺序注册。旧名留在对应新函数后面。
        /// </summary>
        public static void RegisterAll()
        {
            // ------  常用函数  ------
            SkillEditorFunctionRegistry.Register("DEFINE_VARIABLE", DefineVariable);        //定义变量
            SkillEditorFunctionRegistry.Register("SET_VARIABLE_VALUE", SetVariableValue);        //变量赋值
            SkillEditorFunctionRegistry.Register("DEFINE_VARIABLE_RAMDOM_VALUE", DefineVariableRamdomValue);        //定义变量-随机值
            SkillEditorFunctionRegistry.Register("CHANCE_TRIGGER", ChanceTrigger);        //概率触发
            SkillEditorFunctionRegistry.Register("LOGIC_RELATION", LogicRelation);        //逻辑运算
            SkillEditorFunctionRegistry.Register("INTERRUPT_CHANT", InterruptChant);        //打断吟唱
            SkillEditorFunctionRegistry.Register("DESTROY_UNIT", DestroyUnit);        //销毁单位
            SkillEditorFunctionRegistry.Register("BREAK", BreakLoop);        //跳出循环
            SkillEditorFunctionRegistry.Register("RETURN_TRUE", ReturnTrue);        //返回成功值
            // ------  发送消息  ------
            SkillEditorFunctionRegistry.Register("INFORM_EVENT_ATTACK", InformEventAttack);        //通知攻击事件
            SkillEditorFunctionRegistry.Register("INFORM_EVENT_DEFENSE", InformEventDefense);        //通知防御事件
            SkillEditorFunctionRegistry.Register("INFORM_EVENT_HEAL", InformEventHeal);        //通知治疗事件
            SkillEditorFunctionRegistry.Register("INFORM_CLIENT_HIT_SUCCESS", InformClientHitSuccess);        //通知客户端命中
            // ------  伤害相关  ------
            SkillEditorFunctionRegistry.Register("SKILL_DAMAGE_CHECK_PHYSICS", SkillDamageCheckPhysics);        //物理技能判定
            SkillEditorFunctionRegistry.Register("SKILL_DAMAGE_CHECK_MAGIC", SkillDamageCheckMagic);        //法术技能判定
            SkillEditorFunctionRegistry.Register("SKILL_DAMAGE_CHECK_HEAL", SkillDamageCheckHeal);        //治疗技能判定
            SkillEditorFunctionRegistry.Register("CALCULATE_PHYSICS_DAMAGE", CalculatePhysicsDamage);        //计算物理伤害
            SkillEditorFunctionRegistry.Register("CALCULATE_MAGIC_DAMAGE", CalculateMagicDamage);        //计算法术伤害
            SkillEditorFunctionRegistry.Register("CALCULATE_HEAL_DAMAGE", CalculateHealDamage);        //计算治疗量
            // ------  BUFF  ------
            SkillEditorFunctionRegistry.Register("ADD_BUFF", AddBuff);        //添加BUFF
            SkillEditorFunctionRegistry.Register("ADD_BUFF_CONTROL", AddBuffControl);        //旧版添加控制BUFF
            SkillEditorFunctionRegistry.Register("ADD_DEBUFF_NO_CONTROL", AddDebuffNoControl);        //添加负面BUFF
            SkillEditorFunctionRegistry.Register("ADD_DEBUFF_CONTROL", AddDebuffControl);        //添加控制BUFF
            SkillEditorFunctionRegistry.Register("REMOVE_BUFF", RemoveBuff);        //移除BUFF
            SkillEditorFunctionRegistry.Register("REMOVE_BUFF_RANDOM", RemoveBuffRandom);        //移除BUFF-随机
            SkillEditorFunctionRegistry.Register("REMOVE_BUFF_GROUP", RemoveBuffGroup);        //移除BUFF组
            SkillEditorFunctionRegistry.Register("BUFF_DATA_SET", BuffDataSet);        //BUFF-数据设置
            SkillEditorFunctionRegistry.Register("SET_BUFF_DATA", SetBuffDataLegacy);        //旧版 BUFF-数据设置
            SkillEditorFunctionRegistry.Register("BUFF_DATA_GET", BuffDataGet);        //BUFF-数据获取
            SkillEditorFunctionRegistry.Register("GET_BUFF_DATA", GetBuffDataLegacy);        //旧版 BUFF-数据获取
            // ------  获取参数  ------
            SkillEditorFunctionRegistry.Register("GET_UNIT_TYPEID", GetUnitTypeId);        //获取单位类型
            SkillEditorFunctionRegistry.Register("GET_UNIT_LEVEL", GetUnitLevel);        //获取单位等级
            SkillEditorFunctionRegistry.Register("GET_UNIT_ATTRIBUTE", GetUnitAttribute);        //获取单位属性
            SkillEditorFunctionRegistry.Register("GET_HP_PERCENT", GetHpPercent);        //获取HP百分比-小数
            SkillEditorFunctionRegistry.Register("GET_SKILL_LEVEL", GetSkillLevel);        //获取技能等级
            SkillEditorFunctionRegistry.Register("GET_BUFF_STACK", GetBuffLevel);        //获取BUFF层数
            SkillEditorFunctionRegistry.Register("GET_BUFF_LEVEL", GetBuffLevel);        //旧版获取BUFF层数
            SkillEditorFunctionRegistry.Register("GET_BUFF_TIME", GetBuffTime);        //获取BUFF剩余时间（毫秒）
            SkillEditorFunctionRegistry.Register("GET_RANDOM_TARGET", GetRandomUnit);        //获取随机目标
            SkillEditorFunctionRegistry.Register("GET_RANDOM_UNIT", GetRandomUnit);        //旧版获取随机目标
            SkillEditorFunctionRegistry.Register("GET_POINT_DISTANCE", GetPointDistance);        //获取两点之间距离
            SkillEditorFunctionRegistry.Register("GET_POINT_DIRECTION", GetPointDirection);        //获取两点之间朝向
            // ------  条件检测  ------
            SkillEditorFunctionRegistry.Register("IS_DEAD", IsDead);        //是否死亡
            SkillEditorFunctionRegistry.Register("IS_DYING", IsDying);        //是否濒死
            SkillEditorFunctionRegistry.Register("OWN_BUFF", OwnBuff);        //是否拥有BUFF
            SkillEditorFunctionRegistry.Register("HAS_BUFF", HasBuffLegacy);        //旧版是否拥有BUFF
            // ------  设置属性  ------
            SkillEditorFunctionRegistry.Register("CHANGE_CURRENT_HP", ChangeCurrentHp);        //修改生命值
            SkillEditorFunctionRegistry.Register("CHANGE_UNIT_ATTRIBUTE_ADD", ChangeUnitAttributeAdd);        //修改属性
            SkillEditorFunctionRegistry.Register("CHANGE_UNIT_SPEED", ChangeUnitSpeed);        //修改速度（按配置倍率连乘）
            SkillEditorFunctionRegistry.Register("CHANGE_UNIT_ATTACK_DISTANCE", ChangeUnitAttackDistance);        //修改射程（按 Type2 累加）
            SkillEditorFunctionRegistry.Register("CHANGE_GLOBAL_CD", ChangeGlobalCd);        //修改公共CD
            SkillEditorFunctionRegistry.Register("CHANGE_SKILL_CURRENT_CD", ChangeSkillCurrentCd);        //修改技能当前CD
            SkillEditorFunctionRegistry.Register("CHANGE_SKILL_CURRENT_CD_MULTIPLE", ChangeSkillCurrentCdMultiple);        //修改技能当前CD-批量
            SkillEditorFunctionRegistry.Register("SET_UNIT_CHOOSE_STATUS", SetUnitChooseStatus);        //设置无法选中状态
            SkillEditorFunctionRegistry.Register("SET_UNIT_MOCK_TARGET", SetUnitMockTarget);        //设置嘲讽目标
            SkillEditorFunctionRegistry.Register("DEL_UNIT_MOCK_TARGET", DelUnitMockTarget);        //取消嘲讽目标
            // ------  进行位移  ------
            SkillEditorFunctionRegistry.Register("DISPLACEMENT_TO_TARGET", DisplacementToTarget);        //指定目标位移
            SkillEditorFunctionRegistry.Register("DISPLACEMENT_TO_POINT", DisplacementToPoint);        //指定地点位移
            SkillEditorFunctionRegistry.Register("DISPLACEMENT_TO_DIRECTION", DisplacementToDirection);        //指定朝向位移
            SkillEditorFunctionRegistry.Register("SET_UNIT_DIRECTION", SetUnitDirection);        //设置单位朝向
            SkillEditorFunctionRegistry.Register("SET_DIR", SetUnitDirection);        //旧版设置单位朝向
            // ------  创建单位  ------
            SkillEditorFunctionRegistry.Register("CREATE_SUMMON", CreateSummon);        //创建技能体
            SkillEditorFunctionRegistry.Register("UNIT_ADD_SUMMON", CreateSummonLegacy);        //旧版创建技能体
            SkillEditorFunctionRegistry.Register("SET_SUMMON_TARGET", SetSummonTarget);        //设置技能体目标 xx
            SkillEditorFunctionRegistry.Register("SET_UNIT_TARGET", SetSummonTarget);        //旧版设置技能体目标
            // ------  护盾  ------
            // ------  暂时不用  ------
            SkillEditorFunctionRegistry.Register("CHANGE_UNIT_ATTRIBUTE_PERCENT", ChangeUnitAttributePercent);        //修改属性-比例
        }

        // ------  常用函数  ------

        /// <summary>
        /// 定义变量（DEFINE_VARIABLE）
        /// 0 变量名
        /// 1 初始值
        /// </summary>
        private static void DefineVariable(SkillEditorFunctionContext ctx)
        {

            string varName = ctx.ResolveVarName(ctx.GetParamRaw(0));

            if (string.IsNullOrEmpty(varName)) { return; }

            // Keep literal as string (false / 0.5 / 100) for LOGIC_RELATION comparisons.

            ctx.SetVariable(varName, ctx.GetParamRaw(1).Trim());

        }

        /// <summary>
        /// 变量赋值（SET_VARIABLE_VALUE）
        /// 0 变量名
        /// 1 值
        /// </summary>
        private static void SetVariableValue(SkillEditorFunctionContext ctx)
        {

            string varName = ctx.ResolveVarName(ctx.GetParamRaw(0));

            if (string.IsNullOrEmpty(varName)) { return; }

            ctx.SetVariable(varName, ctx.ResolveParam(ctx.GetParamRaw(1)));

        }

        /// <summary>
        /// 定义变量-随机值（DEFINE_VARIABLE_RAMDOM_VALUE）
        /// 0 变量名
        /// 1 最小值（默认 1）
        /// 2 最大值（默认 10000）
        /// </summary>
        private static void DefineVariableRamdomValue(SkillEditorFunctionContext ctx)
        {

            string varName = ctx.ResolveVarName(ctx.GetParamRaw(0));

            if (string.IsNullOrEmpty(varName)) { return; }

            int minVal = ctx.GetParamInt(1, 1);

            int maxVal = ctx.GetParamInt(2, 10000);

            if (minVal > maxVal)
            {
                int tmp = minVal;

                minVal = maxVal;

                maxVal = tmp;

            }

            long randomValue = RandomHelper.RandomNumber(minVal, maxVal);

            ctx.SetVariable(varName, randomValue.ToString(CultureInfo.InvariantCulture));

        }

        /// <summary>
        /// 概率触发（CHANCE_TRIGGER）
        /// 0 概率 0.01%（默认 10000）
        /// 1 是否受属性影响：0 否（默认），1 软控（180/184），2 硬控（181/185）。
        /// 命中取原施法者，抵抗取当前目标；BUFF 回调仍取原施法者，不取 BUFF 持有者。
        /// 最终万分率 = clamp(基础概率 * max(0, 1 + 命中 / 1000 - 抵抗 / 1000), 0, 10000)。
        /// </summary>
        private static void ChanceTrigger(SkillEditorFunctionContext ctx)
        {
            double rate = ctx.GetParamInt(0, 10000);
            int attributeMode = ctx.GetParamInt(1, 0);
            if (attributeMode == 1 || attributeMode == 2)
            {
                Unit caster = ctx.Handler.TheUnitFrom;
                Unit target = ctx.Handler.TheUnitTarget;
                if (caster == null || target == null)
                {
                    ctx.LastConditionResult = false;
                    ctx.SetVariable("rs", 0);
                    return;
                }

                int hitType = attributeMode == 1 ? NumericType.Attr_180 : NumericType.Attr_181;
                int resistType = attributeMode == 1 ? NumericType.Attr_184 : NumericType.Attr_185;
                long hitPoints = caster.GetComponent<NumericComponent>().GetAsLong(hitType);
                long resistPoints = target.GetComponent<NumericComponent>().GetAsLong(resistType);
                rate *= Math.Max(0d, 1d + hitPoints / 1000d - resistPoints / 1000d);
            }

            rate = Math.Max(0d, Math.Min(rate, 10000d));
            bool hit = rate >= 10000 || RandomHelper.RandomNumber(0, 10000) < rate;

            ctx.LastConditionResult = hit;

            ctx.SetVariable("rs", hit ? 1 : 0);

        }

        /// <summary>
        /// 逻辑运算（LOGIC_RELATION）
        /// 0 参数1
        /// 1 关系
        /// 2 参数2
        /// </summary>
        private static void LogicRelation(SkillEditorFunctionContext ctx)
        {

            string left = ctx.ResolveParam(ctx.GetParamRaw(0));

            string op = ctx.GetParamRaw(1).Trim();

            string right = ctx.ResolveParam(ctx.GetParamRaw(2));

            bool result = CompareLogic(left, right, op);

            ctx.LastConditionResult = result;

            ctx.SetVariable("rs", result ? 1 : 0);
        }

        /// <summary>
        /// 打断吟唱（INTERRUPT_CHANT）
        /// 0 概率 0.01%（默认 10000）
        /// 只打断当前循环目标的吟唱读条（尚未 OnUseSkill）。已进 Skills 正在生效的技能不处理。
        /// </summary>
        private static void InterruptChant(SkillEditorFunctionContext ctx)
        {
            int rate = ctx.GetParamInt(0, 10000);
            if (rate < 0) { rate = 0; }
            if (rate > 10000) { rate = 10000; }

            bool hit = rate >= 10000 || RandomHelper.RandomNumber(0, 10000) < rate;
            ctx.LastConditionResult = hit;
            ctx.SetVariable("rs", hit ? 1 : 0);
            if (!hit)
            {
                return;
            }

            Unit target = ctx.Handler?.TheUnitTarget;
            if (target == null || target.IsDisposed)
            {
                ctx.LastConditionResult = false;
                ctx.SetVariable("rs", 0);
                return;
            }

            if (target.Type == UnitType.Monster)
            {
                // 怪物吟唱在服务器读条（SingSkillCmd），清前摇即可
                target.GetComponent<SkillManagerComponent>()?.InterruptPendingSing();
            }
            else if (target.Type == UnitType.Player)
            {
                // 玩家先接收明确的打断通知，再同步清除读条和抬手硬直。
                int pendingId = target.GetComponent<StateComponent>().SingingSkillId;
                if (pendingId != 0)
                {
                    MessageHelper.Broadcast(target, new M2C_SkillInterruptResult { UnitId = target.Id, SkillId = pendingId });
                }
                LDSkillHelper.EndSingingRigidity(target, true);
                MessageHelper.Broadcast(target, new M2C_SingingUpdate()
                {
                    UnitId = target.Id,
                    StateType = SingingUpdateKind.Singing,
                    StateValue = "0_0",
                    StateOperateType = 2,
                    StateTime = 0,
                });
            }

            if (Log.IsDebugEnabled)
            {
                Log.Debug($"INTERRUPT_CHANT skill={ctx.SkillId} target={target.Id} rate={rate}");
            }
        }

        /// <summary>
        /// 销毁单位（DESTROY_UNIT）
        /// 0 单位（默认 [自己] caster）
        /// </summary>
        private static void DestroyUnit(SkillEditorFunctionContext ctx)
        {
            Unit unit = ctx.ResolveUnit(ctx.GetParamRaw(0));
            if (unit == null || unit.IsDisposed || unit.Type == UnitType.Player)
            {
                return;
            }

            unit.GetParent<UnitComponent>()?.Remove(unit.Id);
            if (Log.IsDebugEnabled) Log.Debug($"DESTROY_UNIT unit={unit.Id}");
        }

        /// <summary>
        /// 跳出循环（BREAK）
        /// </summary>
        private static void BreakLoop(SkillEditorFunctionContext ctx)
        {
            ctx.SetVariable("__break", 1);
        }

        /// <summary>
        /// 返回成功值（RETURN_TRUE）
        /// </summary>
        private static void ReturnTrue(SkillEditorFunctionContext ctx)
        {

            ctx.LastConditionResult = true;

            ctx.SetVariable("rs", 1);

        }

        // ------  发送消息  ------

        /// <summary>
        /// 通知攻击事件（INFORM_EVENT_ATTACK）
        /// 0 施法者（默认 [自己] caster）
        /// 1 目标（默认 [自己] caster）
        /// 通知目标触发攻击事件。
        /// </summary>
        private static void InformEventAttack(SkillEditorFunctionContext ctx)
        {
            Unit caster = ctx.ResolveUnit(ctx.GetParamRaw(0));
            Unit target = ctx.ResolveUnit(ctx.GetParamRaw(1));
            if (caster == null || target == null)
            {
                return;
            }

            target.GetComponent<SkillPassiveComponent>()?.OnTrigegerPassiveSkill(
                    SkillPassiveTypeEnum.AttackAll, caster.Id, ctx.SkillId);

            if (Log.IsDebugEnabled) Log.Debug($"INFORM_EVENT_ATTACK skill={ctx.SkillId} caster={(caster?.Id ?? 0)} target={(target?.Id ?? 0)}");
        }

        /// <summary>
        /// 通知防御事件（INFORM_EVENT_DEFENSE）
        /// 0 施法者（默认 [自己] caster）
        /// 1 目标（默认 [目标] target）
        /// 通知目标触发防御事件。
        /// </summary>
        private static void InformEventDefense(SkillEditorFunctionContext ctx)
        {
            Unit caster = ctx.ResolveUnit(ctx.GetParamRaw(0));
            Unit target = ctx.ResolveUnit(ctx.GetParamRaw(1));

            // 防御被动尚未接入；不能在这里复用攻击事件。
            if (Log.IsDebugEnabled) Log.Debug($"INFORM_EVENT_DEFENSE skill={ctx.SkillId} caster={(caster?.Id ?? 0)} target={(target?.Id ?? 0)}");
        }

        /// <summary>
        /// 通知治疗事件（INFORM_EVENT_HEAL）
        /// 0 施法者（默认 [自己] caster）
        /// 1 目标（默认 [目标] target）
        /// 飘字用 CALCULATE_HEAL_DAMAGE 写入的 healTotal，没有则用 damageTotal。
        /// </summary>
        private static void InformEventHeal(SkillEditorFunctionContext ctx)
        {
            Unit caster = ctx.ResolveUnit(ctx.GetParamRaw(0));
            Unit target = ctx.ResolveUnit(ctx.GetParamRaw(1));
            if (target == null || target.IsDisposed)
            {
                return;
            }

            long rs = ctx.GetVariable("rs", (long)SkillEditorHitResult.Hit);
            long healTotal = ctx.GetVariable("healTotal", 0);
            if (healTotal <= 0)
            {
                healTotal = ctx.GetVariable("damageTotal", 0);
            }

            ctx.SetVariable("healTotal", healTotal);
            SendHealNotice(ctx, caster, target, healTotal);

            if (Log.IsDebugEnabled)
            {
                Log.Debug($"INFORM_EVENT_HEAL skill={ctx.SkillId} caster={(caster?.Id ?? 0)} target={target.Id} heal={healTotal} rs={rs}");
            }
        }

        /// <summary>同一次治疗只通知一次，兼容治疗事件和通用命中通知同时配置。</summary>
        private static void SendHealNotice(SkillEditorFunctionContext ctx, Unit caster, Unit target, long healTotal)
        {
            if (healTotal <= 0 || ctx.GetVariable("__healNoticeSent", 0) != 0)
            {
                return;
            }

            long rs = ctx.GetVariable("rs", (long)SkillEditorHitResult.Hit);
            SkillEditorHitResult hitType = rs >= (long)SkillEditorHitResult.Crit ? SkillEditorHitResult.HealCrit : SkillEditorHitResult.Heal;
            SendNumbericChangeHelper.InformClientHit(caster, target, (long)hitType, healTotal, ctx.SkillId);
            ctx.SetVariable("__healNoticeSent", 1);
        }

        /// <summary>
        /// 通知客户端命中（INFORM_CLIENT_HIT_SUCCESS）
        /// 0 施法者（默认 [自己] caster）
        /// 1 目标（默认 [目标] target）
        /// 2 技能ID（默认 skill_id）
        /// 3 技能等级（默认 level）
        /// 按变量 rs 与 damageTotal 通知客户端飘字（命中、闪避、暴击、格挡等）。
        /// </summary>
        private static void InformClientHitSuccess(SkillEditorFunctionContext ctx)
        {
            Unit caster = ctx.ResolveUnit(ctx.GetParamRaw(0));
            Unit target = ctx.ResolveUnit(ctx.GetParamRaw(1));
            int skillId = ctx.GetParamInt(2, ctx.SkillId);
            int level = ctx.GetParamInt(3, ctx.SkillLevel);

            //闪避  68
            //暴击  70
            //抗暴  74
            //重击  80
            //化解  82
            //格挡  84
            //穿心  86
            //抵抗  
            /*
            < param desc = "控制类型" type = "string" >

            < option > [眩晕] EFFECT_CONTROL_STUN </ option >

            < option > [冰冻] EFFECT_CONTROL_FREEZE </ option >

            < option > [石化] EFFECT_CONTROL_PETRIFY </ option >

            < option > [缠绕] EFFECT_CONTROL_ENTANGLE </ option >

            < option > [沉睡] EFFECT_CONTROL_SLEEP </ option >

            < option > [定身] EFFECT_CONTROL_ROOT </ option >

            < option > [沉默] EFFECT_CONTROL_SILENCE </ option >

            < option > [减速] EFFECT_CONTROL_SLOW </ option >

            添加负面buff
            */

            if (target == null || target.IsDisposed)
            {
                return;
            }

            if (ctx.Variables.ContainsKey("healTotal"))
            {
                SendHealNotice(ctx, caster, target, ctx.GetVariable("healTotal", 0));
                return;
            }

            // 未配置单独判定的持续伤害，与伤害计算保持一致，默认按普通命中通知。
            long rs = ctx.GetVariable("rs", (long)SkillEditorHitResult.Hit);
            long totalDamage = ctx.GetVariable("damageTotal", 0);

            SendNumbericChangeHelper.InformClientHit(caster, target, rs, totalDamage, skillId);

            //TriggerPassiveEvent(caster, target, SkillPassiveTypeEnum.AllSkill_17, skillId);
            //TriggerPassiveEvent(target, caster, SkillPassiveTypeEnum.AllSkill_17, skillId);
            if (Log.IsDebugEnabled) Log.Debug($"INFORM_CLIENT_HIT_SUCCESS caster={(caster?.Id ?? 0)} target={target.Id} skill={skillId} level={level} rs={rs} damage={totalDamage}");
        }

        // ------  伤害相关  ------

        /// <summary>
        /// 物理技能判定（SKILL_DAMAGE_CHECK_PHYSICS）
        /// 0 施法者（默认 [自己] caster）
        /// 1 目标（默认 [目标] target）
        /// 2 技能ID（默认 skill_id）
        /// 3 技能等级（默认 level）
        /// 4 可否暴击（默认 [是] true）
        /// 5 可否重击（默认 [是] true）
        /// 6 可否闪避（默认 [是] true）
        /// 7 可否格挡（默认 [是] true）
        /// 8 暴击加成 0.01%（默认 0）
        /// 9 重击加成 0.01%（默认 0）
        /// 10 命中加成 0.01%（默认 0）
        /// 11 暴击 二次项（默认 0）
        /// 12 暴击 一次项（默认 0）
        /// 13 暴击 常数项（默认 0）
        /// 14 重击 二次项（默认 0）
        /// 15 重击 一次项（默认 0）
        /// 16 重击 常数项（默认 0）
        /// 17 命中 二次项（默认 0）
        /// 18 命中 一次项（默认 0）
        /// 19 命中 常数项（默认 0）
        /// 命中率 = (命中 + 二次项×Lv² + 一次项×Lv + 常数项 - 闪避) / 1000 + 命中加成 / 10000。默认命中 950 即 95%。
        /// 暴击率 = (暴击 + 二次项×Lv² + 一次项×Lv + 常数项 - 抗暴) / 1000 + 暴击加成 / 10000。默认暴击 50 即 5%。
        /// 重击率 = 0.05 + (重击 + 二次项×Lv² + 一次项×Lv + 常数项 - 化解) / 1000 + 重击加成 / 10000。Lv 为技能等级。
        /// 与法术判定共用 RunDamageCheck。
        /// </summary>
        private static void SkillDamageCheckPhysics(SkillEditorFunctionContext ctx)
        {
            RunDamageCheck(ctx, SkillEditorDamageKind.Physics);
        }

        /// <summary>
        /// 法术技能判定（SKILL_DAMAGE_CHECK_MAGIC）
        /// 0 施法者（默认 [自己] caster）
        /// 1 目标（默认 [目标] target）
        /// 2 技能ID（默认 skill_id）
        /// 3 技能等级（默认 level）
        /// 4 可否暴击（默认 [是] true）
        /// 5 可否重击（默认 [是] true）
        /// 6 可否闪避（默认 [是] true）
        /// 7 可否格挡（默认 [是] true）
        /// 8 暴击加成 0.01%（默认 0）
        /// 9 重击加成 0.01%（默认 0）
        /// 10 命中加成 0.01%（默认 0）
        /// 11~19 与物理判定相同（暴击/重击/命中的二次项、一次项、常数项）
        /// 与物理判定共用 RunDamageCheck。
        /// </summary>
        private static void SkillDamageCheckMagic(SkillEditorFunctionContext ctx)
        {
            RunDamageCheck(ctx, SkillEditorDamageKind.Magic);
        }

        /// <summary>
        /// 治疗技能判定（SKILL_DAMAGE_CHECK_HEAL）
        /// 0 施法者（默认 [自己] caster）
        /// 1 目标（默认 [目标] target）
        /// 2 技能ID（默认 skill_id）
        /// 3 技能等级（默认 level）
        /// 4 可否暴击（默认 [是] true）
        /// 5 暴击加成 0.01%（默认 0）
        /// </summary>
        private static void SkillDamageCheckHeal(SkillEditorFunctionContext ctx)

        {

            Unit caster = ctx.ResolveUnit(ctx.GetParamRaw(0));

            Unit target = ctx.ResolveUnit(ctx.GetParamRaw(1));

            int skillId = ctx.GetParamInt(2, ctx.SkillId);

            int level = ctx.GetParamInt(3, ctx.SkillLevel);

            bool canCrit = ctx.GetParamBool(4, true);

            int critRateAdd = ctx.GetParamInt(5, 0);

            if (caster == null || target == null)

            {

                ctx.SetVariable("rs", (long)SkillEditorHitResult.Miss);

                ctx.LastConditionResult = false;

                return;

            }

            long rs = (long)SkillEditorHitResult.Hit;

            if (canCrit && SkillEditorContionHelper.RollCrit(caster, target, critRateAdd))
            {
                rs = (long)SkillEditorHitResult.Crit;
            }

            ctx.SetVariable("rs", rs);

            ctx.LastConditionResult = rs > 0;

            if (Log.IsDebugEnabled) Log.Debug($"SKILL_DAMAGE_CHECK_HEAL skill={skillId} level={level} caster={caster.Id} target={target.Id} rs={rs}");

        }

        /// <summary>
        /// 计算物理伤害（CALCULATE_PHYSICS_DAMAGE）
        /// 执行顺序与公式见 Document/技能编辑器计算物理伤害.txt；下标从 0 开始，共 41 项。
        /// 0 施法者（默认 [自己] caster）
        /// 1 目标（默认 [目标] target）
        /// 2 技能ID（默认 skill_id）
        /// 3 技能等级（默认 level）
        /// 4 物理威力 1=100%
        /// 5 法术威力 1=100%（默认 0）
        /// 6 物防威力 1=100%（默认 0）
        /// 7 法防威力 1=100%（默认 0）
        /// 8 最小攻击附加 二次项（默认 0）
        /// 9 最小攻击附加 一次项（默认 0）
        /// 10 最小攻击附加 常数项（默认 0）
        /// 11 最大攻击附加 二次项（默认 0）
        /// 12 最大攻击附加 一次项（默认 0）
        /// 13 最大攻击附加 常数项（默认 0）
        /// 14 额外加成属性1（默认 0）
        /// 15 额外加成系数1（默认 0）
        /// 16 额外加成属性2（默认 0）
        /// 17 额外加成系数2（默认 0）
        /// 18 无视防御比例 1=100%（默认 0）
        /// 19 无视最小防御（默认 0）
        /// 20 无视最大防御（默认 0）
        /// 21 暴击伤害加成 1=100%（默认 0）
        /// 22 施法者最大生命比例附伤 1=100%（默认 0）
        /// 23 施法者生命附伤最大值（默认 0）
        /// 24 目标最大生命比例附伤 1=100%（默认 0）
        /// 25 目标生命附伤最大值（默认 0）
        /// 26 生命附伤是否受伤害减免（默认 [是] true）
        /// 27 水系附伤（默认 0）
        /// 28 火系附伤（默认 0）
        /// 29 风系附伤（默认 0）
        /// 30 雷系附伤（默认 0）
        /// 31 毒系附伤（默认 0）
        /// 32 是否计算附伤属性（默认 [是] true；false 时不计施法者 Attribute 130~139，仍计算技能附伤及目标抵抗）
        /// 33 常规伤害吸血 1=100%（默认 0）
        /// 34 生命附伤吸血 1=100%（默认 0）
        /// 35 五系附伤吸血 1=100%（默认 0）
        /// 36 常规伤害分摊数（默认 1）
        /// 37 生命伤害分摊数（默认 1）
        /// 38 五系伤害分摊数（默认 1）
        /// 39 无视护盾（默认 [否] false；当前护盾扣减尚未接入）
        /// 40 仇恨倍率（默认 1；当前仅调试日志，未参与仇恨结算）
        /// </summary>
        private static void CalculatePhysicsDamage(SkillEditorFunctionContext ctx)
        {
            SkillEditorDamageHelper.CalculateDamage(ctx, SkillEditorDamageKind.Physics);
        }

        /// <summary>
        /// 计算法术伤害（CALCULATE_MAGIC_DAMAGE）
        /// 执行顺序与公式见 Document/技能编辑器计算物理伤害.txt；下标从 0 开始，共 41 项。
        /// 0 施法者（默认 [自己] caster）
        /// 1 目标（默认 [目标] target）
        /// 2 技能ID（默认 skill_id）
        /// 3 技能等级（默认 level）
        /// 4 物理威力 1=100%（默认 0）
        /// 5 法术威力 1=100%
        /// 6 物防威力 1=100%（默认 0）
        /// 7 法防威力 1=100%（默认 0）
        /// 8 最小攻击附加 二次项（默认 0）
        /// 9 最小攻击附加 一次项（默认 0）
        /// 10 最小攻击附加 常数项（默认 0）
        /// 11 最大攻击附加 二次项（默认 0）
        /// 12 最大攻击附加 一次项（默认 0）
        /// 13 最大攻击附加 常数项（默认 0）
        /// 14 额外加成属性1（默认 0）
        /// 15 额外加成系数1（默认 0）
        /// 16 额外加成属性2（默认 0）
        /// 17 额外加成系数2（默认 0）
        /// 18 无视防御比例 1=100%（默认 0）
        /// 19 无视最小防御（默认 0）
        /// 20 无视最大防御（默认 0）
        /// 21 暴击伤害加成 1=100%（默认 0）
        /// 22 施法者最大生命比例附伤 1=100%（默认 0）
        /// 23 施法者生命附伤最大值（默认 0）
        /// 24 目标最大生命比例附伤 1=100%（默认 0）
        /// 25 目标生命附伤最大值（默认 0）
        /// 26 生命附伤是否受伤害减免（默认 [是] true）
        /// 27 水系附伤（默认 0）
        /// 28 火系附伤（默认 0）
        /// 29 风系附伤（默认 0）
        /// 30 雷系附伤（默认 0）
        /// 31 毒系附伤（默认 0）
        /// 32 是否计算附伤属性（默认 [是] true；false 时不计施法者 Attribute 130~139，仍计算技能附伤及目标抵抗）
        /// 33 常规伤害吸血 1=100%（默认 0）
        /// 34 生命附伤吸血 1=100%（默认 0）
        /// 35 五系附伤吸血 1=100%（默认 0）
        /// 36 常规伤害分摊数（默认 1）
        /// 37 生命伤害分摊数（默认 1）
        /// 38 五系伤害分摊数（默认 1）
        /// 39 无视护盾（默认 [否] false；当前护盾扣减尚未接入）
        /// 40 仇恨倍率（默认 1；当前仅调试日志，未参与仇恨结算）
        /// </summary>
        private static void CalculateMagicDamage(SkillEditorFunctionContext ctx)
        {
            SkillEditorDamageHelper.CalculateDamage(ctx, SkillEditorDamageKind.Magic);
        }

        /// <summary>
        /// 计算治疗量（CALCULATE_HEAL_DAMAGE）
        /// 0 施法者（默认 [自己] caster）
        /// 1 目标（默认 [目标] target）
        /// 2 技能ID（默认 skill_id）
        /// 3 技能等级（默认 level）
        /// 4 物理威力 1=100%（默认 0）
        /// 5 法术威力 1=100%（默认 0）
        /// 6 物防威力 1=100%（默认 0）
        /// 7 法防威力 1=100%（默认 0）
        /// 8 最小攻击附加 二次项（默认 0）
        /// 9 最小攻击附加 一次项（默认 0）
        /// 10 最小攻击附加 常数项（默认 0）
        /// 11 最大攻击附加 二次项（默认 0）
        /// 12 最大攻击附加 一次项（默认 0）
        /// 13 最大攻击附加 常数项（默认 0）
        /// 14 额外加成属性1（默认 [念] 4）
        /// 15 额外加成系数1（默认 0）
        /// 16 额外加成属性2（默认 0）
        /// 17 额外加成系数2（默认 0）
        /// 18 暴击治疗加成 1=100%（默认 0）
        /// 19 施法者最大生命比例治疗 1=100%（默认 0）
        /// 20 施法者生命治疗最大值（默认 0）
        /// 21 目标最大生命比例治疗 1=100%（默认 0）
        /// 22 目标生命治疗最大值（默认 0）
        /// 23 常规治疗分摊数（默认 1）
        /// 24 生命治疗分摊数（默认 1）
        /// 25 仇恨倍率（默认 1）
        /// </summary>
        private static void CalculateHealDamage(SkillEditorFunctionContext ctx)
        {
            SkillEditorDamageHelper.CalculateHeal(ctx);
        }

        // ------  BUFF  ------

        /// <summary>
        /// 添加BUFF（ADD_BUFF）
        /// 0 施法者（默认 [自己] caster）
        /// 1 目标（默认 [目标] target）
        /// 2 BUFF_ID
        /// 3 作用延迟（毫秒），4 作用间隔（毫秒），5 作用次数。
        /// 6 无视免疫（默认 [否] false），7 BUFF等级（默认 level）。
        /// 旧版七参数不含延迟，按 0 兼容。
        /// </summary>
        private static void AddBuff(SkillEditorFunctionContext ctx)

        {

            Unit caster = ctx.ResolveUnit(ctx.GetParamRaw(0));

            Unit target = ctx.ResolveUnit(ctx.GetParamRaw(1));

            int buffId = ctx.GetParamInt(2, 0);

            int offset = ctx.Node.Params.Count >= 8 ? 1 : 0;
            int delayMs = offset == 1 ? ctx.GetParamInt(3, 0) : 0;
            int intervalMs = ctx.GetParamInt(3 + offset, 0);
            int tickCount = ctx.GetParamInt(4 + offset, 1);
            bool ignoreImmune = ctx.GetParamBool(5 + offset, false);
            int buffLevel = ctx.GetParamInt(6 + offset, ctx.SkillLevel);

            ApplyBuff(ctx, caster, target, buffId, intervalMs, tickCount, ignoreImmune, buffLevel, delayMs: delayMs);

        }

        /// <summary>
        /// 旧版添加控制BUFF（ADD_BUFF_CONTROL）
        /// 0 施法者
        /// 1 目标
        /// 2 BUFF_ID
        /// 3 作用间隔（毫秒）
        /// 4 作用次数
        /// 5 控制类型
        /// 6 无视免疫
        /// 7 BUFF等级
        /// 参数序与 ADD_DEBUFF_CONTROL 不同，保留给旧技能。
        /// </summary>
        private static void AddBuffControl(SkillEditorFunctionContext ctx)
        {
            Unit caster = ctx.ResolveUnit(ctx.GetParamRaw(0));

            Unit target = ctx.ResolveUnit(ctx.GetParamRaw(1));

            int buffId = ctx.GetParamInt(2, 0);

            int intervalMs = ctx.GetParamInt(3, 0);

            int tickCount = ctx.GetParamInt(4, 1);

            bool ignoreImmune = ctx.GetParamBool(6, false);

            int buffLevel = ctx.GetParamInt(7, ctx.SkillLevel);

            ApplyBuff(ctx, caster, target, buffId, intervalMs, tickCount, ignoreImmune, buffLevel);
        }

        /// <summary>
        /// 添加负面BUFF（ADD_DEBUFF_NO_CONTROL）
        /// 0 施法者（默认 [自己] caster）
        /// 1 目标（默认 [目标] target）
        /// 2 BUFF_ID
        /// 3 作用延迟（毫秒），4 作用间隔（毫秒），5 作用次数（默认 1）。
        /// 6 无视免疫，7 受属性影响持续时间，8 BUFF等级（默认 level）。
        /// 旧版八参数不含延迟，按 0 兼容。
        /// </summary>
        private static void AddDebuffNoControl(SkillEditorFunctionContext ctx)
        {
            AddDebuffInternal(ctx);
        }

        /// <summary>
        /// 添加控制BUFF（ADD_DEBUFF_CONTROL）
        /// 0 施法者（默认 [自己] caster）
        /// 1 目标（默认 [目标] target）
        /// 2 BUFF_ID
        /// 3 作用延迟（毫秒），4 作用间隔（毫秒），5 作用次数。
        /// 6 无视免疫，7 受属性影响持续时间，8 BUFF等级（默认 1）。
        /// 旧版八参数不含延迟，按 0 兼容。
        /// </summary>
        private static void AddDebuffControl(SkillEditorFunctionContext ctx)
        {
            AddDebuffInternal(ctx);
        }

        /// <summary>
        /// 移除BUFF（REMOVE_BUFF）
        /// 0 施法者（默认 [自己] caster）
        /// 1 目标（默认 [目标] target）
        /// 2 BUFF施法者（默认 [不限] NULL）
        /// 3 BUFF_ID
        /// 4 强行清除（默认 [否] false）
        /// 5 触发消失技能（默认 [是] true）
        /// </summary>
        private static void RemoveBuff(SkillEditorFunctionContext ctx)

        {

            Unit target = ctx.ResolveUnit(ctx.GetParamRaw(1));

            if (target == null) { return; }

            long buffFromUnitId = ResolveBuffSourceUnitId(ctx, ctx.GetParamRaw(2));

            int buffId = ctx.GetParamInt(3, 0);

            bool forceRemove = ctx.GetParamBool(4, false);

            bool triggerFadeSkill = ctx.GetParamBool(5, true);

            RemoveBuffById(target, buffFromUnitId, buffId, forceRemove, triggerFadeSkill);

        }

        /// <summary>
        /// 移除BUFF-随机（REMOVE_BUFF_RANDOM）
        /// 0 施法者（默认 [自己] caster）
        /// 1 目标（默认 [目标] target）
        /// 2 BUFF施法者（默认 [不限] NULL）
        /// 3 增益/减益
        /// 4 清除数量
        /// 5 独立清除概率 0.01%（默认 10000）
        /// 6 排除不可清除状态（默认 [是] true）
        /// 7 强行清除（默认 [否] false）
        /// 8 触发消失技能（默认 [是] true）
        /// </summary>
        private static void RemoveBuffRandom(SkillEditorFunctionContext ctx)

        {

            Unit target = ctx.ResolveUnit(ctx.GetParamRaw(1));

            if (target == null) { return; }

            long buffFromUnitId = ResolveBuffSourceUnitId(ctx, ctx.GetParamRaw(2));

            string benefitFilter = ctx.ResolveParam(ctx.GetParamRaw(3));

            int removeCount = ctx.GetParamInt(4, 1);

            int clearRate = ctx.GetParamInt(5, 10000);

            bool excludeNonClearable = ctx.GetParamBool(6, true);

            bool forceRemove = ctx.GetParamBool(7, false);

            bool triggerFadeSkill = ctx.GetParamBool(8, true);

            RemoveBuffRandomInternal(target, buffFromUnitId, benefitFilter, removeCount, clearRate, excludeNonClearable, forceRemove, triggerFadeSkill);

        }

        /// <summary>
        /// 移除BUFF组（REMOVE_BUFF_GROUP）
        /// 0 施法者（默认 [自己] caster）
        /// 1 目标（默认 [目标] target）
        /// 2 BUFF施法者（默认 [不限] NULL）
        /// 3 BUFF组
        /// 4 强行清除（默认 [否] false）
        /// 5 触发消失技能（默认 [是] true）
        /// </summary>
        private static void RemoveBuffGroup(SkillEditorFunctionContext ctx)

        {

            Unit target = ctx.ResolveUnit(ctx.GetParamRaw(1));

            if (target == null) { return; }

            long buffFromUnitId = ResolveBuffSourceUnitId(ctx, ctx.GetParamRaw(2));

            int buffGroup = ctx.GetParamInt(3, 0);

            bool forceRemove = ctx.GetParamBool(4, false);

            bool triggerFadeSkill = ctx.GetParamBool(5, true);

            RemoveBuffGroupInternal(target, buffFromUnitId, buffGroup, forceRemove, triggerFadeSkill);
        }

        /// <summary>
        /// BUFF-数据设置（BUFF_DATA_SET）
        /// 0 施法者（默认 [自己] caster）
        /// 1 BUFF拥有者（默认 [自己] caster）
        /// 2 BUFF_ID
        /// 3 VALUE1
        /// 4 VALUE2
        /// 5 VALUE3
        /// 6 VALUE4
        /// 7 VALUE5
        /// </summary>
        private static void BuffDataSet(SkillEditorFunctionContext ctx)
        {
            Unit owner = ctx.ResolveUnit(ctx.GetParamRaw(1));
            int buffId = ctx.GetParamInt(2, 0);
            if (owner == null || buffId <= 0)
            {
                return;
            }

            string[] values = ctx.GetBuffDataValues(owner, buffId);
            if (values == null)
            {
                return;
            }

            for (int i = 0; i < values.Length; i++)
            {
                // 单位参数转成 ID 保存；数值及其他字符串仍沿用原有参数解析。
                string raw = ctx.GetParamRaw(3 + i);
                Unit valueUnit = ctx.ResolveUnit(raw);
                values[i] = valueUnit != null ? valueUnit.Id.ToString(CultureInfo.InvariantCulture) : ctx.ResolveParam(raw);
            }
        }

        /// <summary>
        /// 旧版 BUFF-数据设置（SET_BUFF_DATA）
        /// 0 BUFF拥有者
        /// 1 BUFF_ID
        /// 3 起 VALUE1～VALUE5
        /// 参数 2 不读。
        /// </summary>
        private static void SetBuffDataLegacy(SkillEditorFunctionContext ctx)
        {
            Unit owner = ctx.ResolveUnit(ctx.GetParamRaw(0));
            int buffId = ctx.GetParamInt(1, 0);
            if (owner == null || buffId <= 0)
            {
                return;
            }

            string[] values = ctx.GetBuffDataValues(owner, buffId);
            if (values == null)
            {
                return;
            }

            for (int i = 0; i < values.Length && 3 + i < ctx.Node.Params.Count; i++)
            {
                string raw = ctx.GetParamRaw(3 + i);
                Unit valueUnit = ctx.ResolveUnit(raw);
                values[i] = valueUnit != null ? valueUnit.Id.ToString(CultureInfo.InvariantCulture) : ctx.ResolveParam(raw);
            }
        }

        /// <summary>
        /// BUFF-数据获取（BUFF_DATA_GET）
        /// 0 施法者（默认 [自己] caster）
        /// 1 BUFF拥有者（默认 [自己] caster）
        /// 2 BUFF_ID
        /// 3 VALUE1
        /// 4 VALUE2
        /// 5 VALUE3
        /// 6 VALUE4
        /// 7 VALUE5
        /// </summary>
        private static void BuffDataGet(SkillEditorFunctionContext ctx)
        {
            Unit owner = ctx.ResolveUnit(ctx.GetParamRaw(1));
            int buffId = ctx.GetParamInt(2, 0);
            if (owner == null || buffId <= 0)
            {
                return;
            }

            string[] values = ctx.GetBuffDataValues(owner, buffId);
            for (int i = 0; i < 5; i++)
            {
                string varName = ctx.ResolveVarName(ctx.GetParamRaw(3 + i));
                if (!string.IsNullOrEmpty(varName))
                {
                    string value = values == null ? string.Empty : values[i] ?? string.Empty;
                    ctx.SetVariable(varName, value);
                }
            }
        }

        /// <summary>
        /// 旧版 BUFF-数据获取（GET_BUFF_DATA）
        /// 0 BUFF拥有者
        /// 1 BUFF_ID
        /// 3 起 VALUE1～VALUE5 变量名
        /// 参数 2 不读。
        /// </summary>
        private static void GetBuffDataLegacy(SkillEditorFunctionContext ctx)
        {
            Unit owner = ctx.ResolveUnit(ctx.GetParamRaw(0));
            int buffId = ctx.GetParamInt(1, 0);
            if (owner == null || buffId <= 0)
            {
                return;
            }

            string[] values = ctx.GetBuffDataValues(owner, buffId);
            for (int i = 0; i < 5; i++)
            {
                string varName = ctx.ResolveVarName(ctx.GetParamRaw(3 + i));
                if (!string.IsNullOrEmpty(varName))
                {
                    string value = values == null ? string.Empty : values[i] ?? string.Empty;
                    ctx.SetVariable(varName, value);
                }
            }
        }

        // ------  获取参数  ------

        /// <summary>
        /// 获取单位类型（GET_UNIT_TYPEID）
        /// 0 变量名（默认 nUnitTypeId）
        /// 1 单位
        /// </summary>
        private static void GetUnitTypeId(SkillEditorFunctionContext ctx)
        {
            string varName = ctx.ResolveVarName(ctx.GetParamRaw(0), "nUnitTypeId");
            Unit unit = ctx.ResolveUnit(ctx.GetParamRaw(1));
            ctx.SetVariable(varName, unit == null ? 0 : (int)unit.Type);
        }

        /// <summary>
        /// 获取单位等级（GET_UNIT_LEVEL）
        /// 0 变量名（默认 nUnitLevel）
        /// 1 单位
        /// </summary>
        private static void GetUnitLevel(SkillEditorFunctionContext ctx)
        {
            string varName = ctx.ResolveVarName(ctx.GetParamRaw(0), "nUnitLevel");
            Unit unit = ctx.ResolveUnit(ctx.GetParamRaw(1));
            ctx.SetVariable(varName, ResolveUnitLevel(unit));
        }

        /// <summary>
        /// 获取单位属性（GET_UNIT_ATTRIBUTE）
        /// 0 变量名
        /// 1 单位
        /// 2 属性
        /// </summary>
        private static void GetUnitAttribute(SkillEditorFunctionContext ctx)
        {
            string varName = ctx.ResolveVarName(ctx.GetParamRaw(0));
            Unit unit = ctx.ResolveUnit(ctx.GetParamRaw(1));
            int numericType = ctx.ResolveNumericType(ctx.GetParamRaw(2), 0);
            if (string.IsNullOrEmpty(varName) || unit == null || numericType <= 0)
            {
                return;
            }

            ctx.SetVariable(varName, ctx.GetUnitNumericValue(unit, numericType, 0));
        }

        /// <summary>
        /// 获取HP百分比-小数（GET_HP_PERCENT）
        /// 0 变量名（默认 nHpPct）
        /// 1 单位
        /// </summary>
        private static void GetHpPercent(SkillEditorFunctionContext ctx)
        {
            string varName = ctx.ResolveVarName(ctx.GetParamRaw(0), "nHpPct");
            Unit unit = ctx.ResolveUnit(ctx.GetParamRaw(1));
            if (unit == null)
            {
                ctx.SetVariable(varName, "0");
                return;
            }

            long hpMax = ctx.GetUnitNumericValue(unit, NumericType.HP_Max_10, 0);
            long hpCurrent = ctx.GetUnitNumericValue(unit, NumericType.HP_Current_8, 0);
            double pct = hpMax <= 0 ? 0d : (double)hpCurrent / hpMax;
            ctx.SetVariable(varName, pct.ToString(CultureInfo.InvariantCulture));
        }

        /// <summary>
        /// 获取技能等级（GET_SKILL_LEVEL）
        /// 0 变量名（默认 nSkillLevel）
        /// 1 技能拥有者
        /// 2 技能ID
        /// </summary>
        private static void GetSkillLevel(SkillEditorFunctionContext ctx)
        {
            string varName = ctx.ResolveVarName(ctx.GetParamRaw(0), "nSkillLevel");
            Unit owner = ctx.ResolveUnit(ctx.GetParamRaw(1));
            int skillId = ctx.GetParamInt(2, ctx.SkillId);
            int level = skillId == ctx.SkillId ? ctx.SkillLevel : 1;
            SkillSetComponentServer skillSet = owner?.GetComponent<SkillSetComponentServer>();
            SkillPro skillPro = skillSet?.GetBySkillID(skillId);
            if (skillPro != null && skillPro.Level > 0)
            {
                level = skillPro.Level;
            }

            ctx.SetVariable(varName, level);
        }

        /// <summary>
        /// 获取BUFF层数（GET_BUFF_STACK）
        /// 0 变量名（默认 nBuffStack）
        /// 1 BUFF拥有者
        /// 2 BUFF_ID
        /// 同时注册旧名 GET_BUFF_LEVEL。
        /// </summary>
        private static void GetBuffLevel(SkillEditorFunctionContext ctx)
        {
            string varName = ctx.ResolveVarName(ctx.GetParamRaw(0), "nBuffStack");
            Unit owner = ctx.ResolveUnit(ctx.GetParamRaw(1));
            int buffId = ctx.GetParamInt(2, 0);
            int stack = 0;
            if (owner != null && buffId > 0)
            {
                BuffManagerComponent buffMgr = owner.GetComponent<BuffManagerComponent>();
                stack = buffMgr?.GetBuffNumber(buffId) ?? 0;
            }

            ctx.SetVariable(varName, stack);
        }

        /// <summary>
        /// 获取BUFF剩余时间（GET_BUFF_TIME）：0变量名（默认 nBuffTime）、1BUFF拥有者、2BUFF_ID。
        /// 沿用同 ID 实例的查找顺序，返回剩余毫秒；不存在、已到期或无有限到期时间时返回0，不推进BUFF回调。
        /// </summary>
        private static void GetBuffTime(SkillEditorFunctionContext ctx)
        {
            string varName = ctx.ResolveVarName(ctx.GetParamRaw(0), "nBuffTime");
            Unit owner = ctx.ResolveUnit(ctx.GetParamRaw(1));
            int buffId = ctx.GetParamInt(2, 0);
            ctx.SetVariable(varName, 0);
            if (owner == null || owner.IsDisposed || buffId <= 0)
            {
                return;
            }

            Buff buff = owner.GetComponent<BuffManagerComponent>()?.FindSameIdBuff(buffId);
            if (buff == null || buff.IsDisposed || buff.BuffEndTime <= 0)
            {
                return;
            }

            ctx.SetVariable(varName, Math.Max(0, buff.BuffEndTime - TimeHelper.ServerNow()));
        }

        /// <summary>
        /// 获取随机目标。对象列表只认 targets，为空直接结束。
        /// 优先级生效取第一个，否则随机。结果只写入变量。
        /// </summary>
        private static void GetRandomUnit(SkillEditorFunctionContext ctx)
        {
            string listName = ctx.ResolveVarName(ctx.GetParamRaw(1), string.Empty);
            if (!string.Equals(listName, "targets", StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            List<long> hurtIds = ctx.Handler.HurtIds;
            if (hurtIds.Count == 0)
            {
                return;
            }

            int index = ctx.GetParamBool(2, true) ? 0 : RandomHelper.RandomNumber(0, hurtIds.Count);
            string varName = ctx.ResolveVarName(ctx.GetParamRaw(0), "target");
            ctx.SetVariable(varName, hurtIds[index]);
        }

        /// <summary>
        /// 获取两点之间距离（GET_POINT_DISTANCE）
        /// 0 变量（默认 nDistance）
        /// 1 起点（默认 [自己] caster）
        /// 2 终点（默认 [目标] target）
        /// </summary>
        private static void GetPointDistance(SkillEditorFunctionContext ctx)
        {
            string varName = ctx.ResolveVarName(ctx.GetParamRaw(0), "nDistance");
            float x1 = ctx.ResolvePositionComponent(ctx.GetParamRaw(1), 'x');
            float z1 = ctx.ResolvePositionComponent(ctx.GetParamRaw(1), 'z');
            float x2 = ctx.ResolvePositionComponent(ctx.GetParamRaw(2), 'x');
            float z2 = ctx.ResolvePositionComponent(ctx.GetParamRaw(2), 'z');
            double distance = Math.Sqrt((x2 - x1) * (x2 - x1) + (z2 - z1) * (z2 - z1));
            ctx.SetVariable(varName, distance.ToString(CultureInfo.InvariantCulture));
        }

        /// <summary>
        /// 获取两点之间朝向（GET_POINT_DIRECTION）
        /// 0 变量x（默认 nDir_x）
        /// 1 变量z（默认 nDir_z）
        /// 2 起点x（默认 [自己] caster.x）
        /// 3 起点z（默认 [自己] caster.z）
        /// 4 终点x（默认 [目标] target.x）
        /// 5 终点z（默认 [目标] target.z）
        /// </summary>
        private static void GetPointDirection(SkillEditorFunctionContext ctx)
        {
            string varNameX = ctx.ResolveVarName(ctx.GetParamRaw(0), "nDir_x");
            string varNameZ = ctx.ResolveVarName(ctx.GetParamRaw(1), "nDir_z");
            float x1 = ctx.ResolvePositionComponent(ctx.GetParamRaw(2), 'x');
            float z1 = ctx.ResolvePositionComponent(ctx.GetParamRaw(3), 'z');
            float x2 = ctx.ResolvePositionComponent(ctx.GetParamRaw(4), 'x');
            float z2 = ctx.ResolvePositionComponent(ctx.GetParamRaw(5), 'z');
            float dx = x2 - x1;
            float dz = z2 - z1;
            float len = (float)Math.Sqrt(dx * dx + dz * dz);
            if (len <= 1e-6f)
            {
                ctx.SetVariable(varNameX, "0");
                ctx.SetVariable(varNameZ, "0");
                return;
            }

            ctx.SetVariable(varNameX, (dx / len).ToString(CultureInfo.InvariantCulture));
            ctx.SetVariable(varNameZ, (dz / len).ToString(CultureInfo.InvariantCulture));
        }

        // ------  条件检测  ------

        /// <summary>
        /// 是否死亡（IS_DEAD）
        /// 0 检测对象（默认 [自己] caster）
        /// </summary>
        private static void IsDead(SkillEditorFunctionContext ctx)
        {
            Unit unit = ctx.ResolveUnit(ctx.GetParamRaw(0));
            bool dead = IsUnitDead(unit);
            ctx.LastConditionResult = dead;
            ctx.SetVariable("rs", dead ? 1 : 0);
        }

        /// <summary>
        /// 是否濒死（IS_DYING）
        /// 0 检测对象（默认 [自己] caster）
        /// </summary>
        private static void IsDying(SkillEditorFunctionContext ctx)
        {
            Unit unit = ctx.ResolveUnit(ctx.GetParamRaw(0));
            bool dying = false;
            if (unit != null && !unit.IsDisposed)
            {
                NumericComponent numeric = unit.GetComponent<NumericComponent>();
                if (numeric != null)
                {
                    dying = numeric.GetAsInt(NumericType.Now_Dead) == 0
                        && numeric.GetAsLong(NumericType.HP_Current_8) <= 0;
                }
            }

            ctx.LastConditionResult = dying;
            ctx.SetVariable("rs", dying ? 1 : 0);
        }

        /// <summary>
        /// 是否拥有BUFF（OWN_BUFF）
        /// 0 检测对象（默认 [自己] caster）
        /// 1 BUFF施法者（默认 [不限] NULL）
        /// 2 BUFF_ID
        /// </summary>
        private static void OwnBuff(SkillEditorFunctionContext ctx)
        {
            Unit unit = ctx.ResolveUnit(ctx.GetParamRaw(0));
            long buffFromUnitId = ResolveBuffSourceUnitId(ctx, ctx.GetParamRaw(1));
            int buffId = ctx.GetParamInt(2, 0);
            bool owned = EvaluateOwnBuff(unit, buffFromUnitId, buffId);
            ctx.LastConditionResult = owned;
            ctx.SetVariable("rs", owned ? 1 : 0);
        }

        /// <summary>
        /// 旧版是否拥有BUFF（HAS_BUFF）
        /// 0 检测对象
        /// 1 BUFF_ID
        /// 不区分 BUFF 施法者。
        /// </summary>
        private static void HasBuffLegacy(SkillEditorFunctionContext ctx)
        {
            Unit unit = ctx.ResolveUnit(ctx.GetParamRaw(0));
            int buffId = ctx.GetParamInt(1, 0);
            bool owned = EvaluateOwnBuff(unit, 0, buffId);
            ctx.LastConditionResult = owned;
            ctx.SetVariable("rs", owned ? 1 : 0);
        }

        // ------  设置属性  ------

        /// <summary>
        /// 修改生命值（CHANGE_CURRENT_HP）
        /// 0 施法者（默认 [自己] caster）
        /// 1 目标（默认 [目标] target）
        /// 2 值（正加负减）
        /// 3 是否飘字（默认 [是] true）
        /// </summary>
        private static void ChangeCurrentHp(SkillEditorFunctionContext ctx)
        {
            Unit caster = ctx.ResolveUnit(ctx.GetParamRaw(0));
            Unit target = ctx.ResolveUnit(ctx.GetParamRaw(1));
            long delta = SkillEditorFunctionContext.ParseLong(ctx.ResolveParam(ctx.GetParamRaw(2)), 0);
            bool notice = ctx.GetParamBool(3, true);
            if (target == null || delta == 0)
            {
                return;
            }

            NumericComponent numeric = target.GetComponent<NumericComponent>();
            numeric?.ApplyChange(caster, NumericType.HP_Current_8, delta, ctx.SkillId, notice);
        }

        /// <summary>
        /// 修改属性（CHANGE_UNIT_ATTRIBUTE_ADD）
        /// 0 施法者（默认 [自己] caster）
        /// 1 目标（默认 [目标] target）
        /// 2 属性
        /// 3 值（正加负减），支持含 level 的四则表达式；BUFF 附加和移除均使用实例保存的等级。
        /// 固定值改属性，配表 ID 直接传（21→100211，27→分项，80→StaticStore）。
        /// 玩家六维先加减点数，再按当前等级、装备和点数重算派生属性，保留其他 BUFF 的战斗层。
        /// </summary>
        private static void ChangeUnitAttributeAdd(SkillEditorFunctionContext ctx)
        {
            Unit caster = ctx.ResolveUnit(ctx.GetParamRaw(0));
            Unit target = ctx.ResolveUnit(ctx.GetParamRaw(1));
            int numericType = ctx.ResolveNumericType(ctx.GetParamRaw(2), 0);
            double deltaDisplay = ctx.GetParamDouble(3);


            if (target == null || numericType <= 0 || Math.Abs(deltaDisplay) < 1e-9)
            {
                return;
            }

            NumericComponent numeric = target.GetComponent<NumericComponent>();
            if (numeric == null)
            {
                return;
            }

            // 切图恢复 BUFF 时尚未创建 AOI，只更新数据，随后由角色创建快照同步最终属性。
            bool notice = target.GetComponent<AOIEntity>() != null;
            numeric.ChangeAttrFixed(caster, numericType, deltaDisplay, ctx.SkillId, notice);
            if (target.Type != UnitType.Player || !RolePointConvertHelper.IsPointType(numericType))
            {
                return;
            }

            // 附加、移除都使用变化后的点数重算；不恢复旧快照，避免覆盖期间换装、升级及其他 BUFF 的加成。
            Function_Fight.UnitUpdateProperty_Base(target, notice, false, RoleAttributeChangeSource.Skill);
            long maxHp = numeric.GetAsLong(NumericType.HP_Max_10);
            if (numeric.GetAsLong(NumericType.HP_Current_8) > maxHp)
            {
                numeric.ApplyValue(caster, NumericType.HP_Current_8, maxHp, ctx.SkillId, notice);
            }

        }

        /// <summary>
        /// 修改速度（CHANGE_UNIT_SPEED）：按编辑器配置的直接倍率修改移动速度。
        /// 0 施法者（默认 [BUFF施法者] buff.parent）
        /// 1 目标（默认 [自己] caster）
        /// 2 直接倍率或含 level 的四则表达式：1.2=加速20%，0.7=减速30%，1=不变，不按千分比转换。
        /// 通用加速：附加配置 1+0.01*level，移除配置 1/(1+0.01*level)；通用减速同理使用减号。
        /// 各次调用按倍率连乘，BUFF 结束不自动恢复，必须由 Skill_Remove / Skill_TimeEnd 的配置乘倒数恢复。
        /// 例：100×1.2×1.3=156；移除30%时乘1/1.3得120，再移除20%时乘1/1.2恢复100。
        /// 不修改16、17的原规则，不作用于迅驰或骑乘后的坐骑速度；无效表达式、非正数、非有限倍率不生效。
        /// </summary>
        private static void ChangeUnitSpeed(SkillEditorFunctionContext ctx)
        {
            Unit target = ctx.ResolveUnit(ctx.GetParamRaw(1));
            if (target == null || target.IsDisposed)
            {
                return;
            }

            string expression = ctx.ResolveParam(ctx.GetParamRaw(2));
            if (string.IsNullOrWhiteSpace(expression) || expression.Length > 512)
            {
                return;
            }

            expression = Regex.Replace(expression, @"\blevel\b", ctx.SkillLevel.ToString(CultureInfo.InvariantCulture));
            if (!Regex.IsMatch(expression, @"\A[0-9eE+\-*/().\s]+\z"))
            {
                return;
            }

            // 只计算本函数明确使用的倍率表达式，不改变其他属性函数的参数解析。
            double multiplier;
            try
            {
                using DataTable table = new DataTable { Locale = CultureInfo.InvariantCulture };
                multiplier = Convert.ToDouble(table.Compute(expression, string.Empty), CultureInfo.InvariantCulture);
            }
            catch (DataException)
            {
                // 编辑器表达式不合法时不修改速度。
                return;
            }
            catch (ArithmeticException)
            {
                // 除零或数值溢出时不修改速度。
                return;
            }

            target.GetComponent<NumericComponent>().MultiplySpeed(multiplier);
        }

        /// <summary>
        /// 修改射程（CHANGE_UNIT_ATTACK_DISTANCE）：0 施法者，1 目标，2 技能表 Type2，3 距离增量（米，正加负减）。
        /// 单位参数沿用 BUFF 的 caster / target / buff.parent / caster.parent 解析；只改目标单位，不修改共享技能表。
        /// 同类技能的 Cast_Range、Search_Range 使用同一增量；移除、到期不自动恢复，由对应技能配置负值抵消。
        /// </summary>
        private static void ChangeUnitAttackDistance(SkillEditorFunctionContext ctx)
        {
            Unit caster = ctx.ResolveUnit(ctx.GetParamRaw(0));
            Unit target = ctx.ResolveUnit(ctx.GetParamRaw(1));
            if (!int.TryParse(ctx.ResolveParam(ctx.GetParamRaw(2)), NumberStyles.Integer, CultureInfo.InvariantCulture, out int skillType2))
            {
                return;
            }

            double value = SkillEditorFunctionContext.ParseDouble(ctx.ResolveParam(ctx.GetParamRaw(3)), 0d);
            if (!LDSkillHelper.ChangeAttackDistance(caster, target, skillType2, value, ctx.SkillId))
            {
                return;
            }

            AIComponent ai = target.GetComponent<AIComponent>();
            if (ai != null)
            {
                ai.RefreshAttackDistance(skillType2);
            }
        }

        /// <summary>
        /// 修改公共CD（CHANGE_GLOBAL_CD）
        /// 0 对象（默认 [自己] caster）
        /// 1 时间（毫秒）正加负减
        /// </summary>
        private static void ChangeGlobalCd(SkillEditorFunctionContext ctx)
        {
            Unit unit = ctx.ResolveUnit(ctx.GetParamRaw(0));
            int deltaMs = ctx.GetParamInt(1, 0);
            SkillManagerComponent skillMgr = unit?.GetComponent<SkillManagerComponent>();
            if (skillMgr == null)
            {
                return;
            }

            // 原公共 CD 对应组 1
            const int globalGroup = 1;
            skillMgr.GroupCDEndTimes.TryGetValue(globalGroup, out long endTime);
            skillMgr.GroupCDEndTimes[globalGroup] = endTime + deltaMs;
            if (Log.IsDebugEnabled) Log.Debug($"CHANGE_GLOBAL_CD unit={unit.Id} deltaMs={deltaMs} publicCd={skillMgr.GroupCDEndTimes[globalGroup]}");
        }

        /// <summary>
        /// 修改技能当前CD（CHANGE_SKILL_CURRENT_CD）
        /// 0 对象（默认 [自己] caster）
        /// 1 技能ID
        /// 2 时间（毫秒）正加负减
        /// </summary>
        private static void ChangeSkillCurrentCd(SkillEditorFunctionContext ctx)
        {
            Unit unit = ctx.ResolveUnit(ctx.GetParamRaw(0));
            int skillId = ctx.GetParamInt(1, 0);
            int deltaMs = ctx.GetParamInt(2, 0);
            SkillManagerComponent skillMgr = unit?.GetComponent<SkillManagerComponent>();
            if (skillMgr == null || skillId <= 0)
            {
                return;
            }

            if (!skillMgr.SkillCDs.TryGetValue(skillId, out SkillCDItem skillCd))
            {
                skillCd = new SkillCDItem();
                skillMgr.SkillCDs.Add(skillId, skillCd);
            }

            skillCd.CDEndTime += deltaMs;
            skillCd.CDPassive += deltaMs;
            if (Log.IsDebugEnabled) Log.Debug($"CHANGE_SKILL_CURRENT_CD unit={unit.Id} skill={skillId} deltaMs={deltaMs}");
        }

        /// <summary>
        /// 修改技能当前CD-批量（CHANGE_SKILL_CURRENT_CD_MULTIPLE）
        /// 0 对象（默认 [自己] caster）
        /// 1 技能类型
        /// 2 时间（毫秒）正加负减
        /// </summary>
        private static void ChangeSkillCurrentCdMultiple(SkillEditorFunctionContext ctx)
        {
            Unit unit = ctx.ResolveUnit(ctx.GetParamRaw(0));
            string skillTypeFilter = ctx.ResolveParam(ctx.GetParamRaw(1)).Trim();
            int deltaMs = ctx.GetParamInt(2, 0);
            SkillManagerComponent skillMgr = unit?.GetComponent<SkillManagerComponent>();
            if (skillMgr == null)
            {
                return;
            }

            SkillSetComponentServer skillSet = unit.GetComponent<SkillSetComponentServer>();
            int changedCount = 0;
            foreach (KeyValuePair<int, SkillCDItem> pair in skillMgr.SkillCDs.ToList())
            {
                if (!ShouldApplySkillCdFilter(skillSet, pair.Key, skillTypeFilter))
                {
                    continue;
                }

                pair.Value.CDEndTime += deltaMs;
                pair.Value.CDPassive += deltaMs;
                changedCount++;
            }

            if (Log.IsDebugEnabled) Log.Debug($"CHANGE_SKILL_CURRENT_CD_MULTIPLE unit={unit.Id} filter={skillTypeFilter} deltaMs={deltaMs} changed={changedCount}");
        }

        /// <summary>
        /// 设置无法选中状态（SET_UNIT_CHOOSE_STATUS）
        /// 0 单位（默认 [自己] caster）
        /// 1 状态（默认 [无法选中] 1）
        /// </summary>
        private static void SetUnitChooseStatus(SkillEditorFunctionContext ctx)
        {
        }

        /// <summary>
        /// 设置嘲讽目标（SET_UNIT_MOCK_TARGET）
        /// 0 施法者（默认 [BUFF施法者] buff.parent）
        /// 1 被嘲讽者（默认 [自己] caster）
        /// 2 目标（默认 [BUFF施法者] buff.parent）
        /// </summary>
        private static void SetUnitMockTarget(SkillEditorFunctionContext ctx)
        {
            Unit tauntSource = ctx.ResolveUnit(ctx.GetParamRaw(0));
            Unit mockedUnit = ctx.ResolveUnit(ctx.GetParamRaw(1));
            Unit mockTarget = ctx.ResolveUnit(ctx.GetParamRaw(2));
            if (mockedUnit == null || mockTarget == null || mockTarget.IsDisposed || !mockedUnit.IsCanAttackUnit(mockTarget))
            {
                return;
            }

            AIComponent ai = mockedUnit.GetComponent<AIComponent>();
            if (mockedUnit.Type == UnitType.Player)
            {
                if (ai == null)
                {
                    ai = mockedUnit.AddComponent<AIComponent, int>(0);
                }
                int occ = mockedUnit.GetComponent<RoleInfoComponentServer>().RoleInfo.Occ;
                int normalSkillId = LDOccupationCategory.Instance.Get(occ).Skill_Normal_Default;
                ai.AISkillIDList.Clear();
                ai.ActDistance = 0f;
                if (LDSkill_BattleCategory.Instance.Contain(normalSkillId))
                {
                    ai.AISkillIDList.Add(normalSkillId);
                    ai.ActDistance = (float)LDSkillHelper.GetCastRange(mockedUnit, LDSkill_BattleCategory.Instance.Get(normalSkillId));
                }
            }
            if (ai == null)
            {
                return;
            }

            ai.ChangeTarget(mockTarget.Id, isMock: true);
            StateComponent state = mockedUnit.GetComponent<StateComponent>();
            if (!state.StateTypeGet(StateTypeEnum.Mock))
            {
                state.StateTypeAdd(StateTypeEnum.Mock);
            }
            if (mockedUnit.Type == UnitType.Player)
            {
                ai.IsRetreat = 0;
                ai.AIDelay = 0;
                mockedUnit.Stop();
                ai.Begin();
                ai.Check();
            }

            if (Log.IsDebugEnabled) Log.Debug($"SET_UNIT_MOCK_TARGET source={(tauntSource?.Id ?? 0)} mocked={mockedUnit.Id} target={mockTarget.Id}");
        }

        /// <summary>
        /// 取消嘲讽目标（DEL_UNIT_MOCK_TARGET）
        /// 0 被嘲讽者（默认 [自己] caster）
        /// </summary>
        private static void DelUnitMockTarget(SkillEditorFunctionContext ctx)
        {
            Unit mockedUnit = ctx.ResolveUnit(ctx.GetParamRaw(0));
            if (mockedUnit == null)
            {
                return;
            }

            mockedUnit.GetComponent<StateComponent>()?.StateTypeRemove(StateTypeEnum.Mock);
        }

        // ------  进行位移  ------

        /// <summary>
        /// 指定目标位移（DISPLACEMENT_TO_TARGET）
        /// 0 位移造成者（默认 [自己] caster）
        /// 1 位移者（默认 [自己] caster）
        /// 2 位移目标（默认 [目标] target）
        /// 3 位移后与目标距离
        /// 4 最大位移距离
        /// 5 移动类型
        /// 6 参数
        /// 7 阻挡
        /// 8 是否被动位移
        /// 9 位移后朝向目标
        /// </summary>
        private static void DisplacementToTarget(SkillEditorFunctionContext ctx)
        {
            DisplacementToTargetAsync(ctx).Coroutine();
        }

        /// <summary>
        /// 指定地点位移（DISPLACEMENT_TO_POINT）
        /// 0 位移造成者（默认 [自己] caster）
        /// 1 位移者（默认 [目标] target）
        /// 2 目标X坐标
        /// 3 目标Z坐标
        /// 4 位移后与目标点距离
        /// 5 最大位移距离
        /// 6 移动类型
        /// 7 参数
        /// 8 阻挡
        /// 9 是否被动位移
        /// 10 位移后朝向目标
        /// </summary>
        private static void DisplacementToPoint(SkillEditorFunctionContext ctx)
        {
            Unit mover = ctx.ResolveUnit(ctx.GetParamRaw(1));
            float x = ResolveScalarParam(ctx, ctx.GetParamRaw(2), 'x', mover?.Position.x ?? 0f);
            float z = ResolveScalarParam(ctx, ctx.GetParamRaw(3), 'z', mover?.Position.z ?? 0f);
            float keepDistance = ctx.GetParamFloat(4, 0f);
            float maxDistance = ctx.GetParamFloat(5, 0f);
            int moveType = ctx.GetParamInt(6, 0);
            float moveParam = ctx.GetParamFloat(7, 0f);
            int obstruct = ctx.GetParamInt(8, 0);
            bool faceTarget = ctx.GetParamBool(10, false);
            if (mover == null)
            {
                return;
            }

            Vector3 targetPoint = new Vector3(x, mover.Position.y, z);
            Vector3 dest = targetPoint;
            if (keepDistance != 0f)
            {
                Vector3 dir = mover.Position - dest;
                if (dir.sqrMagnitude > 1e-6f)
                {
                    dest += dir.normalized * keepDistance;
                }
            }

            dest = ClampDisplacementDestination(mover.Position, dest, maxDistance);
            bool allowDead = ctx.GetParamBool(9, false) && ctx.LethalTargetIds.Contains(mover.Id);
            MoveUnitToPositionAsync(mover, dest, moveType, moveParam, obstruct, faceTarget, targetPoint,
                skillId: ctx.SkillId, allowDead: allowDead).Coroutine();
        }

        /// <summary>
        /// 指定朝向位移（DISPLACEMENT_TO_DIRECTION）
        /// 0 位移造成者（默认 [自己] caster）
        /// 1 位移者（默认 [目标] target）
        /// 2 朝向X（默认 [自己朝向] caster.dir_x）
        /// 3 朝向Z（默认 [自己朝向] caster.dir_z）
        /// 4 位移距离，支持 12-distance((target.x-caster.x),(target.z-caster.z))
        /// 5 移动类型
        /// 6 参数
        /// 7 阻挡
        /// 8 是否被动位移
        /// 9 位移后朝向目标
        /// </summary>
        private static void DisplacementToDirection(SkillEditorFunctionContext ctx)
        {
            Unit mover = ctx.ResolveUnit(ctx.GetParamRaw(1));
            float dirX = ResolveDirectionParam(ctx, ctx.GetParamRaw(2), 'x');
            float dirZ = ResolveDirectionParam(ctx, ctx.GetParamRaw(3), 'z');
            float distance = ctx.ResolveFloatExpression(ctx.GetParamRaw(4));
            int moveType = ctx.GetParamInt(5, 0);
            float moveParam1 = ctx.GetParamFloat(6, 0f);
            int obstruct = ctx.GetParamInt(7, 0);
            bool faceTarget = ctx.GetParamBool(9, false);
            if (ctx.SkillId == 1734)
            {
                //Log.Console($"[技能位移1734] 阶段=朝向节点 target={mover?.Id ?? 0} rawX={ctx.GetParamRaw(2)} rawZ={ctx.GetParamRaw(3)} rawDistance={ctx.GetParamRaw(4)} dir=({dirX},{dirZ}) distance={distance} moveType={moveType} speedParam={moveParam1} obstruct={obstruct} face={faceTarget}");
            }
            if (mover == null || distance <= 0f)
            {
                if (ctx.SkillId == 1734)
                {
                    //Log.Console($"[技能位移1734] 阶段=跳过节点 原因=目标不存在或距离非正 target={mover?.Id ?? 0} distance={distance}");
                }
                return;
            }

            Vector3 dir = new Vector3(dirX, 0f, dirZ);
            if (dir.sqrMagnitude <= 1e-6f)
            {
                dir = mover.Rotation * Vector3.forward;
            }
            else
            {
                dir.Normalize();
            }

            Vector3 dest = mover.Position + dir * distance;
            // 位移方向与结束朝向独立：后撤仍沿配置方向移动，结束后转向技能当前目标。
            Unit faceUnit = faceTarget ? ctx.ResolveUnit("target") : null;
            Vector3 facePoint = faceUnit != null ? faceUnit.Position : dest;
            bool allowDead = ctx.GetParamBool(8, false) && ctx.LethalTargetIds.Contains(mover.Id);
            MoveUnitToPositionAsync(mover, dest, moveType, moveParam1, obstruct, faceTarget, facePoint, faceUnit,
                ctx.SkillId, allowDead).Coroutine();
        }

        /// <summary>
        /// 设置单位朝向（SET_UNIT_DIRECTION）
        /// 0 单位（默认 [自己] caster）
        /// 1 dir_x
        /// 2 dir_z
        /// 同时注册旧名 SET_DIR。
        /// </summary>
        private static void SetUnitDirection(SkillEditorFunctionContext ctx)
        {
            Unit unit = ctx.ResolveUnit(ctx.GetParamRaw(0));
            float dirX = ResolveDirectionParam(ctx, ctx.GetParamRaw(1), 'x');
            float dirZ = ResolveDirectionParam(ctx, ctx.GetParamRaw(2), 'z');
            if (unit == null)
            {
                return;
            }

            Vector3 dir = new Vector3(dirX, 0f, dirZ);
            if (dir.sqrMagnitude <= 1e-6f)
            {
                return;
            }

            FaceUnitToward(unit, unit.Position + dir.normalized);
        }

        // ------  创建单位  ------

        /// <summary>
        /// 创建技能体（CREATE_SUMMON）
        /// 0 技能体ID
        /// 1 施法者（默认 [自己] caster）
        /// 2 初始坐标X（默认 [自己] caster.x）
        /// 3 初始坐标Z（默认 [自己] caster.z）
        /// 4 初始朝向X（默认 [自己] caster.dir_x）
        /// 5 初始朝向Z（默认 [自己] caster.dir_z）
        /// 6 朝向偏移（度，绕Y轴旋转，默认0；支持正负角度并归一化，-45等同315，360等同0）。
        /// 7 运动类型（默认 [静止] 0）
        /// 8 追踪目标（默认 [目标] target；[无] 0 不追踪，不禁用关联技能）
        /// 9 碰到阻挡删除（默认 [否] false）
        /// 10 最大持续时间 ms
        /// 11 作用延迟 ms，12 作用间隔 ms，13 作用次数。
        /// 14/15 创建技能ID/LV（Skill_1），16/17 延时技能ID/LV（Skill_2）。
        /// 18/19 作用技能ID/LV（Skill_3），20/21 追踪技能ID/LV（Skill_4）。
        /// 22/23 消亡技能ID/LV（Skill_5）。
        /// 24 消亡-次数，25 消亡-追踪消亡，26 消亡-施法者死亡，27 消亡-目标死亡。
        /// 读 LDSummon。旧入口 UNIT_ADD_SUMMON 走 CreateSummonLegacy。
        /// </summary>
        private static void CreateSummon(SkillEditorFunctionContext ctx)
        {
            CreateSummonInternal(ctx, legacyFormat: false);
        }

        /// <summary>
        /// 旧版创建技能体（UNIT_ADD_SUMMON）
        /// 参数序与 CREATE_SUMMON 不同，由 ParseLegacySummonRuntime 解析。
        /// </summary>
        private static void CreateSummonLegacy(SkillEditorFunctionContext ctx)
        {
            CreateSummonInternal(ctx, legacyFormat: true);
        }

        // 创建单位 xx：配置 name 为空，暂不接入。

        /// <summary>
        /// 设置技能体目标 xx（SET_SUMMON_TARGET）
        /// 界面未配参数。当前实现：0 技能体（空则读变量 createSummon），1 目标，2 是否锁定（默认 true）。同时注册旧名 SET_UNIT_TARGET。
        /// </summary>
        private static void SetSummonTarget(SkillEditorFunctionContext ctx)
        {
            Unit summon = ctx.ResolveUnit(ctx.GetParamRaw(0));
            if (summon == null)
            {
                summon = ctx.ResolveUnit("createSummon");
            }

            Unit target = ctx.ResolveUnit(ctx.GetParamRaw(1));
            bool lockTarget = ctx.GetParamBool(2, true);
            if (target == null)
            {
                return;
            }

            SkillEntityComponent skillEntity = summon?.GetComponent<SkillEntityComponent>();
            skillEntity?.SetTrackTarget(target, lockTarget);

            if (ctx.Handler != null)
            {
                ctx.Handler.TheUnitTarget = target;
            }

            if (Log.IsDebugEnabled) Log.Debug($"SET_SUMMON_TARGET skill={ctx.SkillId} summon={(summon?.Id ?? 0)} target={target.Id} lock={lockTarget}");
        }

        // ------  护盾  ------

        // 护盾初始化 xx：配置 name 为空，暂不接入。

        // 护盾效果清除 xx：配置 name 为空，暂不接入。

        // ------  暂时不用  ------

        /// <summary>
        /// 修改属性-比例（CHANGE_UNIT_ATTRIBUTE_PERCENT）
        /// 0 施法者（默认 [自己] caster）
        /// 1 目标（默认 [目标] target）
        /// 2 属性
        /// 3 值（正加负减）
        /// 百分比改属性，percent=10 表示 +10%（21→100212，80→100802）。
        /// </summary>
        private static void ChangeUnitAttributePercent(SkillEditorFunctionContext ctx)
        {
            Unit caster = ctx.ResolveUnit(ctx.GetParamRaw(0));
            Unit target = ctx.ResolveUnit(ctx.GetParamRaw(1));
            int numericType = ctx.ResolveNumericType(ctx.GetParamRaw(2), 0);
            double percent = SkillEditorFunctionContext.ParseDouble(ctx.ResolveParam(ctx.GetParamRaw(3)), 0d);
            if (target == null || numericType <= 0 || Math.Abs(percent) < 1e-9)
            {
                return;
            }

            target.GetComponent<NumericComponent>()?.ChangeAttrPercent(caster, numericType, (float)(percent / 100d), ctx.SkillId);
        }

        // ------  内部辅助  ------

        /// <summary>
        /// 添加负面 BUFF 与控制 BUFF 的共用实现。
        /// </summary>
        private static void AddDebuffInternal(SkillEditorFunctionContext ctx)
        {
            Unit caster = ctx.ResolveUnit(ctx.GetParamRaw(0));
            Unit target = ctx.ResolveUnit(ctx.GetParamRaw(1));
            int buffId = ctx.GetParamInt(2, 0);
            int offset = ctx.Node.Params.Count >= 9 ? 1 : 0;
            int delayMs = offset == 1 ? ctx.GetParamInt(3, 0) : 0;
            int intervalMs = ctx.GetParamInt(3 + offset, 0);
            int tickCount = ctx.GetParamInt(4 + offset, 1);
            bool ignoreImmune = ctx.GetParamBool(5 + offset, false);
            bool useAttrDuration = ctx.GetParamBool(6 + offset, true);
            int buffLevel = ctx.GetParamInt(7 + offset, ctx.SkillLevel);

            // 伤害节点可能已击杀目标，后续负面 BUFF 不再添加到尸体上。
            if (IsUnitDead(target) || buffId <= 0)
            {
                ctx.SetVariable("rs", 0);
                ctx.LastConditionResult = false;
                return;
            }

            bool applied = ApplyBuff(
                ctx,
                caster,
                target,
                buffId,
                intervalMs,
                tickCount,
                ignoreImmune,
                buffLevel,
                useAttrDuration,
                delayMs);
            ctx.SetVariable("rs", applied ? 1 : 0);
            ctx.LastConditionResult = applied;
        }

        /// <summary>
        /// 物理、法术技能判定共用：死亡目标直接跳过；存活目标判定闪避、格挡、暴击、重击，结果写入 rs。
        /// 先按伤害类型检查目标 Buff 免疫，再进行命中判定；免疫沿用零伤害回包并跳过命中分支。
        /// 存活目标未命中时直接通知客户端飘字，不再向死亡目标发送后续跳伤的飘字。
        /// </summary>
        private static void RunDamageCheck(SkillEditorFunctionContext ctx, SkillEditorDamageKind kind)
        {
            Unit caster = ctx.ResolveUnit(ctx.GetParamRaw(0));

            Unit target = ctx.ResolveUnit(ctx.GetParamRaw(1));

            int skillId = ctx.GetParamInt(2, ctx.SkillId);

            int level = ctx.GetParamInt(3, ctx.SkillLevel);

            bool canCrit = ctx.GetParamBool(4, true);

            bool canHeavy = ctx.GetParamBool(5, true);

            bool canDodge = ctx.GetParamBool(6, true);

            int critRateAdd = ctx.GetParamInt(8, 0);

            int heavyRateAdd = ctx.GetParamInt(9, 0);

            int hitRateAdd = ctx.GetParamInt(10, 0);

            double critQuad = SkillEditorFunctionContext.ParseDouble(ctx.ResolveParam(ctx.GetParamRaw(11)), 0d);

            double critLinear = SkillEditorFunctionContext.ParseDouble(ctx.ResolveParam(ctx.GetParamRaw(12)), 0d);

            double critConst = SkillEditorFunctionContext.ParseDouble(ctx.ResolveParam(ctx.GetParamRaw(13)), 0d);

            double heavyQuad = SkillEditorFunctionContext.ParseDouble(ctx.ResolveParam(ctx.GetParamRaw(14)), 0d);

            double heavyLinear = SkillEditorFunctionContext.ParseDouble(ctx.ResolveParam(ctx.GetParamRaw(15)), 0d);

            double heavyConst = SkillEditorFunctionContext.ParseDouble(ctx.ResolveParam(ctx.GetParamRaw(16)), 0d);

            double hitQuad = SkillEditorFunctionContext.ParseDouble(ctx.ResolveParam(ctx.GetParamRaw(17)), 0d);

            double hitLinear = SkillEditorFunctionContext.ParseDouble(ctx.ResolveParam(ctx.GetParamRaw(18)), 0d);

            double hitConst = SkillEditorFunctionContext.ParseDouble(ctx.ResolveParam(ctx.GetParamRaw(19)), 0d);

            if (caster == null || IsUnitDead(target))
            {
                ctx.SetVariable("rs", (long)SkillEditorHitResult.Miss);

                ctx.LastConditionResult = false;

                return;
            }

            long rs = SkillEditorDamageHelper.IsDamageImmune(target, kind)
                ? (long)SkillEditorHitResult.Immune
                : SkillEditorContionHelper.EvaluateDirectHit(
                    ctx, caster, target, skillId,
                    canCrit, canHeavy, canDodge,
                    critRateAdd, heavyRateAdd, hitRateAdd,
                    level, critQuad, critLinear, critConst,
                    heavyQuad, heavyLinear, heavyConst,
                    hitQuad, hitLinear, hitConst,
                    0f, 0f, true);

            ctx.SetVariable("rs", rs);
            bool hitOk = rs == (long)SkillEditorHitResult.Hit
                || rs == (long)SkillEditorHitResult.Heavy
                || rs == (long)SkillEditorHitResult.Crit;
            ctx.LastConditionResult = hitOk;
            if (!hitOk)
            {
                //hitOk 只认三种结果：普通命中、重击、暴击。这三种为真，后面的 IF 结果才会走「算伤害」和 INFORM_CLIENT_HIT_SUCCESS，由那个节点把伤害量发给客户端。
                //为假时，rs 是 Miss、Dodge 或 Immune。IF 结果整段不执行，INFORM_CLIENT_HIT_SUCCESS 不会跑。不在判定里发一次，客户端就看不到「闪避」或「Miss」。所以这里用伤害量 0，只把 rs 送出去，头顶按 HitType 飘字。
                SendNumbericChangeHelper.InformClientHit(caster, target, rs, 0, skillId);
            }
        }

        /// <summary>
        /// LOGIC_RELATION 的比较与逻辑运算。
        /// </summary>
        private static bool CompareLogic(string left, string right, string op)

        {

            if (string.IsNullOrEmpty(op)) { return false; }

            switch (op)

            {

                case "&&":

                    return SkillEditorFunctionContext.ParseBool(left) && SkillEditorFunctionContext.ParseBool(right);

                case "||":

                    return SkillEditorFunctionContext.ParseBool(left) || SkillEditorFunctionContext.ParseBool(right);

                case "&":

                    return (SkillEditorFunctionContext.ParseLong(left, 0) & SkillEditorFunctionContext.ParseLong(right, 0)) != 0;

                case "|":

                    return (SkillEditorFunctionContext.ParseLong(left, 0) | SkillEditorFunctionContext.ParseLong(right, 0)) != 0;

                case "==":

                    if (TryParseNumeric(left, out double ldEq) && TryParseNumeric(right, out double rdEq))

                    {

                        return Math.Abs(ldEq - rdEq) < 1e-9;

                    }

                    return string.Equals(left?.Trim(), right?.Trim(), StringComparison.OrdinalIgnoreCase);

                case "~=":

                    if (TryParseNumeric(left, out double ldNe) && TryParseNumeric(right, out double rdNe))

                    {

                        return Math.Abs(ldNe - rdNe) >= 1e-9;

                    }

                    return !string.Equals(left?.Trim(), right?.Trim(), StringComparison.OrdinalIgnoreCase);

                case ">":

                    return SkillEditorFunctionContext.ParseDouble(left) > SkillEditorFunctionContext.ParseDouble(right);

                case "<":

                    return SkillEditorFunctionContext.ParseDouble(left) < SkillEditorFunctionContext.ParseDouble(right);

                case ">=":

                    return SkillEditorFunctionContext.ParseDouble(left) >= SkillEditorFunctionContext.ParseDouble(right);

                case "<=":

                    return SkillEditorFunctionContext.ParseDouble(left) <= SkillEditorFunctionContext.ParseDouble(right);

                default:

                    Log.Warning($"LOGIC_RELATION unknown op: {op}");

                    return false;

            }

        }

        /// <summary>
        /// 把参数解析成数值，供等于、不等于比较使用。
        /// </summary>
        private static bool TryParseNumeric(string raw, out double value)

        {

            value = 0;

            if (string.IsNullOrWhiteSpace(raw)) { return false; }

            raw = raw.Trim();

            if (double.TryParse(raw, NumberStyles.Float, CultureInfo.InvariantCulture, out value)) { return true; }

            if (double.TryParse(raw, NumberStyles.Float, CultureInfo.CurrentCulture, out value)) { return true; }

            if (long.TryParse(raw, NumberStyles.Integer, CultureInfo.InvariantCulture, out long lv)) { value = lv; return true; }

            if (bool.TryParse(raw, out bool bv)) { value = bv ? 1 : 0; return true; }

            return false;

        }

        /// <summary>
        /// 解析 BUFF 施法者。空或 NULL 表示不限，返回 0。
        /// </summary>
        private static long ResolveBuffSourceUnitId(SkillEditorFunctionContext ctx, string raw)

        {

            string token = ctx.ResolveParam(raw)?.Trim() ?? string.Empty;

            if (string.IsNullOrEmpty(token) || token.Equals("NULL", StringComparison.OrdinalIgnoreCase))

            {

                return 0;

            }

            if (long.TryParse(token, out long id)) { return id; }

            // 指定来源却未解析到单位时不放宽为“不限”，避免误清其他施法者的 BUFF。
            return ctx.ResolveUnit(raw)?.Id ?? -1;

        }

        /// <summary>
        /// 按 BUFF_ID 从目标身上移除。
        /// </summary>
        private static void RemoveBuffById(Unit target, long buffFromUnitId, int buffId, bool forceRemove, bool triggerFadeSkill)

        {

            BuffManagerComponent buffMgr = target.GetComponent<BuffManagerComponent>();

            if (buffMgr == null || buffId <= 0) { return; }

            foreach (Buff buff in buffMgr.m_Buffs)
            {
                if (buff.BuffState == BuffState.Finished || buff.MBuff.Id != buffId) { continue; }
                if (buffFromUnitId != 0 && buff.TheUnitFrom?.Id != buffFromUnitId) { continue; }
                MarkBuffRemoved(buff, triggerFadeSkill);
            }
            buffMgr.Check();

            if (Log.IsDebugEnabled) Log.Debug($"REMOVE_BUFF target={target.Id} buffId={buffId} from={buffFromUnitId} force={forceRemove} fade={triggerFadeSkill}");

        }

        /// <summary>
        /// 按增益/减益筛选后随机移除若干 BUFF。
        /// </summary>
        private static void RemoveBuffRandomInternal(Unit target, long buffFromUnitId, string benefitFilter, int removeCount, int clearRate, bool excludeNonClearable, bool forceRemove, bool triggerFadeSkill)

        {

            BuffManagerComponent buffMgr = target.GetComponent<BuffManagerComponent>();

            if (buffMgr == null || removeCount <= 0) { return; }

            HashSet<int> allowedBenefits = ParseBenefitFilter(benefitFilter);

            List<Buff> candidates = new List<Buff>();

            for (int i = 0; i < buffMgr.m_Buffs.Count; i++)

            {

                Buff bh = buffMgr.m_Buffs[i];

                if (bh?.MBuff == null) { continue; }
                if (bh.BuffState == BuffState.Finished) { continue; }

                if (buffFromUnitId != 0 && bh.TheUnitFrom?.Id != buffFromUnitId) { continue; }

                if (allowedBenefits.Count > 0 && !allowedBenefits.Contains(bh.MBuff.Type_Effect)) { continue; }

                // 不可清除/强行清除规则暂不接入，不能因此把所有 BUFF 都排除。

                candidates.Add(bh);

            }

            for (int n = 0; n < removeCount && candidates.Count > 0; n++)

            {

                if (clearRate < 10000 && RandomHelper.RandomNumber(0, 10000) >= clearRate)
                {
                    continue;
                }

                int idx = RandomHelper.RandomNumber(0, candidates.Count);

                Buff buff = candidates[idx];

                candidates.RemoveAt(idx);

                MarkBuffRemoved(buff, triggerFadeSkill);

            }

            buffMgr.Check();
        }

        /// <summary>
        /// 按 BUFF 组移除。
        /// </summary>
        private static void RemoveBuffGroupInternal(Unit target, long buffFromUnitId, int buffGroup, bool forceRemove, bool triggerFadeSkill)

        {

            BuffManagerComponent buffMgr = target.GetComponent<BuffManagerComponent>();

            if (buffMgr == null || buffGroup <= 0) { return; }

            for (int i = buffMgr.m_Buffs.Count - 1; i >= 0; i--)

            {

                Buff bh = buffMgr.m_Buffs[i];

                if (bh?.MBuff == null) { continue; }
                if (bh.BuffState == BuffState.Finished) { continue; }

                if (buffFromUnitId != 0 && bh.TheUnitFrom?.Id != buffFromUnitId) { continue; }

                if (bh.MBuff.Group == null || !bh.MBuff.Group.Contains(buffGroup)) { continue; }

                MarkBuffRemoved(bh, triggerFadeSkill);

            }

            buffMgr.Check();
            if (Log.IsDebugEnabled) Log.Debug($"REMOVE_BUFF_GROUP target={target.Id} group={buffGroup} force={forceRemove} fade={triggerFadeSkill}");

        }

        private static void MarkBuffRemoved(Buff buff, bool triggerFadeSkill)
        {
            buff.BuffState = BuffState.Finished;
            buff.IsTimeEnd = false;
            buff.IsInterrupt = triggerFadeSkill;
        }

        /// <summary>
        /// 解析增益/减益过滤，多项用 | 分隔。
        /// </summary>
        private static HashSet<int> ParseBenefitFilter(string raw)

        {

            HashSet<int> set = new HashSet<int>();

            if (string.IsNullOrWhiteSpace(raw)) { return set; }

            foreach (string part in raw.Split('|'))

            {

                if (int.TryParse(part.Trim(), out int v)) { set.Add(v); }

            }

            return set;

        }

        /// <summary>
        /// 挂上 BUFF。结束时间为作用延迟＋间隔毫秒×次数；受属性影响时加施法者乱心188、减目标定心189。
        /// 只调整结束时间，不改作用间隔；非正时长不附加，避免被当作永久 Buff。等级保存到实例供关联技能使用。
        /// </summary>
        private static bool ApplyBuff(

            SkillEditorFunctionContext ctx,

            Unit caster,

            Unit target,

            int buffId,

            int intervalMs,

            int tickCount,

            bool ignoreImmune,

            int buffLevel,

            bool useAttrDuration = false,
            int delayMs = 0)

        {

            if (target == null || buffId <= 0 || delayMs < 0)
            {
                return false;
            }

            BuffManagerComponent buffMgr = target.GetComponent<BuffManagerComponent>();

            if (buffMgr == null) { return false; }

            if (!ignoreImmune && buffMgr.IsSkillImmune(ctx.SkillId)) { return false; }

            BuffData buffData = new BuffData
            {
                SkillId = ctx.SkillId,
                BuffId = buffId,
                UnitIdFrom = caster?.Id ?? 0,
            };
            // 起点与最后一次作用、到期共用同一时间，避免初始化耗时使最后一次作用落在到期之后。
            long beginTime = TimeHelper.ServerNow();
            if (intervalMs > 0 && tickCount > 0)
            {
                long durationMs = (long)intervalMs * tickCount;
                if (useAttrDuration)
                {
                    durationMs += ctx.GetUnitNumericValue(caster, NumericType.Attr_188)
                            - ctx.GetUnitNumericValue(target, NumericType.Attr_189);
                }
                if (durationMs <= 0)
                {
                    return false;
                }
                buffData.BuffEndTime = beginTime + delayMs + durationMs;
            }

            if (!buffMgr.BuffFactory(buffData, caster, ctx.Handler, true, ignoreImmune, intervalMs, buffLevel, delayMs, beginTime))
            {
                return false;
            }
            if (Log.IsDebugEnabled) Log.Debug($"ApplyBuff target={target.Id} buffId={buffId} interval={intervalMs} ticks={tickCount} level={buffLevel}");
            return true;
        }

        /// <summary>
        /// 取单位等级：玩家读角色等级，怪物读配置，宠物与精灵读主人等级。
        /// </summary>
        private static int ResolveUnitLevel(Unit unit)
        {
            if (unit == null || unit.IsDisposed)
            {
                return 0;
            }

            if (unit.Type == UnitType.Player)
            {
                return unit.GetComponent<RoleInfoComponentServer>()?.RoleInfo?.Lv ?? 0;
            }

            if (unit.Type == UnitType.Pet || unit.Type == UnitType.Elf)
            {
                Unit master = unit.GetParent<UnitComponent>()?.Get(unit.MasterId);
                if (master != null && !master.IsDisposed && master.Type == UnitType.Player)
                {
                    return master.GetComponent<RoleInfoComponentServer>()?.RoleInfo?.Lv ?? 1;
                }
            }

            if (LDMonsterCategory.Instance.Contain(unit.ConfigId))
            {
                return LDMonsterCategory.Instance.Get(unit.ConfigId).Lv;
            }

            return 1;
        }

        /// <summary>
        /// 判断单位是否拥有指定 BUFF，可限定来源单位。
        /// </summary>
        private static bool EvaluateOwnBuff(Unit unit, long buffFromUnitId, int buffId)
        {
            if (unit == null || buffId <= 0)
            {
                return false;
            }

            BuffManagerComponent buffMgr = unit.GetComponent<BuffManagerComponent>();
            if (buffMgr == null)
            {
                return false;
            }

            return buffFromUnitId == 0
                ? buffMgr.HaveBuff(buffId)
                : buffMgr.GetBuffSourceNumber(buffFromUnitId, buffId) > 0;
        }

        /// <summary>
        /// 批量改 CD 时过滤技能。occupation 只改职业技能。
        /// </summary>
        private static bool ShouldApplySkillCdFilter(SkillSetComponentServer skillSet, int skillId, string skillTypeFilter)
        {
            if (string.IsNullOrEmpty(skillTypeFilter)
                || skillTypeFilter.Equals("occupation", StringComparison.OrdinalIgnoreCase)
                || skillTypeFilter.Contains("职业"))
            {
                if (skillSet == null)
                {
                    return true;
                }

                SkillPro skillPro = skillSet.GetBySkillID(skillId);
                return skillPro == null || skillPro.SkillSource == SkillSourceEnum.Occupation;
            }

            return true;
        }

        /// <summary>
        /// 指定目标位移的异步移动。
        /// </summary>
        private static async ETTask DisplacementToTargetAsync(SkillEditorFunctionContext ctx)
        {
            Unit mover = ctx.ResolveUnit(ctx.GetParamRaw(1));
            Unit destUnit = ctx.ResolveUnit(ctx.GetParamRaw(2));
            float keepDistance = ctx.GetParamFloat(3, 0f);
            float maxDistance = ctx.GetParamFloat(4, 0f);
            int moveType = ctx.GetParamInt(5, 0);
            float moveParam1 = ctx.GetParamFloat(6, 0f);
            int obstruct = ctx.GetParamInt(7, 0);
            bool faceTarget = ctx.GetParamBool(9, false);
            if (mover == null || destUnit == null)
            {
                return;
            }

            Vector3 dest = destUnit.Position;
            Vector3 dir = (mover.Position - destUnit.Position);
            if (dir.sqrMagnitude > 1e-6f)
            {
                dest = destUnit.Position + dir.normalized * keepDistance;
            }

            dest = ClampDisplacementDestination(mover.Position, dest, maxDistance);
            bool allowDead = ctx.GetParamBool(8, false) && ctx.LethalTargetIds.Contains(mover.Id);
            await MoveUnitToPositionAsync(mover, dest, moveType, moveParam1, obstruct, faceTarget, destUnit.Position,
                destUnit, ctx.SkillId, allowDead);
        }

        /// <summary>
        /// 创建技能体。legacyFormat 为 true 时走旧参数。
        /// </summary>
        private static void CreateSummonInternal(SkillEditorFunctionContext ctx, bool legacyFormat)
        {
            int summonId = ctx.GetParamInt(0, 0);
            Unit caster = ctx.ResolveUnit(ctx.GetParamRaw(1));
            if (summonId <= 0 || caster == null || caster.IsDisposed || ctx.Handler == null)
            {
                return;
            }

            if (!legacyFormat && ctx.Node.Params.Count != 28)
            {
                return;
            }

            if (!LDSummonCategory.Instance.Contain(summonId))
            {
                Log.Error($"CREATE_SUMMON 找不到 LDSummon 配置: {summonId} skill={ctx.SkillId}");
                return;
            }

            LDSummon summonConfig = LDSummonCategory.Instance.Get(summonId);
            Scene scene = caster.DomainScene();
            if (scene?.GetComponent<UnitComponent>() == null)
            {
                return;
            }

            float x = ResolveScalarParam(ctx, ctx.GetParamRaw(2), 'x', caster.Position.x);
            float z = ResolveScalarParam(ctx, ctx.GetParamRaw(3), 'z', caster.Position.z);
            float dirX = ResolveDirectionParam(ctx, ctx.GetParamRaw(4), 'x');
            float dirZ = ResolveDirectionParam(ctx, ctx.GetParamRaw(5), 'z');
            float yawOffset = legacyFormat ? 0f : ctx.GetParamFloat(6, 0f);
            if (float.IsNaN(yawOffset) || float.IsInfinity(yawOffset))
            {
                return;
            }
            yawOffset = AngleHelper.NormalizeYaw(yawOffset);

            SummonRuntimeData runtime = legacyFormat
                ? ParseLegacySummonRuntime(ctx, summonConfig)
                : ParseCreateSummonRuntime(ctx, summonConfig);
            if (runtime.DelayMs < 0 || summonConfig.Distance_Max < -1)
            {
                return;
            }

            Vector3 position = new Vector3(x, caster.Position.y, z);
            Vector3 forward = new Vector3(dirX, 0f, dirZ);
            if (forward.sqrMagnitude <= 1e-6f)
            {
                forward = caster.Rotation * Vector3.forward;
            }

            Quaternion rotation = Quaternion.LookRotation(forward.normalized, Vector3.up);
            rotation = Quaternion.Euler(0f, yawOffset, 0f) * rotation;
            Unit summonUnit = UnitFactory.CreateSkillEntity(scene, caster.Id, summonId, position, rotation);
            if (summonUnit == null)
            {
                return;
            }

            runtime.SummonId = summonId;
            if (runtime.TrackTargetId == 0)
            {
                runtime.TrackTargetId = ctx.Handler.TheUnitTarget?.Id ?? 0;
            }

            SkillEntityComponent skillEntity = summonUnit.AddComponent<SkillEntityComponent>();
            skillEntity.Init(ctx.Handler, caster.Id, summonConfig, runtime);
            summonUnit.AddComponent<AOIEntity, int, Vector3>(9 * 1000, summonUnit.Position);
            skillEntity.FireCreateSkill();

            ctx.SetVariable("createSummon", summonUnit.Id.ToString(CultureInfo.InvariantCulture));
            if (Log.IsDebugEnabled)
            {
                Log.Debug($"CREATE_SUMMON skill={ctx.SkillId} summonId={summonId} unit={summonUnit.Id} create={runtime.CreateSkillId} action={runtime.ActionSkillId} track={runtime.TrackSkillId} destroy={runtime.DestroySkillId} move={runtime.MoveType} pos={position} target={runtime.TrackTargetId}");
            }
        }

        /// <summary>
        /// 解析创建技能体的新参数。
        /// </summary>
        private static SummonRuntimeData ParseCreateSummonRuntime(SkillEditorFunctionContext ctx, LDSummon summonConfig)
        {
            // 当前编辑器统一28参数；朝向偏移在6，运动类型及后续字段整体顺延一位。
            SummonRuntimeData runtime = new SummonRuntimeData
            {
                MoveType = ctx.GetParamInt(7, 0),
                DeleteOnBlock = ctx.GetParamBool(9, false),
                MaxDurationMs = ctx.GetParamInt(10, 0),
                DelayMs = ctx.GetParamInt(11, 0),
                IntervalMs = ctx.GetParamInt(12, 0),
                MaxActionCount = ctx.GetParamInt(13, 0),
                CreateSkillId = ResolveSummonSkillId(ctx, 14, summonConfig, summonConfig.Skill_1),
                CreateSkillLevel = ctx.GetParamInt(15, ctx.SkillLevel),
                DelaySkillId = ResolveSummonSkillId(ctx, 16, summonConfig, summonConfig.Skill_2),
                DelaySkillLevel = ctx.GetParamInt(17, ctx.SkillLevel),
                ActionSkillId = ResolveSummonSkillId(ctx, 18, summonConfig, summonConfig.Skill_3),
                ActionSkillLevel = ctx.GetParamInt(19, ctx.SkillLevel),
                TrackSkillId = ResolveSummonSkillId(ctx, 20, summonConfig, summonConfig.Skill_4),
                TrackSkillLevel = ctx.GetParamInt(21, ctx.SkillLevel),
                DestroySkillId = ResolveSummonSkillId(ctx, 22, summonConfig, summonConfig.Skill_5),
                DestroySkillLevel = ctx.GetParamInt(23, ctx.SkillLevel),
                DestroyOnCount = ctx.GetParamBool(24, true),
                DeleteOnTrackReach = ctx.GetParamBool(25, true),
                DestroyOnMasterDead = ctx.GetParamBool(26, false),
                DestroyOnTargetDead = ctx.GetParamBool(27, false),
            };

            string trackTargetParam = ctx.GetParamRaw(8);
            Unit trackTarget = ctx.ResolveUnit(trackTargetParam);
            // -1 区分明确选「无」和未找到目标的 0，避免回退到技能树当前目标。
            runtime.TrackTargetId = ctx.ResolveParam(trackTargetParam) == "0" ? -1 : trackTarget?.Id ?? 0;
            return runtime;
        }

        /// <summary>
        /// 解析旧版 UNIT_ADD_SUMMON 参数。
        /// </summary>
        private static SummonRuntimeData ParseLegacySummonRuntime(SkillEditorFunctionContext ctx, LDSummon summonConfig)
        {
            float durationSec = ctx.GetParamFloat(9, 0f);
            float intervalSec = ctx.GetParamFloat(10, 0f);
            SummonRuntimeData runtime = new SummonRuntimeData
            {
                ActionType = ctx.GetParamInt(6, 0),
                MoveType = ctx.GetParamInt(7, 0),
                DestroyMode = NormalizeLegacyDestroyMode(ctx.GetParamInt(8, 101)),
                MaxDurationMs = durationSec > 0f ? (long)(durationSec * 1000f) : 0,
                IntervalMs = intervalSec > 0f ? (long)(intervalSec * 1000f) : 0,
                MaxActionCount = ctx.GetParamInt(11, 0),
                ActionSkillId = ResolveSummonSkillId(ctx, 12, summonConfig, summonConfig.Skill_1, true),
                ActionSkillLevel = ctx.GetParamInt(13, ctx.SkillLevel),
                TriggerOnCreate = ctx.GetParamBool(14, false),
                DeleteOnTrackReach = ctx.GetParamBool(15, false),
                DeleteOnBlock = ctx.GetParamBool(16, false),
                DestroySkillId = ResolveSummonSkillId(ctx, 17, summonConfig, summonConfig.Skill_3, true),
                DestroySkillLevel = ctx.GetParamInt(13, ctx.SkillLevel),
            };

            runtime.TrackTargetId = ctx.Handler?.TheUnitTarget?.Id ?? 0;
            runtime.DestroyOnCount = runtime.DestroyMode == SkillEntityDestroyMode.OnActionCount_1
                || runtime.DestroyMode == SkillEntityDestroyMode.OnActionCountOrMasterDead_11;
            runtime.DestroyOnMasterDead = runtime.DestroyMode == SkillEntityDestroyMode.OnMasterDead_10
                || runtime.DestroyMode == SkillEntityDestroyMode.OnActionCountOrMasterDead_11;
            return runtime;
        }

        /// <summary>
        /// 把旧消亡模式 100、101 转成现行枚举。
        /// </summary>
        private static int NormalizeLegacyDestroyMode(int destroyMode)
        {
            switch (destroyMode)
            {
                case 100:
                    return SkillEntityDestroyMode.OnMasterDead_10;
                case 101:
                    return SkillEntityDestroyMode.OnActionCountOrMasterDead_11;
                default:
                    return destroyMode;
            }
        }

        /// <summary>
        /// 解析技能体上的技能：Skill_1 到 Skill_5、当前技能，或直接填数字 ID。
        /// </summary>
        private static int ResolveSummonSkillId(
            SkillEditorFunctionContext ctx,
            int paramIndex,
            LDSummon summonConfig,
            int fallbackSkillId,
            bool oldSkillColumns = false)
        {
            string raw = ctx.GetParamRaw(paramIndex);
            string skillCol = ctx.GetParamSkillIdColumn(paramIndex);
            string token = ctx.ResolveParam(string.IsNullOrEmpty(skillCol) ? raw : skillCol).Trim().ToLowerInvariant();

            if (string.IsNullOrEmpty(token) || token == "0")
            {
                return fallbackSkillId;
            }

            switch (token)
            {
                case "skill_1":
                case "skill1":
                    return summonConfig.Skill_1;
                case "skill_2":
                case "skill2":
                    return oldSkillColumns ? summonConfig.Skill_3 : summonConfig.Skill_2;
                case "skill_3":
                case "skill3":
                    return oldSkillColumns ? summonConfig.Skill_4 : summonConfig.Skill_3;
                case "skill_4":
                case "skill4":
                    return oldSkillColumns ? summonConfig.Skill_5 : summonConfig.Skill_4;
                case "skill_5":
                case "skill5":
                    return summonConfig.Skill_5;
                case "skillid":
                case "skill_id":
                    return ctx.SkillId;
            }

            return ctx.GetParamInt(paramIndex, fallbackSkillId);
        }

        /// <summary>
        /// 解析朝向，支持坐标差、单位朝向及数值的加减表达式。
        /// </summary>
        private static float ResolveDirectionParam(SkillEditorFunctionContext ctx, string raw, char defaultAxis)
        {
            return ctx.ResolveDirectionComponent(raw, defaultAxis);
        }

        /// <summary>
        /// 解析坐标。支持单位坐标 token，也支持直接填数。
        /// </summary>
        private static float ResolveScalarParam(SkillEditorFunctionContext ctx, string raw, char axis, float defaultValue)
        {
            string token = raw?.Trim() ?? string.Empty;
            if (token.Length == 0)
            {
                return defaultValue;
            }

            if (token.Contains(".x", StringComparison.Ordinal) || token.Contains(".z", StringComparison.Ordinal))
            {
                return ctx.ResolvePositionComponent(raw, axis);
            }

            string resolved = ctx.ResolveParam(raw);
            if (float.TryParse(resolved, NumberStyles.Float, CultureInfo.InvariantCulture, out float value))
            {
                return value;
            }

            return defaultValue;
        }

        /// <summary>
        /// 最大距离未配置或非正数时不限制。
        /// </summary>
        private static Vector3 ClampDisplacementDestination(Vector3 start, Vector3 dest, float maxDistance)
        {
            Vector3 delta = dest - start;
            return maxDistance > 0f && delta.sqrMagnitude > maxDistance * maxDistance
                ? start + delta.normalized * maxDistance
                : dest;
        }

        /// <summary>
        /// 传送直接同步位置；持续位移贡献独立速度，与普通移动向量叠加，不自动附加控制。
        /// </summary>
        private static async ETTask MoveUnitToPositionAsync(Unit unit, Vector3 dest, int moveType, float moveParam,
                int obstruct, bool faceTarget, Vector3 targetPoint, Unit targetUnit = null, int skillId = 0, bool allowDead = false)
        {
            bool trace = skillId == 1734;
            if (unit == null || unit.IsDisposed
                || (!allowDead && unit.GetComponent<NumericComponent>().GetAsInt(NumericType.Now_Dead) != 0))
            {
                if (trace)
                {
                    //Log.Console($"[技能位移1734] 阶段=跳过移动 原因=目标不存在、已销毁或非本次致死击退 target={unit?.Id ?? 0}");
                }
                return;
            }

            if (trace)
            {
                Log.Console($"[技能位移1734] 阶段=停止旧移动 target={unit.Id} start={unit.Position} requested={dest} oldState={unit.GetComponent<StateComponent>().CurrentStateType} dead={unit.GetComponent<NumericComponent>()?.GetAsInt(NumericType.Now_Dead)} hp={unit.GetComponent<NumericComponent>()?.GetAsLong(NumericType.HP_Current_8)}");
            }
            unit.GetComponent<AIComponent>()?.Interrupt();
            MoveComponent move = unit.GetComponent<MoveComponent>();
            move.UpdateDisplacement();
            move.StopDisplacement();
            if (!move.IsArrived())
            {
                move.MoveForward(false);
            }
            Vector3 start = unit.Position;
            MapComponent map = unit.DomainScene()?.GetComponent<MapComponent>();
            Vector3 finalPos = obstruct == 1 && map != null ? map.GetCanChongJiPath(unit, start, dest, trace) : dest;
            using (ListComponent<Vector3> path = ListComponent<Vector3>.Create())
            {
                path.Add(start);
                path.Add(finalPos);
                float distance = PositionHelper.Distance2D(start, finalPos);
                if (trace)
                {
                    //Log.Console($"[技能位移1734] 阶段=地形结果 target={unit.Id} start={start} requested={dest} final={finalPos} distance={distance} scene={map?.SceneId ?? 0} nav={map?.NavMeshId}");
                }
                if (distance <= 0.001f || float.IsNaN(distance) || float.IsInfinity(distance))
                {
                    if (trace)
                    {
                        //Log.Console($"[技能位移1734] 阶段=跳过移动 原因=地形后距离为零或无效 target={unit.Id} distance={distance}");
                    }
                    return;
                }
                if (moveType == 0)
                {
                    unit.Stop();
                    unit.Position = finalPos;
                    if (faceTarget)
                    {
                        Vector3 facePoint = targetPoint;
                        if (PositionHelper.Distance2D(unit.Position, facePoint) <= 0.001f)
                        {
                            facePoint = unit.Position + (dest - start);
                        }
                        FaceUnitToward(unit, facePoint);
                    }
                    unit.FinishSkillDisplacement(faceTarget);
                    return;
                }

                float normalSpeed = unit.GetSpeedNow();
                float speed = moveType == 1 ? moveParam : normalSpeed;
                if (map == null || speed <= 0f || float.IsNaN(speed) || float.IsInfinity(speed)
                    || normalSpeed <= 0f || float.IsNaN(normalSpeed) || float.IsInfinity(normalSpeed))
                {
                    if (trace)
                    {
                        //Log.Console($"[技能位移1734] 阶段=跳过移动 原因=地图或速度无效 target={unit.Id} mapExists={map != null} speed={speed} normalSpeed={normalSpeed}");
                    }
                    return;
                }
                double duration = Math.Ceiling(distance * 1000d / speed);
                if (duration > int.MaxValue)
                {
                    return;
                }
                long now = TimeHelper.ServerNow();
                long durationMs = Math.Max(1, (long)duration);
                Vector3 velocity = (finalPos - start) * (1000f / durationMs);
                SkillDisplacementInfo displacement = new SkillDisplacementInfo
                {
                    VelocityX = velocity.x,
                    VelocityY = velocity.y,
                    VelocityZ = velocity.z,
                    StartTime = now,
                    EndTime = now + durationMs,
                    Obstruct = obstruct == 1,
                    AllowDead = allowDead,
                };
                int moveFlags = PathMoveFlags.SkillDisplacement | (faceTarget ? PathMoveFlags.FaceTargetOnArrive : 0);
                M2C_PathfindingRequest message = new M2C_PathfindingRequest
                {
                    Id = unit.Id,
                    X = start.x,
                    Y = start.y,
                    Z = start.z,
                    SpeedRate = 100,
                    MoveFlags = moveFlags,
                    FaceTargetId = faceTarget && targetUnit != null ? targetUnit.Id : 0,
                    SceneId = map.SceneId,
                    Displacement = displacement,
                };
                for (int i = 0; i < path.Count; i++)
                {
                    message.Xs.Add(path[i].x);
                    message.Ys.Add(path[i].y);
                    message.Zs.Add(path[i].z);
                }

                if (trace)
                {
                    //Log.Console($"[技能位移1734] 阶段=开始移动 target={unit.Id} start={start} final={finalPos} speed={speed} velocity={velocity} flags={moveFlags} pathCount={path.Count}");
                }
                if (map.MapTypeEnum == MapTypeEnum.MainCityScene)
                {
                    MessageHelper.BroadcastMainCity(unit, message);
                }
                else
                {
                    MessageHelper.Broadcast(unit, message);
                }
                bool arrived = await move.MoveDisplacementAsync(displacement);
                if (unit.IsDisposed)
                {
                    return;
                }
                if (!arrived)
                {
                    if (!move.IsDisplacing)
                    {
                        unit.FinishSkillDisplacement(false, displacement.EndTime);
                    }
                    return;
                }
                if (faceTarget)
                {
                    Vector3 facePoint = targetUnit != null && !targetUnit.IsDisposed ? targetUnit.Position : targetPoint;
                    if (PositionHelper.Distance2D(unit.Position, facePoint) <= 0.001f)
                    {
                        facePoint = unit.Position + (dest - start);
                    }
                    FaceUnitToward(unit, facePoint);
                }
                unit.FinishSkillDisplacement(faceTarget, displacement.EndTime);
            }
        }

        /// <summary>
        /// 让单位朝向某个世界坐标。
        /// </summary>
        private static void FaceUnitToward(Unit unit, Vector3 worldPoint)
        {
            Vector3 dir = worldPoint - unit.Position;
            dir.y = 0f;
            if (dir.sqrMagnitude <= 1e-6f)
            {
                return;
            }

            unit.Rotation = Quaternion.LookRotation(dir.normalized, Vector3.up);
        }

        /// <summary>
        /// 触发单位被动技能。
        /// </summary>
        private static void TriggerPassiveEvent(Unit owner, Unit target, int passiveType, int skillId = 0)
        {
            if (owner == null || owner.IsDisposed)
            {
                return;
            }

            owner.GetComponent<SkillPassiveComponent>()?.OnTrigegerPassiveSkill(
                passiveType, target?.Id ?? 0, skillId > 0 ? skillId : 0);
        }

        /// <summary>
        /// 单位已释放、处于死亡状态，或当前生命小于等于 0。
        /// </summary>
        private static bool IsUnitDead(Unit unit)
        {
            if (unit == null || unit.IsDisposed)
            {
                return true;
            }

            NumericComponent numeric = unit.GetComponent<NumericComponent>();
            if (numeric == null)
            {
                return false;
            }

            return numeric.GetAsInt(NumericType.Now_Dead) == 1
                || numeric.GetAsLong(NumericType.HP_Current_8) <= 0;
        }

    }
}
