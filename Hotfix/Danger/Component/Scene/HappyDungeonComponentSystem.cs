using System;
using System.Collections.Generic;
using UnityEngine;

namespace ET
{
    [Timer(TimerType.HappyDungeonTimer)]
    public class HappyDungeonTimer : ATimer<HappyDungeonComponent>
    {
        public override void Run(HappyDungeonComponent self)
        {
            try
            {
                self.OnTimer();
            }
            catch (Exception e)
            {
                Log.Error($"move timer error: {self.Id}\n{e}");
            }
        }
    }

    public class HappyDungeonComponentDestory : DestroySystem<HappyDungeonComponent>
    {
        public override void Destroy(HappyDungeonComponent self)
        {
            TimerComponent.Instance.Remove(ref self.Timer);
        }
    }

    public static class HappyDungeonComponentSystem
    {

        public static int GetDropId(this HappyDungeonComponent self, int openDay)
        {
            string dropinfo = LDGlobalValueCategory.Instance.Get(96).Value;
            string[] dropList = dropinfo.Split('@');
            string[] firstDropItem = dropList[0].Split(';');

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
            return int.Parse(firstDropItem[1]);
        }

        public static void OnHappyBegin(this HappyDungeonComponent self)
        {
            TimerComponent.Instance.Remove(ref self.Timer);

            //self.Timer = TimerComponent.Instance.NewRepeatedTimer(HappyFubenConfig.ItemFreshTime, TimerType.HappyDungeonTimer, self);

            //先刷新一次
            self.OnTimer();
        }

        public static async ETTask OnHappyOver(this HappyDungeonComponent self)
        {
            TimerComponent.Instance.Remove(ref self.Timer);
            Scene fubnescene = self.DomainScene();
            TransferArgs args = new TransferArgs(sceneType: MapTypeEnum.MainCityScene, sceneId: 0);

            await TimerComponent.Instance.WaitAsync(TimeHelper.Minute);
            List<Unit> units = fubnescene.GetComponent<UnitComponent>().GetAll();
            for (int i = 0; i < units.Count; i++)
            {
                if (units[i].Type != UnitType.Player)
                {
                    continue;
                }
                if (units[i].IsDisposed || units[i].IsRobot())
                {
                    continue;
                }
                await TransferHelper.TransferUnit(units[i], args);
            }
            await TimerComponent.Instance.WaitAsync(RandomHelper.RandomNumber(10000, 20000));
            TransferHelper.NoticeFubenCenter(fubnescene, 2).Coroutine();
            fubnescene.Dispose();
        }

        public static void OnTimer(this HappyDungeonComponent self)
        {
           
            HashSet<int> dropcells = new HashSet<int>();
            List<Unit> droplist = UnitHelper.GetUnitList(self.DomainScene(), UnitType.DropItem);
            for (int i = 0; i < droplist.Count; i++)
            {
                dropcells.Add(droplist[i].GetComponent<DropComponent>().CellIndex);
            }

            int openDay = ServerHelper.GetOpenServerDay(false, self.DomainZone());
            int dropid = self.GetDropId(openDay);

            List<RewardItem> rewardist = new List<RewardItem>();
            UnitComponent unitComponent = self.DomainScene().GetComponent<UnitComponent>();
            List<Unit> unitlist = UnitHelper.GetUnitList(self.DomainScene(), UnitType.Player);
        }

        public static void NoticeRefreshTime(this HappyDungeonComponent self, Unit unit)
        {
        }
    }
}
