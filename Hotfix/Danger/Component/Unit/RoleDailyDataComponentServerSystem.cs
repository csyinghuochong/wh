using System.Collections.Generic;

namespace ET
{
    [ObjectSystem]
    public class RoleDailyDataComponentAwakeSystem : AwakeSystem<RoleDailyDataComponentServer>
    {
        public override void Awake(RoleDailyDataComponentServer self)
        {
            self.InitLists();
        }
    }

    [ObjectSystem]
    public class RoleDailyDataComponentDeserializeSystem : DeserializeSystem<RoleDailyDataComponentServer>
    {
        public override void Deserialize(RoleDailyDataComponentServer self)
        {
            self.InitLists();
        }
    }

    public static class RoleDailyDataComponentServerSystem
    {
        /// <summary>仅 Awake / Deserialize 调用，业务接口不要再补列表。</summary>
        public static void InitLists(this RoleDailyDataComponentServer self)
        {
            RoleDailyData data = self.Data ??= new RoleDailyData();
            data.DayFubenTimes ??= new List<IntLongPair>();
            data.WeekFubenTimes ??= new List<IntLongPair>();
            data.DayItemUseTimes ??= new List<IntLongPair>();
            data.BuyStoreItems ??= new List<IntLongPair>();
            self.PersonalRandomShops ??= new Dictionary<int, List<ShopGoodsItem>>();
            self.ShopRefreshTime ??= new Dictionary<int, long>();
        }

        public static void OnDailyReset(this RoleDailyDataComponentServer self)
        {
            Unit unit = self.GetParent<Unit>();
            if (unit == null || unit.Type != UnitType.Player)
            {
                return;
            }

            self.ClearDayLists(RoleDailyClearType.Day);
        }

        /// <summary>
        /// 按类型清理：Day=日清字段+日活跃；Week=周活跃。
        /// </summary>
        public static void ClearDayLists(this RoleDailyDataComponentServer self, int clearType = RoleDailyClearType.Day)
        {
            RoleDailyData data = self.GetDailyData();

            if (clearType == RoleDailyClearType.Week)
            {
                data.WeeklyActivePoint = 0;
                SetCount(data.Currencies, ResourceItemId.WeeklyActive, 0);
                data.WeekFubenTimes.Clear();
                return;
            }

            // 日清不含商店。本次购买数量按各商店 Auto_Refresh 清，终身购买数量不清。
            // 每日进入次数凌晨 5 点清。每周进入次数在周一凌晨 5 点的周清里清。
            data.DayFubenTimes.Clear();
            data.DayItemUseTimes ??= new List<IntLongPair>();
            data.DayItemUseTimes.Clear();
            data.DailyActivePoint = 0;
            SetCount(data.Currencies, ResourceItemId.DailyActive, 0);
            data.VipDailyClaimed = 0;
        }

        /// <summary>增加日/周活跃点数并推送</summary>
        public static void AddActivePoint(this RoleDailyDataComponentServer self, int userDataType, int add, bool notice = true)
        {
            if (add <= 0)
            {
                return;
            }

            RoleDailyData data = self.GetDailyData();

            if (userDataType == ResourceItemId.DailyActive)
            {
                data.DailyActivePoint += add;
                AddCount(data.Currencies, ResourceItemId.DailyActive, add);
            }
            else if (userDataType == ResourceItemId.WeeklyActive)
            {
                data.WeeklyActivePoint += add;
                AddCount(data.Currencies, ResourceItemId.WeeklyActive, add);
            }
            else
            {
                return;
            }

            if (notice)
            {
                self.NotifyUpdate();
            }
        }

        public static int GetDailyActivePoint(this RoleDailyDataComponentServer self)
        {
            RoleDailyData data = self.GetDailyData();
            int fromDict = GetCount(data.Currencies, ResourceItemId.DailyActive);
            return fromDict != 0 || HasCount(data.Currencies, ResourceItemId.DailyActive)
                    ? fromDict
                    : data.DailyActivePoint;
        }

        public static int GetWeeklyActivePoint(this RoleDailyDataComponentServer self)
        {
            RoleDailyData data = self.GetDailyData();
            int fromDict = GetCount(data.Currencies, ResourceItemId.WeeklyActive);
            return fromDict != 0 || HasCount(data.Currencies, ResourceItemId.WeeklyActive)
                    ? fromDict
                    : data.WeeklyActivePoint;
        }

