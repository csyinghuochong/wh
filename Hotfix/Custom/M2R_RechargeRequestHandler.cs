using MongoDB.Driver.Linq;
using System;

namespace ET
{
    [ActorMessageHandler]
    public class M2R_RechargeRequestHandler : AMActorRpcHandler<Scene, M2R_RechargeRequest, R2M_RechargeResponse>
    {
        protected override async ETTask Run(Scene scene, M2R_RechargeRequest request, R2M_RechargeResponse response, Action reply)
        {
            // 非 Beta 环境不提供支付，先回包再退出，避免访问未初始化的支付组件。
            if (ServerEnvironmentHelper.GetVersionMode() != VersionMode.Beta)
            {
                response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Operation_Fail);
                reply();
                return;
            }

            switch (request.PayType)
            {
                case PayWayEnum.WeiXinPay:
                    response.Message = await scene.GetComponent<ReChargeWXComponent>().WeChatPay(request);
                    break;
                case PayWayEnum.AliPay:
                    response.Message =  scene.GetComponent<ReChargeAliComponent>().AliPay(request);
                    break;
                case PayWayEnum.QuDaoPay:
                    response.Message = scene.GetComponent<ReChargeQDComponent>().QudaoPay(request);
                    break;
                case PayWayEnum.IOSPay:
                    response.Error = await scene.GetComponent<ReChargeIOSComponent>().OnIOSPayVerify(request);
                    break;
                case PayWayEnum.Google:
                    Console.WriteLine($"C2R_GooglePayVerifyRequest C2R_GooglePayVerifyRequest yyy {TimeInfo.Instance.ToDateTime(TimeHelper.ServerNow())}");

                    response.Error = await scene.GetComponent<ReChargeGoogleComponent>().OnGooglePayVerify2(request);
                    break;
                case PayWayEnum.TikTok:
                    response.Message = await scene.GetComponent<ReChargeTikTokComponent>().TikTokPay(request);
                    break;
            }

            reply();
            await ETTask.CompletedTask;
        }
    }
}
