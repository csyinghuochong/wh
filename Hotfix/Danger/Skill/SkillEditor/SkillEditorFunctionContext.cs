using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Text.RegularExpressions;
using UnityEngine;

namespace ET
{
    /// <summary>
    /// Runtime context passed to SkillEditor helper functions.
    /// Variables are stored as strings (like v0/Lua) so bool/int/double literals all work in LOGIC_RELATION.
    /// </summary>
    public class SkillEditorFunctionContext
    {

        public Skill_TreeEditor Handler;
        public SkillEditorSkillLogic Logic;
        public SkillEditorTreeNode Node;

        /// <summary>脚本中的 caster；BUFF 回调时为 BUFF 持有者。</summary>
        public Unit Caster;

        /// <summary>Tree variables (rs, hasTarget, _hpPct, ...). Values kept as string.</summary>
        public readonly Dictionary<string, string> Variables = new Dictionary<string, string>(StringComparer.Ordinal);

        /// <summary>本次树执行中由伤害节点刚击杀的目标；仅用于放行同一击附带的被动位移，不跨次施法保留。</summary>
        public readonly HashSet<long> LethalTargetIds = new HashSet<long>();

        /// <summary>Set by condition functions; used when IF node has no operators.</summary>
        public bool LastConditionResult;

        public int SkillId => this.Handler?.LdSkillConf?.Id ?? 0;
        /// <summary>当前树的 level；普通技能保持默认1，BUFF 关联技能使用所属 BUFF 实例保存的等级。</summary>
        public int SkillLevel = 1;

        public string GetParamRaw(int index)
        {
            if (this.Node?.Params == null || index < 0 || index >= this.Node.Params.Count)
            {
                return string.Empty;
            }

            return this.Node.Params[index] ?? string.Empty;
        }

        public string GetParamSkillIdColumn(int index)
        {
            if (this.Node?.ParamSkillIds == null || index < 0 || index >= this.Node.ParamSkillIds.Count)
            {
                return string.Empty;
            }

            return this.Node.ParamSkillIds[index] ?? string.Empty;
        }

        public string ResolveVarName(string raw, string fallback = "")
        {
            string token = ExtractToken(raw);
            return string.IsNullOrEmpty(token) ? fallback : token;
        }

        public string ResolveParam(string raw)
        {
            if (string.IsNullOrEmpty(raw))
            {
                return raw;
            }

            string token = ExtractToken(raw);
            if (string.IsNullOrEmpty(token))
            {
                return raw;
            }

            if (this.Variables.TryGetValue(token, out string value))
            {
                return value;
            }

            switch (token.ToLowerInvariant())
            {
                case "skillid":
                case "skill_id":
                    return this.SkillId.ToString();
                case "level":
                    return this.SkillLevel.ToString();
                case "rs":
                    return this.GetVariableString("rs", "0");
                case "stype":
                    return this.Variables.TryGetValue("sType", out string sType) ? sType : raw;
                default:
                    // Bracketed editor values like "[固定速度] 1" -> token "1".
                    return token;
            }
        }

        public Unit ResolveUnit(string raw)
        {
            return ResolveUnitByToken(ExtractUnitToken(raw));
        }

        /// <summary>解析单位坐标及其数值偏移（如 caster.x+2、caster.parent.z-2），也支持直接填写数字。</summary>
        public float ResolvePositionComponent(string raw, char axis)
        {
            string unitToken = ExtractUnitToken(raw);
            float offset = 0f;
            int coordinateIndex = Math.Max(unitToken.LastIndexOf(".x", StringComparison.Ordinal), unitToken.LastIndexOf(".z", StringComparison.Ordinal));
            if (coordinateIndex >= 0)
            {
                string offsetToken = unitToken.Substring(coordinateIndex + 2);
                if (offsetToken.Length == 0 || ((offsetToken[0] == '+' || offsetToken[0] == '-')
                    && float.TryParse(offsetToken, NumberStyles.Float, CultureInfo.InvariantCulture, out offset)))
                {
                    axis = unitToken[coordinateIndex + 1];
                    unitToken = unitToken.Substring(0, coordinateIndex);
                }
            }

            Unit unit = ResolveUnitByToken(unitToken);
            if (unit == null)
            {
                return float.TryParse(this.ResolveParam(raw), NumberStyles.Float, CultureInfo.InvariantCulture, out float value)
                    ? value
                    : 0f;
            }

            return (axis == 'z' ? unit.Position.z : unit.Position.x) + offset;
        }

