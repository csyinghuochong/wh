using System.Collections.Generic;

namespace ET
{
    /// <summary>
    /// Walks a parsed skill tree and invokes registered helper functions.
    /// </summary>
    public static class SkillEditorTreeExecutor
    {
        /// <summary>已提示过「缺少 IF结果」的技能，避免热路径刷屏。</summary>
        private static readonly HashSet<int> MissingIfResultWarnedSkills = new HashSet<int>();

        /// <summary>创建本次树执行上下文；BUFF 回调显式传入实例等级，保证附加与恢复公式使用相同的 level。</summary>
        public static void Execute(Skill_TreeEditor handler, SkillEditorSkillLogic logic, Unit caster = null, int skillLevel = 1)
        {
            if (handler == null || logic?.Root == null)
            {
                return;
            }

            SkillEditorFunctionContext ctx = new SkillEditorFunctionContext
            {
                Handler = handler,
                Logic = logic,
                Caster = caster ?? handler.TheUnitFrom,
                SkillLevel = skillLevel,
            };

            ExecuteNode(ctx, logic.Root);
        }

        private static void ExecuteNode(SkillEditorFunctionContext ctx, SkillEditorTreeNode node)
        {
            if (node == null)
            {
                return;
            }

            ctx.Node = node;

            switch (node.NodeType)
            {
                case SkillEditorNodeType.Action:
                case SkillEditorNodeType.IfResult:
                    ExecuteChildren(ctx, node);
                    break;

                case SkillEditorNodeType.IfRoot:
                    ExecuteIfRoot(ctx, node);
                    break;

                case SkillEditorNodeType.ForRoot:
                    ExecuteForRoot(ctx, node);
                    break;

                case SkillEditorNodeType.Function:
                    if (!string.IsNullOrEmpty(node.Name))
                    {
                        SkillEditorFunctionRegistry.TryInvoke(node.Name, ctx);
                    }
                    break;

                case SkillEditorNodeType.IfCondition:
                    // IF条件由 ExecuteIfRoot 求值，不作为独立节点执行（避免条件函数掷两次）。
                    break;

                case SkillEditorNodeType.BlankText:
                    break;
            }
        }

        private static void ExecuteChildren(SkillEditorFunctionContext ctx, SkillEditorTreeNode node)
        {
            for (int i = 0; i < node.Children.Count; i++)
            {
                ExecuteNode(ctx, node.Children[i]);
                if (ctx.GetVariable("__break", 0) != 0)
                {
                    break;
                }
            }
        }

        /// <summary>
        /// IF根：按编辑器的 if / elseif / else 顺序，只执行首个命中的结果分支。
        /// 条件函数（如概率触发）会改写 rs；结束后还原，避免同级后续节点（计算伤害）把 rs=0 当成未命中。
        /// </summary>
        private static void ExecuteIfRoot(SkillEditorFunctionContext ctx, SkillEditorTreeNode node)
        {
            WarnMissingIfResultOnce(ctx, node);

            long savedRs = ctx.GetVariable("rs", 0);
            bool savedCondition = ctx.LastConditionResult;

            bool passed = false;
            for (int i = 0; i < node.Children.Count; i++)
            {
                SkillEditorTreeNode child = node.Children[i];
                if (child.NodeType == SkillEditorNodeType.IfCondition)
                {
                    passed = EvaluateCondition(ctx, child);
                    continue;
                }
                if (child.NodeType != SkillEditorNodeType.IfResult)
                {
                    continue;
                }

                // 连续两个 IF结果时，第二个是 else。
                bool isElse = i > 0 && node.Children[i - 1].NodeType == SkillEditorNodeType.IfResult;
                if (!passed && !isElse)
                {
                    continue;
                }

                ExecuteNode(ctx, child);
                break;
            }

            ctx.SetVariable("rs", savedRs);
            ctx.LastConditionResult = savedCondition;
        }

