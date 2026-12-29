using System;

namespace ET
{
    [ActorMessageHandler]
    public class C2M_HomeWarehouseInfoHandler : AMActorLocationRpcHandler<Unit, C2M_HomeWarehouseInfoRequest, M2C_HomeWarehouseInfoResponse>
    {
        /// <summary>通过当前角色归属服 Home 查询本人独立仓库，客户端不能指定其他角色。</summary>
        protected override async ETTask Run(Unit unit, C2M_HomeWarehouseInfoRequest request, M2C_HomeWarehouseInfoResponse response, Action reply)
        {
            Home2M_WarehouseResponse inner = await HomeWarehouseMapHelper.Call(unit,
                    new M2Home_WarehouseRequest { OperateType = HomeWarehouseOperation.Info });
            response.Error = inner.Error;
            response.Message = inner.Message;
            response.WarehouseList = inner.WarehouseList;
            response.WarehouseGold = inner.WarehouseGold;
            response.WarehouseAddedCellNum = inner.WarehouseAddedCellNum;
            reply();
        }
    }
}
