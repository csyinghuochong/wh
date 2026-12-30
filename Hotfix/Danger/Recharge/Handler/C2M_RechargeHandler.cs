using System;

namespace ET
{

    [ActorMessageHandler]
    public class C2M_RechargeHandler : AMActorLocationRpcHandler<Unit, C2M_RechargeRequest, M2C_RechargeResponse>
    {
        protected override async ETTask Run(Unit unit, C2M_RechargeRequest request, M2C_RechargeResponse response, Action reply)
        {
            // 非 Beta 在请求入口关闭支付，不进入旧测试充值或第三方下单流程。
            if (CommonConfig.GetVersionMode() != VersionMode.Beta)
            {
                response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Operation_Fail);
                reply();
                return;
            }

            using (await CoroutineLockComponent.Instance.Wait(CoroutineLockType.Recharge, unit.Id))
            {
                long dbCacheId = DBHelper.GetRealmCenter();

                if (!LDPayCategory.Instance.Contain(request.PayID))
                {
                    reply();
                    return;
                }

                if (ServerHelper.IsBanHaoZone(UnitZoneHelper.GetHomeZone(unit)))
                {
                    LogHelper.LogWarning($"充值[版号服]SendDiamondToUnit: {unit.Id}");
                    Console.WriteLine($"充值[版号服]SendDiamondToUnit: {unit.Id}");
                    RechargeHelp.SendDiamondToUnit(unit, request.PayID, request.RechargeBizType, string.Empty);
                    reply();
                    return;
                }

                if (CommonHelper.IsInnerNet())
                {
                    RechargeHelp.SendDiamondToUnit(unit, request.PayID, request.RechargeBizType, string.Empty);
                    reply();
                    return;
                }

             
                string serverName = ServerHelper.GetGetServerItem(false, UnitZoneHelper.GetHomeZone(unit)).ServerName;
                RoleInfoComponentServer roleInfoComponentServer = unit.GetComponent<RoleInfoComponentServer>();
                string userName = roleInfoComponentServer.RoleInfo.Name;

                if (request.PayWay == PayWayEnum.IOSPay)
                {
                    ///IOS仅用来打印日志
                    Log.Warning($"支付订单[IOS]拉起: 服务器:{serverName} 玩家:{userName}  充值金额:{request.PayID}");
                    Log.Console($"支付订单[IOS]拉起: 服务器:{serverName} 玩家:{userName}  充值金额:{request.PayID}  时间:{TimeHelper.DateTimeNow().ToString()}");
                    reply();
                    return;
                }
                
                if (request.PayWay == PayWayEnum.Google)
                {
                    Log.Warning($"支付订单[Google]拉起: 服务器:{serverName} 玩家:{userName}  充值金额:{request.PayID}");
                    Log.Console($"支付订单[Google]拉起: 服务器:{serverName} 玩家:{userName}  充值金额:{request.PayID}  时间:{TimeHelper.DateTimeNow().ToString()}");
                    reply();
                    return;
                }

                if (request.PayWay == PayWayEnum.WeiXinPay)
                {
                    Log.Warning($"支付订单[微信支付]拉起:服务器:{serverName} 玩家:{userName}   充值金额:{request.PayID}");
                    Log.Console($"支付订单[微信支付]拉起:服务器:{serverName} 玩家:{userName}   充值金额:{request.PayID}  时间:{TimeHelper.DateTimeNow().ToString()}");
                }

                if (request.PayWay == PayWayEnum.AliPay)
                {
                    Log.Warning($"支付订单[支付宝]拉起: 服务器:{serverName} 玩家:{userName}   充值金额:{request.PayID}");
                    Log.Console($"支付订单[支付宝]拉起: 服务器:{serverName} 玩家:{userName}   充值金额:{request.PayID}  时间:{TimeHelper.DateTimeNow().ToString()}");
                }

                if (request.PayWay == PayWayEnum.TikTok)
                {
                    Log.Warning($"支付订单[TikTok]拉起: 服务器:{serverName} 玩家:{userName}   充值金额:{request.PayID}");
                    Log.Console($"支付订单[TikTok]拉起: 服务器:{serverName} 玩家:{userName}   充值金额:{request.PayID}  时间:{TimeHelper.DateTimeNow().ToString()}");
                }

                if (request.PayWay == PayWayEnum.QuDaoPay)
                {
                    Log.Warning($"支付订单[QuDaoPay]拉起: 服务器:{serverName} 玩家:{userName}   充值金额:{request.PayID}");
                    Log.Console($"支付订单[QuDaoPay]拉起: 服务器:{serverName} 玩家:{userName}   充值金额:{request.PayID}  时间:{TimeHelper.DateTimeNow().ToString()}");
                }

                long rechareId = DBHelper.GetRechargeCenter();
              
                R2M_RechargeResponse r2M_RechargeResponse = (R2M_RechargeResponse)await ActorMessageSenderComponent.Instance.Call(rechareId, new M2R_RechargeRequest()
                {
                    Zone = UnitZoneHelper.GetHomeZone(unit),
                    PayType = request.PayWay,
                    UnitId = unit.Id,
                    UnitName = userName,
                    RechargeNumber = request.PayID,
                    Account = roleInfoComponentServer.Account,
                    payMessage = request.RiskControlInfo,
                    ClientIp = roleInfoComponentServer.RemoteAddress,
                    RechargeType = request.RechargeBizType,    
                });

                response.Message = r2M_RechargeResponse.Message;
            }
            reply();
            await ETTask.CompletedTask;
        }
    }
}
