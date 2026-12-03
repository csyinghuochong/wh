using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ET
{

    [ActorMessageHandler]
    public class C2M_SerialReardHandler : AMActorLocationRpcHandler<Unit, C2M_SerialReardRequest, M2C_SerialReardResponse>
    {
        protected override async ETTask Run(Unit unit, C2M_SerialReardRequest request, M2C_SerialReardResponse response, Action reply)
        {
            BagComponentServer bag = unit.GetComponent<BagComponentServer>();
            RoleInfoComponentServer roleInfo = unit.GetComponent<RoleInfoComponentServer>();

            string reward = $"3~4000~10~{ItemTradeStatus.Tradable}|3~4401~10~{ItemTradeStatus.Tradable}|3~4501~10~{ItemTradeStatus.Tradable}|3~4530~10~{ItemTradeStatus.Tradable}";
            List<RewardItem> rewardItems = ItemNewHelper.GetRewardItems(reward);

            if (!bag.CanAddItemData(rewardItems))
            {
                response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Bag_Full);
                reply();
                return;
            }
          
            using (await CoroutineLockComponent.Instance.Wait(CoroutineLockType.Received, unit.Id))
            {
                if (!CommonHelper.IsInnerNet())
                {
                    long centerid = DBHelper.GetRealmCenter();
                    M2R_SerialQueryRequest queryRequest = new M2R_SerialQueryRequest() { SerialNumber = request.SerialNumber };
                    R2M_SerialQueryResponse queryResponse = (R2M_SerialQueryResponse)await ActorMessageSenderComponent.Instance.Call
                              (centerid, queryRequest);

                    if (queryResponse.Error != ErrorCode.ERR_Success)
                    {
                        response.Error = queryResponse.Error;
                        reply();
                        return;
                    }

                    int serialIndex = queryResponse.SerialIndex;
                    if (serialIndex < 0)
                    {
                        response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Operation_Fail);
                        reply();
                        return;
                    }
                    if (queryResponse.IsRewarded == 1)
                    {
                        response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Operation_Fail);
                        reply();
                        return;
                    }

                    // SerialRewards 已从 RoleInfo 移除，重复领取由中心服 IsRewarded 校验

                    M2R_SerialReardRequest m2Center_Serial = new M2R_SerialReardRequest() { SerialNumber = request.SerialNumber };
                    R2M_SerialReardResponse m2m_TrasferUnitResponse = (R2M_SerialReardResponse)await ActorMessageSenderComponent.Instance.Call
                              (centerid, m2Center_Serial);

                    if (m2m_TrasferUnitResponse.Error != ErrorCode.ERR_Success)
                    {
                        response.Error = m2m_TrasferUnitResponse.Error;
                        reply();
                        return;
                    }
                }

               
                bag.OnAddItemData(reward, $"{ItemGetWay.Serial}_{TimeHelper.ServerNow()}");
                //numericComponent.ApplyChange(null, NumericType.SerialNumber, 1, 0);
                response.ReardList.AddRange(rewardItems);
            }

            reply();
            await ETTask.CompletedTask;
        }
    }
}
