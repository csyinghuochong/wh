using System;

namespace ET
{
    /// <summary>以当前登录 Unit.Id 查询本人历史；客户端不能传入或替换记录所属角色。</summary>
    [ActorMessageHandler]
    public class C2M_ConsignRecordListHandler : AMActorLocationRpcHandler<Unit, C2M_ConsignRecordListRequest, M2C_ConsignRecordListResponse>
    {
        protected override async ETTask Run(Unit unit, C2M_ConsignRecordListRequest request, M2C_ConsignRecordListResponse response, Action reply)
        {
            Consign2M_RecordListResponse records = (Consign2M_RecordListResponse)await MessageHelper.CallActor(DBHelper.GetPaiMaiServerId(unit),
                    new M2Consign_RecordListRequest { UserId = unit.Id });
            response.Error = records.Error;
            if (records.Error == ErrorCode.ERR_Success)
            {
                response.PurchaseRecords = records.PurchaseRecords;
                response.SellRecords = records.SellRecords;
            }

            reply();
        }
    }
}