        /// <summary>朝向分量支持坐标、单位朝向及加减表达式，如 target.x-caster.x、caster.dir_z+1。</summary>
        public float ResolveDirectionComponent(string raw, char defaultAxis)
        {
            return this.ResolveFloatExpression(raw, defaultAxis);
        }

        /// <summary>解析坐标、朝向、加减、括号、distance(x,z)=sqrt(x*x+z*z) 和 min(a,b)，供朝向和位移距离使用。</summary>
        public float ResolveFloatExpression(string raw, char defaultAxis = 'x')
        {
            float value = this.ResolveFloatExpression(raw, defaultAxis, 0);
            return float.IsNaN(value) || float.IsInfinity(value) ? 0f : value;
        }

        private float ResolveFloatExpression(string raw, char defaultAxis, int depth)
        {
            // 限制配置表达式嵌套，避免错误配置造成递归栈溢出。
            if (depth >= 32)
            {
                return float.NaN;
            }

            string expression = raw?.Trim() ?? string.Empty;
            int labelEnd = expression.StartsWith("[", StringComparison.Ordinal) ? expression.IndexOf(']') : -1;
            if (labelEnd >= 0)
            {
                expression = expression.Substring(labelEnd + 1).Trim();
            }

            float result = 0f;
            int start = 0;
            float sign = 1f;
            int brackets = 0;
            for (int i = 0; i <= expression.Length; i++)
            {
                if (i < expression.Length && expression[i] == '(')
                {
                    brackets++;
                }
                if (i < expression.Length && expression[i] == ')')
                {
                    brackets--;
                }
                if (brackets < 0 || (i == expression.Length && brackets != 0))
                {
                    return float.NaN;
                }
                if (brackets > 0)
                {
                    continue;
                }
                if (i < expression.Length && expression[i] != '+' && expression[i] != '-')
                {
                    continue;
                }
                // 科学计数法中的正负号属于数值，不是加减运算符。
                if (i > start + 1 && i < expression.Length && char.IsDigit(expression[i - 2])
                    && (expression[i - 1] == 'e' || expression[i - 1] == 'E'))
                {
                    continue;
                }

                string term = expression.Substring(start, i - start).Trim();
                if (term.Length > 0)
                {
                    result += sign * this.ResolveFloatTerm(term, defaultAxis, depth);
                    sign = 1f;
                }
                if (i == expression.Length && term.Length == 0 && start > 0)
                {
                    return float.NaN;
                }
                if (i < expression.Length)
                {
                    sign *= expression[i] == '-' ? -1f : 1f;
                }
                start = i + 1;
            }
            return result;
        }

