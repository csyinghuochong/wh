using System.Collections.Generic;

namespace ET
{
    /// <summary>
    /// 角色静态属性分项计算（不含战斗 Buff 层），由 Function_Fight.UnitUpdateProperty_Base 按顺序组装。
    /// 输出：分项存储ID → 累加后的存储值，交给 NumericComponent.ApplyAttributeDictionary。
    /// </summary>
    public static class UnitStaticAttrBuilder
    {
        /// <summary>已激活坐骑的六维折算点常驻并入玩家点数；速度仅骑乘。</summary>
        public static void MergeMountAttributes(Unit unit, int[] pointValues, Dictionary<int, long> dic)
        {
            MountComponentServer mountComponent = unit.GetComponent<MountComponentServer>();
            if (mountComponent == null)
            {
                return;
            }

            MountHelper.MergeMountListAttributes(mountComponent.GetAllMounts(), pointValues, dic);
        }

        /// <summary>TitleList 全部有效称号：六维点并入 pointValues，其余属性写入 dic。</summary>
        public static void MergeTitleAttributes(Unit unit, int[] pointValues, Dictionary<int, long> dic)
        {
            TitleComponentServer titleComponent = unit.GetComponent<TitleComponentServer>();
            if (titleComponent == null)
            {
                return;
            }

            List<AttributeItem> items = titleComponent.GetTitlePro();
            if (items == null || items.Count == 0)
            {
                return;
            }

            List<AttributeItem> combatItems = new List<AttributeItem>();
            for (int i = 0; i < items.Count; i++)
            {
                AttributeItem item = items[i];
                if (item == null)
                {
                    continue;
                }

                int pointIndex = GetPointIndex(item.AttributeID);
                if (pointIndex >= 0)
                {
                    pointValues[pointIndex] += (int)item.AttributeValue;
                    continue;
                }

                combatItems.Add(item);
            }

            NumericConvert.MergeAttributes(combatItems, dic);
        }

        static int GetPointIndex(int attributeId)
        {
            for (int i = 0; i < RoleAddPointHelper.PointNumericTypes.Length; i++)
            {
                if (RoleAddPointHelper.PointNumericTypes[i] == attributeId)
                {
                    return i;
                }
            }

            return -1;
        }

        /// <summary>先将装备六维并入本次换算点数，并单独保存显示加成；其余属性合入静态分项，不写玩家已分配点数。</summary>
        public static void MergeOccupationAndEquip(Unit unit, int occ, int[] pointValues, Dictionary<int, long> dic)
        {
            NumericConvert.MergeAttributes(LDOccupationCategory.Instance.GetOccInitAttribute(occ), dic);
            List<AttributeItem> items = new List<AttributeItem>();
            unit.GetComponent<BagComponentServer>().GetEquipAttribute(items);
            int[] equipPoints = new int[RoleAddPointHelper.PointNumericTypes.Length];
            for (int i = items.Count - 1; i >= 0; i--)
            {
                AttributeItem item = items[i];
                int pointIndex = GetPointIndex(item.AttributeID);
                if (pointIndex < 0)
                {
                    continue;
                }

                equipPoints[pointIndex] += (int)item.AttributeValue;
                items.RemoveAt(i);
            }

            for (int i = 0; i < equipPoints.Length; i++)
            {
                pointValues[i] += equipPoints[i];
                dic[NumericType.EquipPointBase + RoleAddPointHelper.PointNumericTypes[i]] = equipPoints[i];
            }

            NumericConvert.MergeAttributes(items, dic);
        }

        /// <summary>总点数 = 创角初始 + 等级固定 + 已分配自由点。</summary>
        public static int[] CalcTotalPointValues(NumericComponent numeric, int roleLv)
        {
            int[] initPoints = RoleAddPointHelper.GetInitPoints();
            int[] fixedByLevel = RoleAddPointHelper.GetCumulativeFixedPointsByLevel(roleLv);
            int[] pointValues = new int[RoleAddPointHelper.PointNumericTypes.Length];

            for (int i = 0; i < RoleAddPointHelper.PointNumericTypes.Length; i++)
            {
                int freeAssigned = numeric.GetAsInt(RoleAddPointHelper.PointNumericTypes[i]);
                pointValues[i] = initPoints[i] + fixedByLevel[i] + freeAssigned;
            }

            return pointValues;
        }

        /// <summary>六维加点转换成攻击/防御/命中等分项（不含体→生命）。</summary>
        public static void MergePointConvertAttrs(int[] pointValues, Dictionary<int, long> dic)
        {
            Dictionary<int, double> convertAttrs = RolePointConvertHelper.CalcAllConvertAttributes(pointValues);
            foreach (KeyValuePair<int, double> kv in convertAttrs)
            {
                AttrConfigManager.MergeAttributeValue(kv.Key, kv.Value, dic);
            }
        }

        /// <summary>体点数 → 生命上限固定值（HP_Fixed）。</summary>
        public static void MergeBodyHpFixed(RoleInfo roleInfo, int roleLv, int[] pointValues, Dictionary<int, long> dic)
        {
            int occupationId = RoleAddPointHelper.GetOccupationId(roleInfo);
            int bodyPoints = RolePointConvertHelper.GetBodyPointCount(pointValues);
            double roleHpFixed = RolePointConvertHelper.CalcRoleHpFixed(roleLv, bodyPoints, occupationId);
            AttrConfigManager.MergeAttributeValue(NumericType.HP_Fixed_11, roleHpFixed, dic);
        }
    }
}