        private static void WarnMissingIfResultOnce(SkillEditorFunctionContext ctx, SkillEditorTreeNode ifRoot)
        {
            if (ifRoot == null || ifRoot.Children == null)
            {
                return;
            }

            bool hasCondition = false;
            bool hasResult = false;
            for (int i = 0; i < ifRoot.Children.Count; i++)
            {
                SkillEditorNodeType childType = ifRoot.Children[i].NodeType;
                if (childType == SkillEditorNodeType.IfCondition)
                {
                    hasCondition = true;
                }
                else if (childType == SkillEditorNodeType.IfResult)
                {
                    hasResult = true;
                }
            }

            if (!hasCondition || hasResult)
            {
                return;
            }

            int skillId = ctx.Logic != null ? ctx.Logic.SkillId : 0;
            if (!MissingIfResultWarnedSkills.Add(skillId))
            {
                return;
            }

            string skillDesc = ctx.Logic != null ? ctx.Logic.Desc : string.Empty;
            Log.Warning($"SkillEditor skill={skillId}({skillDesc}) IF根缺少IF结果节点，结果分支不会执行");
        }

        /// <summary>
        /// 进入 For 时重新筛选并排序目标，前置节点的伤害和 BUFF 即时参与筛选；循环结束还原目标。
        /// </summary>
        private static void ExecuteForRoot(SkillEditorFunctionContext ctx, SkillEditorTreeNode node)
        {
            if (ctx.Handler == null)
            {
                return;
            }

            Unit savedTarget = ctx.Handler.TheUnitTarget;
            List<long> targetIds = CollectLoopTargetIds(ctx.Handler);
            UnitComponent unitComponent = ctx.Handler.TheUnitFrom?.GetParent<UnitComponent>();
            if (unitComponent == null)
            {
                return;
            }

            long savedBreak = ctx.GetVariable("__break", 0);
            bool hadTargetVariable = ctx.Variables.TryGetValue("target", out string savedTargetVariable);
            ctx.SetVariable("__break", 0);
            for (int i = 0; i < targetIds.Count; i++)
            {
                if (ctx.GetVariable("__break", 0) != 0)
                {
                    break;
                }

                Unit unit = unitComponent.Get(targetIds[i]);
                if (unit == null || unit.IsDisposed)
                {
                    continue;
                }

                ctx.Handler.TheUnitTarget = unit;
                ctx.SetVariable("target", unit.Id);
                ExecuteChildren(ctx, node);
            }

            ctx.Handler.TheUnitTarget = savedTarget;
            if (hadTargetVariable)
            {
                ctx.SetVariable("target", savedTargetVariable);
            }
            else
            {
                ctx.Variables.Remove("target");
            }
            ctx.SetVariable("__break", savedBreak);
        }

        /// <summary>
        /// 按当前配置重新收集，并复制列表以免内层 For 改写外层遍历；无选目标配置的单体回调沿用传入对象。
        /// </summary>
        private static List<long> CollectLoopTargetIds(Skill_TreeEditor handler)
        {
            Unit savedTarget = handler.TheUnitTarget;
            if (handler.LdSkillConf.Target_Type != LDSkillTargetType.None_0
                || handler.LdSkillConf.Range_Type != SkillRangeType.SkillRangeSingle_0)
            {
                Unit caster = handler.TheUnitFrom;
                Unit targetCaster = caster.Type == UnitType.Summon ? FlyHeightHelper.GetCaster(caster) : caster;
                if (targetCaster == null || targetCaster.IsDisposed)
                {
                    return new List<long>();
                }
                handler.CollectSkillTargets(targetCaster);
                handler.TheUnitTarget = savedTarget;
            }
            return new List<long>(handler.HurtIds);
        }

        private static bool EvaluateCondition(SkillEditorFunctionContext ctx, SkillEditorTreeNode conditionNode)
        {
            bool hasFunctionChild = false;
            for (int i = 0; i < conditionNode.Children.Count; i++)
            {
                SkillEditorTreeNode child = conditionNode.Children[i];
                if (child.NodeType == SkillEditorNodeType.Function)
                {
                    hasFunctionChild = true;
                    ctx.Node = child;
                    SkillEditorFunctionRegistry.TryInvoke(child.Name, ctx);
                }
            }

            if (conditionNode.Operators == null || conditionNode.Operators.Count == 0)
            {
                return hasFunctionChild ? ctx.LastConditionResult : true;
            }

            long rs = ctx.GetVariable("rs", 0);
            bool result = rs > 0;
            for (int i = 0; i < conditionNode.Operators.Count; i++)
            {
                switch (conditionNode.Operators[i])
                {
                    case SkillEditorCompareOp.And:
                        result = result && rs > 0;
                        break;
                    case SkillEditorCompareOp.Or:
                        result = result || rs > 0;
                        break;
                    default:
                        break;
                }
            }

            return result;
        }
    }
}
