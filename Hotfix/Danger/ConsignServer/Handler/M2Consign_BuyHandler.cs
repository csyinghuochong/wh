using System;
using System.Collections.Generic;

namespace ET
{
    [ActorMessageHandler]
    public class M2Consign_BuyHandler : AMActorRpcHandler<Scene, M2Consign_BuyRequest, Consign2M_BuyResponse>
    {

        protected override async ETTask Run(Scene scene, M2Consign_BuyRequest request, Consign2M_BuyResponse response, Action reply)
        {
            ConsignSceneComponent consignScene = scene.GetComponent<ConsignSceneComponent>();
            using CoroutineLock consignLock = await CoroutineLockComponent.Instance.Wait(CoroutineLockType.Consign, consignScene.InstanceId);
            //获取列表,对应的缓存进行清空
            if (!consignScene.Initialized || request.UnitId <= 0 || request.ConsignItemInfo?.BagInfo == null
                || !ItemNewHelper.CheckValiedItem(request.ConsignItemInfo.BagInfo))
            {
                response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Item_NotExist);
                reply();
                return;
            }
            int belongId = request.ConsignItemInfo.BelongId;
            if (belongId <= 0 && request.ConsignItemInfo.BagInfo != null)
            {
                belongId = ConsignHelper.GetConsignBelongId(request.ConsignItemInfo.BagInfo);
            }

            DBConsignInfo dBPaiMainInfo = consignScene.GetPaiMaiDBByBelongId(belongId);
            List<ConsignItemInfo> paiMaiItemInfos = dBPaiMainInfo?.PaiMaiItemInfos;
            ConsignItemInfo paiMaiItemInfo = consignScene.FindShangJiaItemInList(paiMaiItemInfos, request.ConsignItemInfo.Id);
            if (paiMaiItemInfo == null)
            {
                paiMaiItemInfo = consignScene.FindShangJiaItem(0, request.ConsignItemInfo.Id, out paiMaiItemInfos);
            }

            if (paiMaiItemInfo == null || paiMaiItemInfos == null)
            {
                response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Item_NotExist);
                reply();
                return;
            }

            if (ConsignHelper.IsConsignExpired(paiMaiItemInfo))
            {
                response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Item_NotExist);
                reply();
                return;
            }
            
            if (request.BuyNum <= 0 || request.BuyNum > paiMaiItemInfo.BagInfo.ItemNum
                || request.UnitId == paiMaiItemInfo.UserId
                || (ConsignHelper.IsDesignatedShangJia(paiMaiItemInfo) && paiMaiItemInfo.TargetUserId != request.UnitId))
            {
                response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Operation_Fail);
                reply();
                return;
            }
            
            if (!ConsignHelper.TryGetTradeTotalPrice(paiMaiItemInfo.Price, request.BuyNum, out long needGold))
            {
                response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Operation_Fail);
                reply();
                return;
            }

            if (request.Gold < needGold)
            {
                WordHelper.SetShortageError(response, ItemBigType.Type_Item, ResourceItemId.Gold);
                reply();
                return;
            }

            long sellerGold = ConsignHelper.GetConsignSellerGold(needGold);
            BagInfo bagInfo = paiMaiItemInfo.BagInfo;
            int originalNum = bagInfo.ItemNum;
            int originalIndex = paiMaiItemInfos.IndexOf(paiMaiItemInfo);
            if (request.BuyNum == bagInfo.ItemNum)
            {
                response.ConsignItemInfo = paiMaiItemInfo;
                paiMaiItemInfos.Remove(paiMaiItemInfo);
            }
            else
            {
                bagInfo.ItemNum -= request.BuyNum;
                ConsignItemInfo sold = CloneHelper.DeepClone(paiMaiItemInfo);
                sold.BagInfo.ItemNum = request.BuyNum;
                sold.BagInfo.Loc = (int)ItemLocType.ItemLocBag;
                sold.BagInfo.BagInfoID = IdGenerater.Instance.GenerateId();
                sold.Id = IdGenerater.Instance.GenerateId();
                response.ConsignItemInfo = sold;
            }
            DBConsignInfo soldDB = consignScene.GetPaiMaiDBByBelongId(paiMaiItemInfo.BelongId);
            try
            {
                await consignScene.SavePaiMaiData(soldDB);
            }
            catch (Exception e)
            {
                bagInfo.ItemNum = originalNum;
                if (!paiMaiItemInfos.Contains(paiMaiItemInfo))
                {
                    paiMaiItemInfos.Insert(originalIndex, paiMaiItemInfo);
                }

                response.ConsignItemInfo = null;
                response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Operation_Fail);
                Log.Error(e);
                reply();
                return;
            }
            // 成交保存成功后，立即请求 Home 将卖家收入存入个人仓库。
            if (sellerGold > 0)
            {
                try
                {
                    Home2Consign_WarehouseIncomeResponse incomeResponse = (Home2Consign_WarehouseIncomeResponse)await ActorMessageSenderComponent.Instance.Call(
                            DBHelper.GetHomeServerId(UnitZoneHelper.GetHomeZone(paiMaiItemInfo.UserId)), new Consign2Home_WarehouseIncomeRequest
                            {
                                UnitId = paiMaiItemInfo.UserId,
                                TradeId = response.ConsignItemInfo.Id,
                                Gold = sellerGold,
                            });
                    if (incomeResponse.Error != ErrorCode.ERR_Success)
                    {
                        Log.Warning($"成交收入入账失败：TradeId={response.ConsignItemInfo.Id} UserId={paiMaiItemInfo.UserId} Gold={sellerGold} Error={incomeResponse.Error}");
                    }
                }
                catch (Exception e)
                {
                    // 成交已落库，入账异常单独记录，不将已成交订单回退为可再次出售。
                    Log.Warning($"成交收入入账异常：TradeId={response.ConsignItemInfo.Id} UserId={paiMaiItemInfo.UserId} Gold={sellerGold} {e}");
                }
            }

            reply();
            await ETTask.CompletedTask;
        }
    }
}
