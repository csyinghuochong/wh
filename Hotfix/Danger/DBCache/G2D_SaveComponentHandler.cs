using System;

namespace ET
{
    public class G2D_SaveComponentHandler : AMActorRpcHandler<Scene, M2D_SaveComponent,D2M_SaveComponent>
    {
        protected override async ETTask Run(Scene scene, M2D_SaveComponent request, D2M_SaveComponent response, Action reply)
        {
            try
            {
                // 保存、读取和删除按玩家串行；落库完成后才回包。
                using (await CoroutineLockComponent.Instance.Wait(CoroutineLockType.DBCache, request.UnitId))
                {
                    DBCacheComponent db = scene.Domain.GetComponent<DBCacheComponent>();
                    await db.AddOrUpdate(request.UnitId, MongoHelper.Deserialize<Entity>(request.EntityByte));
                    reply();
                }
            }
            catch (Exception e)
            {
                response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Operation_Fail);
                response.Message = e.ToString();
                reply();
            }
        }
    }
}
