using System;

namespace ET
{
    public class M2D_DeleteUnitHandler : AMActorRpcHandler<Scene, M2D_DeleteUnit, D2M_DeleteUnit>
    {
        protected override async ETTask Run(Scene scene, M2D_DeleteUnit request, D2M_DeleteUnit response, Action reply)
        {
            // 等待该玩家正在执行的读写完成，避免释放仍在落库或回包的缓存实体。
            using (await CoroutineLockComponent.Instance.Wait(CoroutineLockType.DBCache, request.UnitId))
            {
                DBCacheComponent unitCacheComponent = scene.GetComponent<DBCacheComponent>();
                unitCacheComponent.Delete(request.UnitId);
                reply();
            }
        }
    }
}
