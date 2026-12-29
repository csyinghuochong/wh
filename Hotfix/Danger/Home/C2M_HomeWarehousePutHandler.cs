using System;

namespace ET
{
    [ActorMessageHandler]
    public class C2M_HomeWarehousePutHandler : AMActorLocationRpcHandler<Unit, C2M_HomeWarehousePutRequest, M2C_HomeWarehousePutResponse>
    {
        /// <summary>先验本人背包与仓库容量，扣除后提交 Home；只有明确拒绝才退还，超时不盲目重复发放。</summary>
        protected override async ETTask Run(Unit unit, C2M_HomeWarehousePutRequest request, M2C_HomeWarehousePutResponse response, Action reply)
        {
            BagComponentServer bag = unit.GetComponent<BagComponentServer>();
            M2Home_WarehouseRequest innerRequest = new M2Home_WarehouseRequest
            {
                OperateType = HomeWarehouseOperation.Put,
                Preview = true,
            };
            BagInfo original = null;
            if (request.BagInfoID > 0)
            {
                BagInfo source = bag.GetItemByUId(request.BagInfoID);
                if (request.ItemID != 0 || request.ItemNum < 0 || source == null || !ItemNewHelper.IsValideBagLoc(source.Loc))
                {
                    response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Invalid_Data);
                    reply();
                    return;
                }
                int count = request.ItemNum == 0 ? source.ItemNum : request.ItemNum;
                if (count <= 0 || count > source.ItemNum)
                {
                    response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_NoItem);
                    reply();
                    return;
                }

                original = UnionWarehouseHelper.CloneBagInfo(source, count);
                innerRequest.BagInfo = UnionWarehouseHelper.CloneBagInfo(original, count);
            }
            else
            {
                if (request.BagInfoID != 0 || request.ItemID != ResourceItemId.Gold || request.ItemNum <= 0)
                {
                    response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Invalid_Data);
                    reply();
                    return;
                }
                if (bag.GetItemNumber(ItemBigType.Type_Item, ResourceItemId.Gold) < request.ItemNum)
                {
                    response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_NoItem);
                    reply();
                    return;
                }
                innerRequest.ItemID = ResourceItemId.Gold;
                innerRequest.ItemNum = request.ItemNum;
            }

            Home2M_WarehouseResponse inner = await HomeWarehouseMapHelper.Call(unit, innerRequest);
            if (inner.Error != ErrorCode.ERR_Success)
            {
                response.Error = inner.Error;
                response.Message = inner.Message;
                reply();
                return;
            }

            RoleInfoComponentServer role = unit.GetComponent<RoleInfoComponentServer>();
            if (original != null)
            {
                if (!bag.OnCostItemData(original.BagInfoID, original.ItemNum, (ItemLocType)original.Loc))
                {
                    response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_NoItem);
                    reply();
                    return;
                }
            }
            else
            {
                // 预检期间也可能有系统扣款，提交前重新检查本人余额。
                if (bag.GetItemNumber(ItemBigType.Type_Item, ResourceItemId.Gold) < request.ItemNum)
                {
                    response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_NoItem);
                    reply();
                    return;
                }
                role.UpdateRoleData(UserDataType.ItemResource, (-request.ItemNum).ToString(), true, 0, itemId: ResourceItemId.Gold);
            }

            innerRequest.Preview = false;
            inner = await HomeWarehouseMapHelper.Call(unit, innerRequest);
            response.Error = inner.Error;
            response.Message = inner.Message;
            if (inner.Error != ErrorCode.ERR_Success)
            {
                if (original != null)
                {
                    HomeWarehouseMapHelper.RestoreRemainingStatus(unit, original);
                    original.BagInfoID = IdGenerater.Instance.GenerateId();
                    int refundError = await HomeWarehouseMapHelper.DeliverItem(unit, original);
                    if (refundError != ErrorCode.ERR_Success)
                    {
                        response.Error = refundError;
                    }
                }
                else
                {
                    role.UpdateRoleData(UserDataType.ItemResource, request.ItemNum.ToString(), true, 0, itemId: ResourceItemId.Gold);
                }
                reply();
                return;
            }

            if (original != null)
            {
                HomeWarehouseMapHelper.BindRemainingItem(unit, request.BagInfoID);
            }
            response.WarehouseList = inner.WarehouseList;
            response.WarehouseGold = inner.WarehouseGold;
            response.WarehouseAddedCellNum = inner.WarehouseAddedCellNum;
            reply();
        }
    }
}
