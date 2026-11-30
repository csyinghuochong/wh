using System;

namespace ET
{
    public class G2D_SaveUnitHandler : AMActorRpcHandler<Scene, M2D_SaveUnit,D2M_SaveUnit>
    {
        protected override async ETTask Run(Scene scene, M2D_SaveUnit request, D2M_SaveUnit response, Action reply)
        {
            try
            {
                using (await CoroutineLockComponent.Instance.Wait(CoroutineLockType.DBCache, request.UnitId))
                {
                    await UpdateUnitCacheAsync(scene, request, response);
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


        private async ETTask UpdateUnitCacheAsync(Scene scene, M2D_SaveUnit request, D2M_SaveUnit response)
        {
            if (request.UnitId <= 0 || request.EntityTypes.Count != request.EntityBytes.Count)
            {
                throw new ArgumentException($"玩家存档参数错误：UnitId={request.UnitId}");
            }

            DBCacheComponent unitCacheComponent = scene.Domain.GetComponent<DBCacheComponent>();
            using (ListComponent<Entity> entityList = ListComponent<Entity>.Create())
            {
                bool cached = false;
                try
                {
                    for (int index = 0; index < request.EntityTypes.Count; ++index)
                    {
                        Type type = Game.EventSystem.GetType(request.EntityTypes[index]);
                        Entity entity = (Entity)MongoHelper.FromBson(type, request.EntityBytes[index]);
                        entityList.Add(entity);
                        if (entity == null || entity.Id != request.UnitId)
                        {
                            throw new ArgumentException($"玩家存档组件归属错误：UnitId={request.UnitId}");
                        }
                    }
                    await unitCacheComponent.AddOrUpdate(request.UnitId, entityList);
                    cached = true;
                }
                finally
                {
                    // 失败时缓存仍持有旧实体，释放本次未交给缓存管理的反序列化实体。
                    if (!cached)
                    {
                        foreach (Entity entity in entityList)
                        {
                            if (entity != null)
                            {
                                entity.Dispose();
                            }
                        }
                    }
                }
            }

        }

    }
}
