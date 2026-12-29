using System;

namespace ET
{
    [ActorMessageHandler]
    public class Consign2Home_WarehouseIncomeHandler : AMActorRpcHandler<Scene, Consign2Home_WarehouseIncomeRequest, Home2Consign_WarehouseIncomeResponse>
    {
        /// <summary>成交收入直接写卖家独立仓库；余额与成交 Id 一起落库，重投只确认已入账。</summary>
        protected override async ETTask Run(Scene scene, Consign2Home_WarehouseIncomeRequest request, Home2Consign_WarehouseIncomeResponse response, Action reply)
        {
            if (request.UnitId <= 0 || request.TradeId <= 0 || request.Gold <= 0
                    || UnitZoneHelper.GetHomeZone(request.UnitId) != scene.DomainZone())
            {
                response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Invalid_Data);
                reply();
                return;
            }

            using (await CoroutineLockComponent.Instance.Wait(CoroutineLockType.Home, request.UnitId))
            {
                DBHomeWarehouse warehouse = await DBHelper.GetComponent<DBHomeWarehouse>(scene.DomainZone(), request.UnitId)
                        ?? new DBHomeWarehouse { Id = request.UnitId };
                response.Error = HomeWarehouseHelper.CreditIncome(warehouse, request.TradeId, request.Gold, out bool changed);
                if (changed)
                {
                    await DBHelper.SaveComponent(scene.DomainZone(), request.UnitId, warehouse);
                }
                reply();
            }
        }
    }
}