        public static bool HasCount(List<IntLongPair> list, int keyId)
        {
            if (list == null)
            {
                return false;
            }

            for (int i = 0; i < list.Count; i++)
            {
                if (list[i].KeyId == keyId)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// 请求时刷新。到点清该店本次购买数量；Type 2/3 重抽货架。
        /// Type 9 只清玩家本次购买数量，货架在 ActivityScene。
        /// </summary>
        public static void TryRefreshShop(this RoleDailyDataComponentServer self, int shopId)
        {
            if (!LDShopCategory.Instance.Contain(shopId))
            {
                return;
            }

            LDShop shop = LDShopCategory.Instance.Get(shopId);
            long now = TimeHelper.ServerNow();
            self.ShopRefreshTime.TryGetValue(shopId, out long last);
            bool refresh = ActivityHelper.IsShopRefreshDue(shop.Auto_Refresh, last, now);
            if (last > 0 && !refresh)
            {
                return;
            }

            if (refresh && self.ClearShopPeriodBuys(shopId))
            {
                self.NotifyUpdate();
            }

            self.EnsurePersonalShelf(shop, refresh);
            self.ShopRefreshTime[shopId] = now;
        }

        /// <summary>清空该商店商品的本次购买数量。终身购买数量不动。</summary>
        public static bool ClearShopPeriodBuys(this RoleDailyDataComponentServer self, int shopId)
        {
            List<LDShop_Goods> goodsList = LDShop_GoodsCategory.Instance.GetShopGoodsList(shopId);
            HashSet<int> goodsIds = new HashSet<int>();
            for (int i = 0; i < goodsList.Count; i++)
            {
                goodsIds.Add(goodsList[i].Id);
            }

            List<IntLongPair> buys = self.GetDailyData().BuyStoreItems;
            return buys.RemoveAll(pair => goodsIds.Contains(pair.KeyId)) > 0;
        }

        /// <summary>Type 2/3 个人货架。forceRegen 为 true 时按刷新重抽。</summary>
        private static void EnsurePersonalShelf(this RoleDailyDataComponentServer self, LDShop shop, bool forceRegen)
        {
            if (shop.Type != ShopType.RandomRepeat && shop.Type != ShopType.RandomUnique)
            {
                return;
            }

            if (!forceRegen
                && self.PersonalRandomShops.TryGetValue(shop.Id, out List<ShopGoodsItem> list)
                && list != null
                && list.Count > 0)
            {
                return;
            }

            self.PersonalRandomShops[shop.Id] = RandomShopHelper.InitShopItemInfos(shop.Id);
        }

        /// <summary>个人随机商店（Type 2/3）货架。先走 TryRefreshShop，再取已生成的列表。</summary>
        public static List<ShopGoodsItem> GetOrInitPersonalRandomShop(this RoleDailyDataComponentServer self, int shopId)
        {
            if (self.PersonalRandomShops.TryGetValue(shopId, out List<ShopGoodsItem> list)
                && list != null
                && list.Count > 0)
            {
                return list;
            }

            list = RandomShopHelper.InitShopItemInfos(shopId);
            self.PersonalRandomShops[shopId] = list;
            return list;
        }

        public static RoleDailyData GetDailyData(this RoleDailyDataComponentServer self)
        {
            return self.Data ??= new RoleDailyData();
        }

        public static int GetCount(List<IntLongPair> list, int keyId)
        {
            if (list == null)
            {
                return 0;
            }

            for (int i = 0; i < list.Count; i++)
            {
                if (list[i].KeyId == keyId)
                {
                    return (int)list[i].Value;
                }
            }

            return 0;
        }

        public static void AddCount(List<IntLongPair> list, int keyId, int add)
        {
            if (list == null || add <= 0)
            {
                return;
            }

            for (int i = 0; i < list.Count; i++)
            {
                if (list[i].KeyId == keyId)
                {
                    list[i].Value += add;
                    return;
                }
            }

            list.Add(new IntLongPair { KeyId = keyId, Value = add });
        }

        public static void SetCount(List<IntLongPair> list, int keyId, long value)
        {
            if (list == null)
            {
                return;
            }

            for (int i = 0; i < list.Count; i++)
            {
                if (list[i].KeyId == keyId)
                {
                    list[i].Value = value;
                    return;
                }
            }

            list.Add(new IntLongPair { KeyId = keyId, Value = value });
        }

        #region 副本次数 DayFubenTimes

        public static long GetSceneFubenTimes(this RoleDailyDataComponentServer self, int sceneId)
        {
            return GetCount(self.GetDailyData().DayFubenTimes, sceneId);
        }


        public static long GetSceneWeekFubenTimes(this RoleDailyDataComponentServer self, int sceneId)
        {
            return GetCount(self.GetDailyData().WeekFubenTimes, sceneId);
        }

        /// <summary>有每日或每周上限才记次，并推给客户端。0 不限制，不记。</summary>
        public static bool AddSceneEnterTimes(this RoleDailyDataComponentServer self, int sceneId)
        {
            return self.ChangeSceneEnterTimes(sceneId, 1);
        }

        public static bool RollbackSceneEnterTimes(this RoleDailyDataComponentServer self, int sceneId)
        {
            return self.ChangeSceneEnterTimes(sceneId, -1);
        }

        private static bool ChangeSceneEnterTimes(this RoleDailyDataComponentServer self, int sceneId, int delta)
        {
            if (sceneId <= 0 || !LDSceneCategory.Instance.Contain(sceneId) || delta == 0)
            {
                return false;
            }

            LDScene scene = LDSceneCategory.Instance.Get(sceneId);
            RoleDailyData data = self.GetDailyData();
            bool changed = false;
            if (scene.GetDayEnterNum() > 0)
            {
                data.DayFubenTimes ??= new List<IntLongPair>();
                if (delta > 0)
                {
                    AddCount(data.DayFubenTimes, sceneId, delta);
                }
                else
                {
                    SubCount(data.DayFubenTimes, sceneId);
                }

                changed = true;
            }

            if (scene.GetWeekEnterNum() > 0)
            {
                data.WeekFubenTimes ??= new List<IntLongPair>();
                if (delta > 0)
                {
                    AddCount(data.WeekFubenTimes, sceneId, delta);
                }
                else
                {
                    SubCount(data.WeekFubenTimes, sceneId);
                }

                changed = true;
            }

            if (!changed)
            {
                return false;
            }

            self.NotifyUpdate();
            return true;
        }

        private static void SubCount(List<IntLongPair> list, int keyId)
        {
            if (list == null)
            {
                return;
            }

            for (int i = 0; i < list.Count; i++)
            {
                if (list[i].KeyId != keyId)
                {
                    continue;
                }

                list[i].Value -= 1;
                if (list[i].Value < 0)
                {
                    list[i].Value = 0;
                }

                return;
            }
        }

        public static void ClearFubenTimes(this RoleDailyDataComponentServer self, int sceneId)
        {
            SetCount(self.GetDailyData().DayFubenTimes, sceneId, 0);
        }

        /// <summary>扣减副本次数（AddFubenTimes 命名沿用旧接口）。</summary>
        public static void AddFubenTimes(this RoleDailyDataComponentServer self, int sceneId, int times)
        {
            long cur = GetCount(self.GetDailyData().DayFubenTimes, sceneId) - times;
            if (cur < 0)
            {
                cur = 0;
            }

            SetCount(self.GetDailyData().DayFubenTimes, sceneId, cur);
        }

        #endregion


        #region 商店限购

        /// <summary>本次购买数量。本刷新周期已购，商店按 Auto_Refresh 刷新时清空。上限 Limit_Num。</summary>
        public static int GetBuyStorePeriod(this RoleDailyDataComponentServer self, int goodsId)
        {
            return GetCount(self.GetDailyData().BuyStoreItems, goodsId);
        }

        /// <summary>终身购买数量。不随商店刷新清空。上限 Limit_Num_Forever。</summary>
        public static int GetBuyStoreForever(this RoleDailyDataComponentServer self, int goodsId)
        {
            RoleInfo roleInfo = self.GetParent<Unit>()?.GetComponent<RoleInfoComponentServer>()?.RoleInfo;
            if (roleInfo == null)
            {
                return 0;
            }

            roleInfo.BuyStoreItemsForever ??= new List<IntLongPair>();
            return GetCount(roleInfo.BuyStoreItemsForever, goodsId);
        }

        /// <summary>增加本次+终身购买次数，并推送 Update。</summary>
        public static void AddShopBuy(this RoleDailyDataComponentServer self, int goodsId, int buyNumber, bool period, bool forever)
        {
            if (buyNumber <= 0)
            {
                return;
            }

            if (period)
            {
                AddCount(self.GetDailyData().BuyStoreItems, goodsId, buyNumber);
            }

            if (forever)
            {
                RoleInfo roleInfo = self.GetParent<Unit>()?.GetComponent<RoleInfoComponentServer>()?.RoleInfo;
                if (roleInfo != null)
                {
                    roleInfo.BuyStoreItemsForever ??= new List<IntLongPair>();
                    AddCount(roleInfo.BuyStoreItemsForever, goodsId, buyNumber);
                }
            }

            self.NotifyUpdate();
        }

        #endregion

        #region 道具今日使用次数

        /// <summary>今日已用。凌晨 5 点随日清清空。上限 LDItem.DayUseNum。</summary>
        public static int GetDayItemUse(this RoleDailyDataComponentServer self, int itemId)
        {
            return GetCount(self.GetDailyData().DayItemUseTimes, itemId);
        }

        /// <summary>DayUseNum 大于 0 才限制。0 不限制。不写次数。</summary>
        public static int CheckDayItemUse(this RoleDailyDataComponentServer self, LDItem ldItem, int num)
        {
            if (ldItem == null || num <= 0)
            {
                return LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Invalid_Data);
            }

            if (ldItem.DayUseNum > 0 && self.GetDayItemUse(ldItem.Id) + num > ldItem.DayUseNum)
            {
                return LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Item_Over_UseTime);
            }

            return ErrorCode.ERR_Success;
        }

