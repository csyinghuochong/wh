using System;

namespace ET
{

    [ActorMessageHandler]
    public class C2F_WatchPlayerHandler : AMActorRpcHandler<Scene, C2F_WatchPlayerRequest, F2C_WatchPlayerResponse>
    {
        /// <summary>查看存档资料；机器人等目标缺少资料时返回空结果，客户端静默结束查看，不补建存档。</summary>
        protected override async ETTask Run(Scene scene, C2F_WatchPlayerRequest request, F2C_WatchPlayerResponse response, Action reply)
        {
            int homeZone = FriendHelper.PrepareHomeZone(request.UserId);
            if (homeZone == 0)
            {
                response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Operation_Fail);
                reply();
                return;
            }

            RoleInfoComponentServer userinfo = await DBHelper.GetComponent<RoleInfoComponentServer>(homeZone, request.UserId);
            if (userinfo == null)
            {
                reply();
                return;
            }

            RoleInfo roleInfo = userinfo.RoleInfo;
            //根据类型返回不同的值
            switch (request.WatchType) 
            {
                //全部
                case 0:
                    BagComponentServer bagComponentsServer = await DBHelper.GetComponent<BagComponentServer>(homeZone, request.UserId);

                    if (bagComponentsServer == null)
                    {
                        reply();
                        return;
                    }

                    NumericComponent numericComponent = await DBHelper.GetComponent<NumericComponent>(homeZone, request.UserId);
                    if (numericComponent == null)
                    {
                        reply();
                        return;
                    }

                    // 全部资料齐全后再填充，空结果不会携带可误用于创建预览的职业信息。
                    response.Lv = roleInfo.Lv;
                    response.Name = roleInfo.Name;
                    response.Occ = roleInfo.Occ;
                    response.RoleHeadId = roleInfo.RoleHeadId;
                    response.RoleHeadFrame = roleInfo.RoleHeadFrame;
                    response.UnionName = string.IsNullOrWhiteSpace(roleInfo.UnionName) ? string.Empty : roleInfo.UnionName;
                    response.Sex = roleInfo.Sex;
                    response.FashionIds = bagComponentsServer.FashionEquipList;
                    response.MainHandId = bagComponentsServer.GetWuqiItemId();
                    response.OffHandId = bagComponentsServer.GetFuShouItemId();
                    response.TeamId = numericComponent.GetAsLong(NumericType.TeamId);
                    break;
                //只返回名字
                case 1:
                    response.Name = roleInfo.Name;
                    break;
                default:
                    break;
            }
            reply();
        }
    }
}
