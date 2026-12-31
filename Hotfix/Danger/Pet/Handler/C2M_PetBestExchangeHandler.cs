using System;
using System.Collections.Generic;

namespace ET
{
    /// <summary>
    /// 神兽兑换。消耗读 GlobalValue.Global_Pet_Best_Exchange，成功后向本服系统频道广播。
    /// </summary>
    [ActorMessageHandler]
    public class C2M_PetBestExchangeHandler : AMActorLocationRpcHandler<Unit, C2M_PetBestExchangeRequest, M2C_PetBestExchangeResponse>
    {
        protected override async ETTask Run(Unit unit, C2M_PetBestExchangeRequest request, M2C_PetBestExchangeResponse response, Action reply)
        {
            List<int> shenshouIds = PetHelper.GetAllShenShou();
            if (shenshouIds.Count == 0)
            {
                response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Operation_Fail);
                reply();
                return;
            }

            // 扣除消耗前准备文案；三个参数依次为玩家名、兑换功能名称和本次神兽名称。
            int petConfigId = shenshouIds[RandomHelper.RandomNumber(0, shenshouIds.Count)];
            string playerName = unit.GetComponent<RoleInfoComponentServer>().RoleInfo.Name;
            VersionMode version = ServerEnvironmentHelper.GetVersionMode();
            string chatMsg = string.Format(LDWord_SystemCategory.Instance.Get(1).CN, playerName,
                    WordHelper.GetShowText(LDBelongCategory.Instance.Get(BelongReddot.Belong_20101).Name, version),
                    WordHelper.GetShowText(LDPetCategory.Instance.Get(petConfigId).Name, version));

            List<RewardItem> costs = ItemNewHelper.GetRewardItems(
                    LDGlobalValueCategory.Instance.GetByKey(GlobalValueKey.Global_Pet_Best_Exchange).Value);
            BagComponentServer bag = unit.GetComponent<BagComponentServer>();
            Dictionary<int, List<RewardItem>> locCosts = costs.GroupCostByLoc();
            if (!bag.CanCostByLoc(locCosts) || !bag.CostByLoc(locCosts, ItemGetWay.CostItem))
            {
                response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_NoItem);
                reply();
                return;
            }

            response.PetInfo = unit.GetComponent<PetComponentServer>().OnAddPet(ItemGetWay.DuiHuan, petConfigId);
            // 宠物成功入包后，沿用聊天服广播入口推送给本服所有在线玩家。
            MessageHelper.SendActor(DBHelper.GetChatServerId(unit), new T2Chat_WorldChatMessage()
            {
                ChatInfo = new ChatInfo()
                {
                    ChannelId = ChannelEnum.System,
                    UserId = unit.Id,
                    PlayerName = playerName,
                    ChatMsg = chatMsg,
                    Time = TimeHelper.ServerNow(),
                }
            });
            reply();
            await ETTask.CompletedTask;
        }
    }
}