        /// <summary>DayUseNum 大于 0 才记今日次数，并推日清包。0 不限制，不记，不同步。</summary>
        public static void AddDayItemUse(this RoleDailyDataComponentServer self, int itemId, int num)
        {
            if (itemId <= 0 || num <= 0 || !LDItemCategory.Instance.Contain(itemId))
            {
                return;
            }

            LDItem ldItem = LDItemCategory.Instance.Get(itemId);
            if (ldItem.DayUseNum <= 0)
            {
                return;
            }

            RoleDailyData data = self.GetDailyData();
            data.DayItemUseTimes ??= new List<IntLongPair>();
            AddCount(data.DayItemUseTimes, itemId, num);
            self.NotifyUpdate();
        }

        #endregion

        #region 组队副本次数 TeamDungeonTimes

        public static int GetTeamDungeonTimes(this RoleDailyDataComponentServer self)
        {
            return 0;
        }

        public static void AddTeamDungeonTimes(this RoleDailyDataComponentServer self, bool notice = true)
        {
            
            if (notice)
            {
                self.NotifyUpdate();
            }
        }

        #endregion

        #region VIP专属福利今日领取 VipDailyClaimed 0未领 1已领

        public static int GetVipDailyClaimed(this RoleDailyDataComponentServer self)
        {
            return self.GetDailyData().VipDailyClaimed;
        }