        private float ResolveFloatTerm(string raw, char defaultAxis, int depth)
        {
            string token = raw?.Trim() ?? string.Empty;
            if (token.Length == 0)
            {
                return 0f;
            }

            if (token.StartsWith("(", StringComparison.Ordinal) && token.EndsWith(")", StringComparison.Ordinal))
            {
                return this.ResolveFloatExpression(token.Substring(1, token.Length - 2), defaultAxis, depth + 1);
            }
            int argumentStart = token.IndexOf('(');
            string functionName = argumentStart > 0 ? token.Substring(0, argumentStart).Trim() : string.Empty;
            bool isDistance = functionName.Equals("distance", StringComparison.OrdinalIgnoreCase);
            bool isMin = functionName.Equals("min", StringComparison.OrdinalIgnoreCase);
            if ((isDistance || isMin) && token.EndsWith(")", StringComparison.Ordinal))
            {
                string arguments = token.Substring(argumentStart + 1, token.Length - argumentStart - 2);
                int brackets = 0;
                for (int i = 0; i < arguments.Length; i++)
                {
                    if (arguments[i] == '(')
                    {
                        brackets++;
                    }
                    if (arguments[i] == ')')
                    {
                        brackets--;
                    }
                    if (arguments[i] != ',' || brackets != 0)
                    {
                        continue;
                    }

                    string xExpression = arguments.Substring(0, i);
                    string zExpression = arguments.Substring(i + 1);
                    if (string.IsNullOrWhiteSpace(xExpression) || string.IsNullOrWhiteSpace(zExpression))
                    {
                        return float.NaN;
                    }
                    double x = this.ResolveFloatExpression(xExpression, isDistance ? 'x' : defaultAxis, depth + 1);
                    double z = this.ResolveFloatExpression(zExpression, isDistance ? 'z' : defaultAxis, depth + 1);
                    if (double.IsNaN(x) || double.IsInfinity(x) || double.IsNaN(z) || double.IsInfinity(z))
                    {
                        return float.NaN;
                    }
                    return (float)(isMin ? Math.Min(x, z) : Math.Sqrt(x * x + z * z));
                }
                return float.NaN;
            }

            string unitToken = ExtractUnitToken(raw);
            if (unitToken.EndsWith(".x", StringComparison.Ordinal) || unitToken.EndsWith(".z", StringComparison.Ordinal))
            {
                char coordinateAxis = unitToken[unitToken.Length - 1];
                Unit coordinateUnit = this.ResolveUnitByToken(unitToken.Substring(0, unitToken.Length - 2));
                if (coordinateUnit == null)
                {
                    return float.NaN;
                }
                return coordinateAxis == 'z' ? coordinateUnit.Position.z : coordinateUnit.Position.x;
            }
            char axis = defaultAxis;
            int dot = unitToken.LastIndexOf('.');
            if (dot >= 0 && (unitToken.EndsWith(".dir_x", StringComparison.Ordinal) || unitToken.EndsWith(".dir_z", StringComparison.Ordinal)))
            {
                string suffix = unitToken.Substring(dot + 1);
                axis = suffix == "dir_x" ? 'x' : 'z';
                unitToken = unitToken.Substring(0, dot);
            }

            Unit unit = ResolveUnitByToken(unitToken);
            if (unit == null)
            {
                string resolved = ResolveParam(raw);
                return float.TryParse(resolved, NumberStyles.Float, CultureInfo.InvariantCulture, out float value)
                    ? value
                    : float.NaN;
            }

            Vector3 forward = unit.Rotation * Vector3.forward;
            return axis == 'x' ? forward.x : forward.z;
        }

        public int ResolveNumericType(string raw, int defaultType = 0)
        {
            string token = raw?.Trim() ?? string.Empty;
            if (string.IsNullOrEmpty(token))
            {
                return defaultType;
            }

            int space = token.LastIndexOf(' ');
            if (space >= 0 && int.TryParse(token.Substring(space + 1).Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int trailingId))
            {
                return trailingId;
            }

            if (int.TryParse(token, NumberStyles.Integer, CultureInfo.InvariantCulture, out int directId))
            {
                return directId;
            }

            if (token.Contains("生命上限")) { return NumericType.HP_Max_10; }
            if (token.Contains("生命")) { return NumericType.HP_Current_8; }
            if (token.Contains("最小物理攻击") || token.Contains("最小物攻")) { return NumericType.PATK_Min_21; }
            if (token.Contains("最大物理攻击") || token.Contains("最大物攻")) { return NumericType.PATK_Max_22; }
            if (token.Contains("最小法术攻击") || token.Contains("最小法攻")) { return NumericType.MATK_Min_31; }
            if (token.Contains("最大法术攻击") || token.Contains("最大法攻")) { return NumericType.MATK_Max_32; }
            if (token.Contains("最小物防")) { return NumericType.PDEF_Min_41; }
            if (token.Contains("最大物防")) { return NumericType.PDEF_Max_42; }
            if (token.Contains("最小法防")) { return NumericType.MDEF_Min_51; }
            if (token.Contains("最大法防")) { return NumericType.MDEF_Max_52; }
            if (token.Contains("力")) { return NumericType.Point_Ti_1; }
            if (token.Contains("敏")) { return NumericType.Point_Li_2; }
            if (token.Contains("智")) { return NumericType.Point_Zhi_3; }
            if (token.Contains("体")) { return NumericType.Point_Nian_4; }
            if (token.Contains("耐")) { return NumericType.Point_Min_5; }
            if (token.Contains("速度")) { return NumericType.Speed_Fixed_16; }

            return defaultType;
        }

