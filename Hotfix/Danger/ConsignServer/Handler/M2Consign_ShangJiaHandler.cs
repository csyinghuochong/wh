using System;

namespace ET
{

    [ActorMessageHandler]
    public class M2Consign_ShangJiaHandler : AMActorRpcHandler<Scene, M2Consign_ShangJiaRequest, Consign2M_ShangJiaResponse>
    {

        protected override async ETTask Run(Scene scene, M2Consign_ShangJiaRequest request, Consign2M_ShangJiaResponse response, Action reply)
        {
            ConsignSceneComponent consign = scene.GetComponent<ConsignSceneComponent>();
            // 使用角色服生成的上架记录 ID 串联接收、校验和入库结果。
            string logContext = $"Zone={scene.DomainZone()} UserId={request.UnitID} ConsignId={request.ConsignItemInfo?.Id} BagInfoID={request.ConsignItemInfo?.BagInfo?.BagInfoID} ItemType={request.ConsignItemInfo?.BagInfo?.ItemType} ItemID={request.ConsignItemInfo?.BagInfo?.ItemID}";
            Console.WriteLine($"[寄售上架][交易服收到] {logContext} Initialized={consign.Initialized} BelongId={request.ConsignItemInfo?.BelongId} Num={request.ConsignItemInfo?.BagInfo?.ItemNum} ItemFlags={request.ConsignItemInfo?.BagInfo?.ItemFlags}");
            using CoroutineLock consignLock = await CoroutineLockComponent.Instance.Wait(CoroutineLockType.Consign, consign.InstanceId);
            if (!consign.Initialized)
            {
                response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Item_NotExist);
                Console.WriteLine($"[寄售上架][交易服拒绝] 原因=交易服尚未初始化完成 {logContext} Error={response.Error}");
                reply();
                return;
            }
            if (request.ConsignItemInfo?.BagInfo == null)
            {
                response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Item_NotExist);
                Console.WriteLine($"[寄售上架][交易服拒绝] 原因=缺少道具数据 {logContext} Error={response.Error}");
                reply();
                return;
            }
            if (request.UnitID <= 0 || request.ConsignItemInfo.UserId != request.UnitID)
            {
                response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Item_NotExist);
                Console.WriteLine($"[寄售上架][交易服拒绝] 原因=上架角色不匹配 {logContext} ConsignUserId={request.ConsignItemInfo.UserId} Error={response.Error}");
                reply();
                return;
            }
            if (!ItemNewHelper.CheckValiedItem(request.ConsignItemInfo.BagInfo))
            {
                response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Item_NotExist);
                Console.WriteLine($"[寄售上架][交易服拒绝] 原因=交易服道具配置不存在或道具类型无效 {logContext} Error={response.Error}");
                reply();
                return;
            }

            ConsignItemInfo consignItem = request.ConsignItemInfo;
            if (consignItem.Price <= 0 || consignItem.BagInfo.ItemNum <= 0
                || !ConsignHelper.TryGetTradeTotalPrice(consignItem.Price, consignItem.BagInfo.ItemNum, out _))
            {
                response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Invalid_Data);
                reply();
                return;
            }

            if (consignItem.BelongId <= 0 && consignItem.BagInfo != null)
            {
                consignItem.BelongId = ConsignHelper.GetConsignBelongId(consignItem.BagInfo);
            }

            DBConsignInfo dBPaiMainInfo = scene.GetComponent<ConsignSceneComponent>().GetOrCreatePaiMaiDBByBelongId(consignItem.BelongId);
            scene.GetComponent<ConsignSceneComponent>().InsertShangJiaItem(dBPaiMainInfo, consignItem);

            try
            {
                await consign.SavePaiMaiData(dBPaiMainInfo);
            }
            catch (Exception e)
            {
                dBPaiMainInfo.PaiMaiItemInfos.Remove(consignItem);
                response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Operation_Fail);
                Console.WriteLine($"[寄售上架][交易服入库失败] {logContext} BelongId={consignItem.BelongId} Error={response.Error} Exception={e}");
                Log.Error(e);
                reply();
                return;
            }

            Console.WriteLine($"[寄售上架][交易服入库成功] {logContext} BelongId={consignItem.BelongId} Error={response.Error}");
            reply();
            await ETTask.CompletedTask;
        }
    }
}
