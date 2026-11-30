using System;
using System.Collections.Generic;
using UnityEngine;

namespace ET
{
   
    [ObjectSystem]
    public class DungeonHappyComponentAwake : AwakeSystem<DungeonHappyComponent>
    {
        public override void Awake(DungeonHappyComponent self)
        {
            //先刷新一次
            self.OnTimer();
        }
    }

    public static class DungeonHappyComponentSystem
    {
        public static int GetDropId(this DungeonHappyComponent self, int openDay)
        {
            string dropinfo = LDGlobalValueCategory.Instance.Get(102).Value;
            string[] dropList = dropinfo.Split('@');
            string[] firstDrop = dropList[0].Split(';');

            for (int i = dropList.Length - 1; i >= 0; i--)
            {
                string[] dropitem = dropList[i].Split(';');
                int day = int.Parse(dropitem[0]);
                int dropid = int.Parse((dropitem[1]));

                if (openDay >= day)
                {
                    return dropid;
                }
            }
            return int.Parse(firstDrop[1]);
        }

        public static void OnTimer(this DungeonHappyComponent self)
        {
            HashSet<int> dropcells = new HashSet<int>();
            List<Unit> droplist = UnitHelper.GetUnitList(self.DomainScene(), UnitType.DropItem);
            for (int i = 0; i < droplist.Count; i++)
            {
                DropComponent dropComponent = droplist[i].GetComponent<DropComponent>();
                dropcells.Add(dropComponent.CellIndex);
            }

            int openDay = ServerHelper.GetOpenServerDay(false, self.DomainZone());
            int dropid = self.GetDropId(openDay);

            UnitComponent unitComponent = self.DomainScene().GetComponent<UnitComponent>();
        }
    }
}