        public double GetUnitNumericDisplayValue(Unit unit, int numericType, double defaultValue = 0d)
        {
            if (unit == null)
            {
                return defaultValue;
            }

            NumericComponent numeric = unit.GetComponent<NumericComponent>();
            return numeric == null ? defaultValue : numeric.GetAsFloat(numericType);
        }

        public long GetUnitNumericValue(Unit unit, int numericType, long defaultValue = 0)
        {
            if (unit == null)
            {
                return defaultValue;
            }

            NumericComponent numeric = unit.GetComponent<NumericComponent>();
            return numeric == null ? defaultValue : numeric.GetAsLong(numericType);
        }

        public long ResolveNumericAttribute(Unit unit, string raw, long defaultValue = 0)
        {
            if (unit == null)
            {
                return defaultValue;
            }

            NumericComponent numeric = unit.GetComponent<NumericComponent>();
            if (numeric == null)
            {
                return defaultValue;
            }

            int numericType = this.ResolveNumericType(raw, 0);
            if (numericType > 0)
            {
                return numeric.GetAsLong(numericType);
            }

            return ParseLong(this.ResolveParam(raw), defaultValue);
        }

        /// <summary>从目标实际持有的 BUFF 读取 VALUE1~VALUE5；沿用同 ID 实例的现有查找规则，未持有时不创建临时数据。</summary>
        public string[] GetBuffDataValues(Unit owner, int buffId)
        {
            Buff buff = owner.GetComponent<BuffManagerComponent>()?.FindSameIdBuff(buffId);
            return buff?.CustomData;
        }

        /// <summary>
        /// 把单位标记或保存单位 ID 的变量解析为当前场景中的 Unit。
        /// 优先按原始大小写查找变量，供 GET_RANDOM_TARGET 和目标循环写入的 target 等变量使用；
        /// 变量存在但 ID 无效时返回 null，不回退为施法者或其他默认单位。
        /// 未定义同名变量时，再忽略大小写识别 caster、target、buff.parent、caster.parent 等内置标记。
        /// </summary>
        /// <param name="token">已去掉编辑器显示文字的单位标记，如 caster、buff.parent、createSummon 或自定义变量名。</param>
        /// <returns>解析得到的单位；标记未知、变量 ID 无效或场景中找不到单位时返回 null。</returns>
        private Unit ResolveUnitByToken(string token)
        {
            token = token?.Trim() ?? string.Empty;
            if (this.Variables.ContainsKey(token))
            {
                return this.ResolveUnitByIdVariable(token);
            }

            switch (token.ToLowerInvariant())
            {
                case "caster":
                    // 普通技能为施法单位；BUFF 回调为 BUFF 持有者，技能体回调为技能体本身。
                    return this.Caster;
                case "target":
                    // 没有同名变量覆盖时，取技能处理器的当前目标。
                    return this.Handler?.TheUnitTarget;
                case "buffcaster":
                case "buff.parent":
                    // BUFF 回调保留的原施法者。例如玩家给怪物上 BUFF，这里取玩家。
                    return this.Handler?.TheUnitFrom;
                case "caster.parent":
                    // 编辑器「技能体施法者」：取技能体 MasterId，不是 Entity.Parent（那是 UnitComponent）
                    {
                        Unit from = this.Caster;
                        if (from == null)
                        {
                            return null;
                        }

                        if (from.MasterId > 0)
                        {
                            return from.GetParent<UnitComponent>()?.Get(from.MasterId);
                        }

                        return null;
                    }
                case "targets":
                    // 此入口只返回单个单位；完整目标列表由循环通过 Handler.HurtIds 遍历。
                    return this.Handler?.TheUnitTarget;
                case "createsummon":
                    // CREATE_SUMMON 把新建技能体的 ID 写入 createSummon，兼容内置标记大小写。
                    return this.ResolveUnitByIdVariable("createSummon");
                default:
                    return null;
            }
        }

