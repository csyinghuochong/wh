using System;

namespace ET
{
    /// <summary>接收角色逻辑服确认的成交快照，校验后保存；历史查询及裁剪在 Helper 内按玩家串行执行。</summary>
    [ActorMessageHandler]
    public class M2Consign_RecordAddHandler : AMActorRpcHandler<Scene, M2Consign_RecordAddRequest, Consign2M_RecordAddResponse>
    {
        protected override async ETTask Run(Scene scene, M2Consign_RecordAddRequest request, Consign2M_RecordAddResponse response, Action reply)
        {
            ConsignSceneComponent consign = scene.GetComponent<ConsignSceneComponent>();
            ConsignRecordInfo record = request.Record;
            response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Invalid_Data);
            if (!consign.Initialized || record == null || record.Id <= 0 || record.DealTime <= 0)
            {
                reply();
                return;
            }

            // 只允许本次交易的参与者提交，不接受自购或替其他玩家写入历史。
            if (record.BuyerUserId <= 0 || record.SellerUserId <= 0 || record.BuyerUserId == record.SellerUserId
                || (request.UserId != record.BuyerUserId && request.UserId != record.SellerUserId))
            {
                reply();
                return;
            }

            // 物品合法性已在成交入口校验；历史入口只检查快照必需字段和实际数量。
            if (record.BagInfo == null || record.BagInfo.ItemID <= 0 || record.BagInfo.ItemNum <= 0
                || (record.BagInfo.ItemType != ItemBigType.Type_Item && record.BagInfo.ItemType != ItemBigType.Type_Equip))
            {
                reply();
                return;
            }

            if (record.PurchaseGold < 0 || record.SellGold < 0 || record.SellGold > record.PurchaseGold)
            {
                reply();
                return;
            }

            await ConsignRecordHelper.SaveRecord(consign, record);
            response.Error = ErrorCode.ERR_Success;
            reply();
        }
    }

    /// <summary>按角色逻辑服提供的本人 ID 查询两侧历史，每侧查询完成即释放该玩家的锁。</summary>
    [ActorMessageHandler]
    public class M2Consign_RecordListHandler : AMActorRpcHandler<Scene, M2Consign_RecordListRequest, Consign2M_RecordListResponse>
    {
        protected override async ETTask Run(Scene scene, M2Consign_RecordListRequest request, Consign2M_RecordListResponse response, Action reply)
        {
            ConsignSceneComponent consign = scene.GetComponent<ConsignSceneComponent>();
            if (!consign.Initialized || request.UserId <= 0)
            {
                response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Invalid_Data);
                reply();
                return;
            }

            response.PurchaseRecords = await ConsignRecordHelper.GetRecords(consign, request.UserId, true, ConsignRecordHelper.GetRecordLimit(true));
            response.SellRecords = await ConsignRecordHelper.GetRecords(consign, request.UserId, false, ConsignRecordHelper.GetRecordLimit(false));
            reply();
        }
    }
}