        public static void SetVipDailyClaimed(this RoleDailyDataComponentServer self, int value, bool notice = true)
        {
            self.GetDailyData().VipDailyClaimed = value;
            if (notice)
            {
                self.NotifyUpdate();
            }
        }

        #endregion



        public static void OnLogin(this RoleDailyDataComponentServer self)
        {
            // 全量由客户端 LoginHelper 请求 C2M_RoleDailyDataRequest，不再登录主动推 Init
        }

        public static void FillInitResponse(this RoleDailyDataComponentServer self, M2C_RoleDailyDataInit response)
        {
            RoleInfo roleInfo = self.GetParent<Unit>()?.GetComponent<RoleInfoComponentServer>()?.RoleInfo;
            response.Data = self.CloneDailyData();
            response.BuyStoreItemsForever = CloneKvList(roleInfo?.BuyStoreItemsForever);
            response.Error = ErrorCode.ERR_Success;
        }

        public static void NotifyInit(this RoleDailyDataComponentServer self)
        {
            // 保留空实现避免旧调用编译失败；请走 C2M_RoleDailyDataRequest
        }

        public static void NotifyUpdate(this RoleDailyDataComponentServer self, int reason = 0)
        {
            Unit unit = self.GetParent<Unit>();
            if (unit == null || unit.GetComponent<UnitGateComponent>() == null)
            {
                return;
            }

            RoleInfo roleInfo = unit.GetComponent<RoleInfoComponentServer>()?.RoleInfo;
            M2C_RoleDailyDataUpdate msg = new M2C_RoleDailyDataUpdate
            {
                Data = self.CloneDailyData(),
                BuyStoreItemsForever = CloneKvList(roleInfo?.BuyStoreItemsForever),
                Reason = reason,
            };
            MessageHelper.SendToClient(unit, msg);
        }

        private static RoleDailyData CloneDailyData(this RoleDailyDataComponentServer self)
        {
            RoleDailyData src = self.GetDailyData();
            return new RoleDailyData
            {
                DayFubenTimes = CloneKvList(src.DayFubenTimes),
                WeekFubenTimes = CloneKvList(src.WeekFubenTimes),
                DayItemUseTimes = CloneKvList(src.DayItemUseTimes),
                BuyStoreItems = CloneKvList(src.BuyStoreItems),
                DailyActivePoint = src.DailyActivePoint,
                WeeklyActivePoint = src.WeeklyActivePoint,
                VipDailyClaimed = src.VipDailyClaimed,
            };
        }

        private static List<IntLongPair> CloneKvList(List<IntLongPair> src)
        {
            List<IntLongPair> list = new List<IntLongPair>();
            if (src == null)
            {
                return list;
            }

            for (int i = 0; i < src.Count; i++)
            {
                list.Add(new IntLongPair { KeyId = src[i].KeyId, Value = src[i].Value });
            }

            return list;
        }
    }
}