        /// <summary>读取区分大小写的单位 ID 变量，并在原施法者所在的 UnitComponent 中查找；无有效正数 ID 时返回 null。</summary>
        private Unit ResolveUnitByIdVariable(string varName)
        {
            if (!this.Variables.TryGetValue(varName, out string rawId))
            {
                return null;
            }

            if (!long.TryParse(rawId, NumberStyles.Integer, CultureInfo.InvariantCulture, out long unitId) || unitId <= 0)
            {
                return null;
            }

            return this.Handler?.TheUnitFrom?.GetParent<UnitComponent>()?.Get(unitId);
        }

        private static string ExtractUnitToken(string raw)
        {
            string token = ExtractToken(raw);
            int dot = token.LastIndexOf('.');
            if (dot > 0 && (token.EndsWith(".x", StringComparison.Ordinal) || token.EndsWith(".z", StringComparison.Ordinal)))
            {
                return token;
            }

            return token;
        }

        public bool GetParamBool(int index, bool defaultValue = true)
        {
            return ParseBool(this.ResolveParam(this.GetParamRaw(index)), defaultValue);
        }

        /// <summary>读取数字、变量及其四则表达式；变量取本次树上下文中的数值，level 使用回调等级，无效或非有限结果返回默认值。</summary>
        public double GetParamDouble(int index, double defaultValue = 0d)
        {
            string expression = this.GetParamRaw(index).Trim();
            int labelEnd = expression.StartsWith("[", StringComparison.Ordinal) ? expression.IndexOf(']') : -1;
            if (labelEnd >= 0)
            {
                expression = expression.Substring(labelEnd + 1).Trim();
            }

            // 单个标记沿用变量解析；公式保留空格，避免只取到最后一项。
            if (expression.IndexOf(' ') < 0)
            {
                expression = this.ResolveParam(expression);
            }

            if (double.TryParse(expression, NumberStyles.Float, CultureInfo.InvariantCulture, out double value)
                || double.TryParse(expression, NumberStyles.Float, CultureInfo.CurrentCulture, out value))
            {
                return double.IsNaN(value) || double.IsInfinity(value) ? defaultValue : value;
            }

            if (bool.TryParse(expression, out bool flag))
            {
                return flag ? 1d : 0d;
            }

            if (string.IsNullOrWhiteSpace(expression) || expression.Length > 512)
            {
                return defaultValue;
            }

            // 按完整变量名替换，避免 ATK 和 ATK_MIN 相互覆盖；科学计数法中的 e/E 保留。
            // 只接受有限数值，不把变量内容作为公式再次执行；括号保留负数的运算优先级。
            expression = Regex.Replace(expression, @"(?<![A-Za-z0-9_.])[A-Za-z_][A-Za-z0-9_]*", match =>
            {
                if (match.Value == "level")
                {
                    return this.SkillLevel.ToString(CultureInfo.InvariantCulture);
                }

                if (!this.Variables.TryGetValue(match.Value, out string rawValue)
                    || !double.TryParse(rawValue, NumberStyles.Float, CultureInfo.InvariantCulture, out double number)
                    || double.IsNaN(number) || double.IsInfinity(number))
                {
                    return match.Value;
                }

                return "(" + number.ToString("R", CultureInfo.InvariantCulture) + ")";
            });
            if (!Regex.IsMatch(expression, @"\A[0-9eE+\-*/().\s]+\z"))
            {
                return defaultValue;
            }

            // 仅在数字解析失败后计算配置公式；不执行函数或任意代码。
            try
            {
                using DataTable table = new DataTable { Locale = CultureInfo.InvariantCulture };
                value = Convert.ToDouble(table.Compute(expression, string.Empty), CultureInfo.InvariantCulture);
            }
            catch (DataException)
            {
                return defaultValue;
            }
            catch (ArithmeticException)
            {
                return defaultValue;
            }

            return double.IsNaN(value) || double.IsInfinity(value) ? defaultValue : value;
        }

