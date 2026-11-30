using System;

namespace ET
{
    public class G2D_GetComponentHandler : AMActorRpcHandler<Scene, G2D_GetComponent,D2G_GetComponent>
    {
        protected override async ETTask Run(Scene scene, G2D_GetComponent request, D2G_GetComponent response, Action reply)
        {
            try
            {
                using (await CoroutineLockComponent.Instance.Wait(CoroutineLockType.DBCache, request.UnitId))
                {
                    DBCacheComponent db = scene.Domain.GetComponent<DBCacheComponent>();
                    Entity entity = await db.Get(request.UnitId, request.Component);
                    response.Component = entity;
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
