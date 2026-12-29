using System;

namespace ET
{
    [ActorMessageHandler]
    public class C2M_HomeWarehouseTakeHandler : AMActorLocationRpcHandler<Unit, C2M_HomeWarehouseTakeRequest, M2C_HomeWarehouseTakeResponse>
    {
        /// <summary>Home 先返回实际取出物品；地图服检查背包，再提交扣仓，最后交付物品或铜币，无需密码。</summary>
        protected override async ETTask Run(Unit unit, C2M_HomeWarehouseTakeRequest request, M2C_HomeWarehouseTakeResponse response, Action reply)
        {
            if (request.BagInfoID < 0 || request.ItemNum < 0
                    || (request.BagInfoID > 0 && request.ItemID != 0)
                    || (request.BagInfoID == 0 && (request.ItemID != ResourceItemId.Gold || request.ItemNum <= 0)))
            {
                response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Invalid_Data);
                reply();
                return;
            }

            BagComponentServer bag = unit.GetComponent<BagComponentServer>();
            M2Home_WarehouseRequest innerRequest = new M2Home_WarehouseRequest
            {
                OperateType = HomeWarehouseOperation.Take,
                BagInfoID = request.BagInfoID,
                ItemID = request.ItemID,
                ItemNum = request.ItemNum,
                Preview = true,
            };
            Home2M_WarehouseResponse inner = await HomeWarehouseMapHelper.Call(unit, innerRequest);
            if (inner.Error != ErrorCode.ERR_Success)
            {
                response.Error = inner.Error;
                response.Message = inner.Message;
                reply();
                return;
            }

            if (request.BagInfoID > 0)
            {
                if (!UnionWarehouseServerHelper.CanReceive(bag, inner.BagInfo))
                {
                    response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Bag_Full);
                    reply();
                    return;
                }
                innerRequest.ItemNum = inner.BagInfo.ItemNum;
            }
            else if (bag.GetItemNumber(ItemBigType.Type_Item, ResourceItemId.Gold) > long.MaxValue - request.ItemNum)
            {
                response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Exceeds_Limit);
                reply();
                return;
            }

            innerRequest.Preview = false;
            inner = await HomeWarehouseMapHelper.Call(unit, innerRequest);
            response.Error = inner.Error;
            response.Message = inner.Message;
            if (inner.Error != ErrorCode.ERR_Success)
            {
                reply();
                return;
            }

            if (request.BagInfoID > 0)
            {
                inner.BagInfo.BagInfoID = IdGenerater.Instance.GenerateId();
                response.Error = await HomeWarehouseMapHelper.DeliverItem(unit, inner.BagInfo);
            }
            else
            {
                unit.GetComponent<RoleInfoComponentServer>().UpdateRoleData(UserDataType.ItemResource,
                        request.ItemNum.ToString(), true, 0, itemId: ResourceItemId.Gold);
            }
            response.WarehouseList = inner.WarehouseList;
            response.WarehouseGold = inner.WarehouseGold;
            response.WarehouseAddedCellNum = inner.WarehouseAddedCellNum;
            reply();
        }
    }
}