        public int GetParamInt(int index, int defaultValue = 0)
        {
            string raw = this.ResolveParam(this.GetParamRaw(index));
            if (int.TryParse(raw, NumberStyles.Integer, CultureInfo.InvariantCulture, out int value))
            {
                return value;
            }

            if (double.TryParse(raw, NumberStyles.Float, CultureInfo.InvariantCulture, out double dValue))
            {
                return (int)dValue;
            }

            return defaultValue;
        }

        public float GetParamFloat(int index, float defaultValue = 0f)
        {
            string raw = this.ResolveParam(this.GetParamRaw(index));
            if (float.TryParse(raw, NumberStyles.Float, CultureInfo.InvariantCulture, out float value))
            {
                return value;
            }

            return defaultValue;
        }

        public void SetVariable(string varName, string value)
        {
            if (string.IsNullOrEmpty(varName))
            {
                return;
            }

            this.Variables[varName] = value ?? string.Empty;
        }

        public void SetVariable(string varName, long value)
        {
            this.SetVariable(varName, value.ToString(CultureInfo.InvariantCulture));
        }

        public string GetVariableString(string varName, string defaultValue = "")
        {
            return this.Variables.TryGetValue(varName, out string value) ? value : defaultValue;
        }

        public long GetVariable(string varName, long defaultValue = 0)
        {
            return ParseLong(this.GetVariableString(varName), defaultValue);
        }

        public double GetVariableDouble(string varName, double defaultValue = 0d)
        {
            return ParseDouble(this.GetVariableString(varName), defaultValue);
        }

        public static bool ParseBool(string raw, bool defaultValue = false)
        {
            if (string.IsNullOrWhiteSpace(raw))
            {
                return defaultValue;
            }

            if (bool.TryParse(raw.Trim(), out bool b))
            {
                return b;
            }

            return ParseLong(raw, 0) != 0;
        }

        public static long ParseLong(string raw, long defaultValue)
        {
            if (string.IsNullOrWhiteSpace(raw))
            {
                return defaultValue;
            }

            raw = raw.Trim();
            if (long.TryParse(raw, NumberStyles.Integer, CultureInfo.InvariantCulture, out long value))
            {
                return value;
            }

            if (int.TryParse(raw, NumberStyles.Integer, CultureInfo.InvariantCulture, out int intValue))
            {
                return intValue;
            }

            if (bool.TryParse(raw, out bool boolValue))
            {
                return boolValue ? 1 : 0;
            }

            if (double.TryParse(raw, NumberStyles.Float, CultureInfo.InvariantCulture, out double dValue))
            {
                return (long)dValue;
            }

            return defaultValue;
        }

        public static double ParseDouble(string raw, double defaultValue = 0d)
        {
            if (string.IsNullOrWhiteSpace(raw))
            {
                return defaultValue;
            }

            raw = raw.Trim();
            if (double.TryParse(raw, NumberStyles.Float, CultureInfo.InvariantCulture, out double value))
            {
                return value;
            }

            if (double.TryParse(raw, NumberStyles.Float, CultureInfo.CurrentCulture, out value))
            {
                return value;
            }

            if (bool.TryParse(raw, out bool boolValue))
            {
                return boolValue ? 1d : 0d;
            }

            return ParseLong(raw, (long)defaultValue);
        }

        private static string ExtractToken(string raw)
        {
            if (string.IsNullOrWhiteSpace(raw))
            {
                return string.Empty;
            }

            string trimmed = raw.Trim();
            int space = trimmed.LastIndexOf(' ');
            if (space >= 0 && space < trimmed.Length - 1)
            {
                return trimmed.Substring(space + 1).Trim();
            }

            return trimmed;
        }
    }
}
