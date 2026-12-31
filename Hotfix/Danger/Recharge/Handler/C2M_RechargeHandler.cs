using System;

namespace ET
{

    [ActorMessageHandler]
    public class C2M_RechargeHandler : AMActorLocationRpcHandler<Unit, C2M_RechargeRequest, M2C_RechargeResponse>
    {
        /// <summary>仅 Beta 外网进入原支付流程；其他环境直接发放配置奖励，均先校验商品并在角色充值锁内处理。</summary>
        protected override async ETTask Run(Unit unit, C2M_RechargeRequest request, M2C_RechargeResponse response, Action reply)
        {
            VersionMode versionMode = ServerEnvironmentHelper.GetVersionMode();
            using (await CoroutineLockComponent.Instance.Wait(CoroutineLockType.Recharge, unit.Id))
            {
                if (!LDPayCategory.Instance.Contain(request.PayID))
                {
                    response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Invalid_Data);
                    reply();
                    return;
                }

                // 测试直发仍走原充值奖励、首充、VIP 和存档逻辑，不创建第三方支付订单。
                if (versionMode != VersionMode.Beta || ServerEnvironmentHelper.IsInnerNet())
                {
                    Log.Warning($"充值直发: VersionMode={versionMode} UnitId={unit.Id} PayID={request.PayID} BizType={request.RechargeBizType}");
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
