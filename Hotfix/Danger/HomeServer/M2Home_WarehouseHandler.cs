using System;

namespace ET
{
    [ActorMessageHandler]
    public class M2Home_WarehouseHandler : AMActorRpcHandler<Scene, M2Home_WarehouseRequest, Home2M_WarehouseResponse>
    {
        /// <summary>按仓库所属角色串行读写独立文档；预检不落库，提交保存成功后才回包。</summary>
        protected override async ETTask Run(Scene scene, M2Home_WarehouseRequest request, Home2M_WarehouseResponse response, Action reply)
        {
            if (request.UnitId <= 0 || UnitZoneHelper.GetHomeZone(request.UnitId) != scene.DomainZone())
            {
                response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Invalid_Data);
                reply();
                return;
            }

            using (await CoroutineLockComponent.Instance.Wait(CoroutineLockType.Home, request.UnitId))
            {
                DBHomeWarehouse warehouse = await DBHelper.GetComponent<DBHomeWarehouse>(scene.DomainZone(), request.UnitId)
                        ?? new DBHomeWarehouse { Id = request.UnitId };
                response.Error = Apply(warehouse, request, response);
                if (response.Error != ErrorCode.ERR_Success)
                {
                    reply();
                    return;
                }

                if (!request.Preview && request.OperateType != HomeWarehouseOperation.Info)
                {
                    await DBHelper.SaveComponent(scene.DomainZone(), request.UnitId, warehouse);
                }
                response.WarehouseList = warehouse.WarehouseList;
                response.WarehouseGold = warehouse.WarehouseGold;
                response.WarehouseAddedCells = CellNumHelper.ToProto(warehouse.WarehouseAddedCells);
                reply();
            }
        }

        private static int Apply(DBHomeWarehouse warehouse, M2Home_WarehouseRequest request, Home2M_WarehouseResponse response)
        {
            switch (request.OperateType)
            {
                case HomeWarehouseOperation.Info:
                    return ErrorCode.ERR_Success;
                case HomeWarehouseOperation.Put:
                    return Put(warehouse, request);
                case HomeWarehouseOperation.Take:
                    return Take(warehouse, request, response);
                case HomeWarehouseOperation.BuyCell:
                    return BuyCell(warehouse, request, response);
                default:
                    return LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Invalid_Data);
            }
        }

        /// <summary>预检按仓库页签和下一格配置返回费用；地图服扣费后提交，锁内重验该页购买格数，通过才增加一格。</summary>
        private static int BuyCell(DBHomeWarehouse warehouse, M2Home_WarehouseRequest request, Home2M_WarehouseResponse response)
        {
            ItemLocType bagType = ItemNewHelper.GetHomeWarehouseBagType(request.BelongID);
            if (bagType == ItemLocType.ItemLocMax || !LDBelongCategory.Instance.Contain(request.BelongID))
            {
                return LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Invalid_Data);
            }

            int capacity = HomeWarehouseHelper.GetCellMax(warehouse, bagType);
            if (capacity <= 0 || capacity == int.MaxValue)
            {
                return LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Exceeds_Limit);
            }

            int addedCells = CellNumHelper.Get(warehouse.WarehouseAddedCells, request.BelongID);
            int error = CellNumHelper.GetBuyCellCost(request.BelongID, addedCells, out RewardItem cost);
            if (error != ErrorCode.ERR_Success)
            {
                return error;
            }

            response.Cost = cost;
            if (request.Preview)
            {
                return ErrorCode.ERR_Success;
            }
            if (request.AddedCellNum != addedCells)
            {
                return LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Invalid_Data);
            }

            CellNumHelper.Add(warehouse.WarehouseAddedCells, request.BelongID);
            return ErrorCode.ERR_Success;
        }

        private static int Put(DBHomeWarehouse warehouse, M2Home_WarehouseRequest request)
        {
            if (request.BagInfo != null)
            {
                if (request.BagInfoID != 0 || request.ItemID != 0 || request.ItemNum != 0)
                {
                    return LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Invalid_Data);
                }
                int error = HomeWarehouseHelper.CheckPut(warehouse, request.BagInfo);
                if (error != ErrorCode.ERR_Success)
                {
                    return error;
                }
                if (!request.Preview)
                {
                    HomeWarehouseHelper.PutItem(warehouse, request.BagInfo);
                }
                return ErrorCode.ERR_Success;
            }

            if (request.BagInfoID != 0 || request.ItemID != ResourceItemId.Gold || request.ItemNum <= 0
                    || warehouse.WarehouseGold < 0 || warehouse.WarehouseGold > long.MaxValue - request.ItemNum)
            {
                return LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Invalid_Data);
            }
            if (!request.Preview)
            {
                warehouse.WarehouseGold += request.ItemNum;
            }
            return ErrorCode.ERR_Success;
        }

        private static int Take(DBHomeWarehouse warehouse, M2Home_WarehouseRequest request, Home2M_WarehouseResponse response)
        {
            if (request.BagInfo != null || request.BagInfoID < 0)
            {
                return LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Invalid_Data);
            }
            if (request.BagInfoID > 0)
            {
                if (request.ItemID != 0)
                {
                    return LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Invalid_Data);
                }
                int error = HomeWarehouseHelper.GetTakeItem(warehouse, request.BagInfoID, request.ItemNum, out BagInfo item);
                if (error != ErrorCode.ERR_Success)
                {
                    return error;
                }
                response.BagInfo = item;
                if (!request.Preview)
                {
                    HomeWarehouseHelper.TakeItem(warehouse, request.BagInfoID, item.ItemNum);
                }
                return ErrorCode.ERR_Success;
            }

            if (request.ItemID != ResourceItemId.Gold || request.ItemNum <= 0)
            {
                return LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Invalid_Data);
            }
            if (warehouse.WarehouseGold < request.ItemNum)
            {
                return LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_NoItem);
            }
            if (!request.Preview)
            {
                warehouse.WarehouseGold -= request.ItemNum;
            }
            return ErrorCode.ERR_Success;
        }

    }
}
