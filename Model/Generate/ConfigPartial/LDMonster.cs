using System;
using System.Collections.Generic;
using System.Linq;

namespace ET
{
    public partial class LDMonsterCategory
    {

        private Dictionary<int, List<AttributeItem>> monsterInitAttribute = new Dictionary<int, List<AttributeItem>> { };

        private List<AttributeItem> emptyAttribute = new List<AttributeItem>();

        public override void AfterEndInit()
        {

            foreach (LDMonster monster in this.GetAll().Values)
            {
                
                if (!monsterInitAttribute.TryGetValue(monster.Id, out List<AttributeItem> monsterAttrs))
                {
                    monsterAttrs = new List<AttributeItem>();
                    monsterInitAttribute.Add(monster.Id, monsterAttrs);
                }


                string[] attributeList = monster.Attribute.Split("|");
                for (int i = 0; i < attributeList.Length; i++)
                {
                    string[] attribute = attributeList[i].Split("~");
                    // 属性 ID 和数值只接受 int，错误配置打印原文后中止加载。
                    if (attribute.Length != 2 || !int.TryParse(attribute[0], out int key) || !int.TryParse(attribute[1], out int value))
                    {
                        string message = $"怪物属性配置错误: 表=LDMonster Id={monster.Id} 属性片段={attributeList[i]} Attribute={monster.Attribute}，格式必须为 int~int";
                        Log.Error(message);
                        throw new FormatException(message);
                    }

                    monsterAttrs.Add(new AttributeItem() { AttributeID = key, AttributeValue = value });
                }

                bool hasHit = false;
                bool hasCrit = false;
                for (int i = 0; i < monsterAttrs.Count; i++)
                {
                    if (monsterAttrs[i].AttributeID == NumericType.P_HIT_Fixed_66)
                    {
                        hasHit = true;
                    }
                    else if (monsterAttrs[i].AttributeID == NumericType.P_CRI_Fixed_70)
                    {
                        hasCrit = true;
                    }
                }

                if (!hasHit)
                {
                    monsterAttrs.Add(new AttributeItem() { AttributeID = NumericType.P_HIT_Fixed_66, AttributeValue = 950 });
                }

                if (!hasCrit)
                {
                    monsterAttrs.Add(new AttributeItem() { AttributeID = NumericType.P_CRI_Fixed_70, AttributeValue = 50 });
                }
            }
        }

        public List<AttributeItem> GetMonsterAttri(int monsterid)
        {
            monsterInitAttribute.TryGetValue(monsterid, out List<AttributeItem> monsterAttrs);
            if (monsterAttrs == null)
            {
                return emptyAttribute;
            }

            return monsterAttrs;
        }

    }
}
