using System;

namespace ET
{
    [ActorMessageHandler]
    public class C2M_BattlePlayersHandler : AMActorLocationRpcHandler<Unit, C2M_BattlePlayersRequest, M2C_BattlePlayersResponse>
    {
        protected override async ETTask Run(Unit unit, C2M_BattlePlayersRequest request, M2C_BattlePlayersResponse response, Action reply)
        {
            Scene scene = unit.DomainScene();
            if (unit.Type != UnitType.Player || !BattleHelper.IsBattleScene(scene.GetComponent<MapComponent>()))
            {
                response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Operation_Fail);
                reply();
                return;
            }

            BattleDungeonComponent battle = scene.GetComponent<BattleDungeonComponent>();
            if (!battle.Players.ContainsKey(unit.Id))
            {
                response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Operation_Fail);
                reply();
                return;
            }

            foreach (Unit player in UnitHelper.GetUnitList(scene, UnitType.Player))
            {
                // 传送提交后才登记参战，忽略仍在接收数据、尚未正式落地的单位。
                if (!battle.Players.ContainsKey(player.Id))
                {
                    continue;
                }
                battle.RegisterPlayer(player);
            }
            response.Players.AddRange(battle.Players.Values);
            reply();
            await ETTask.CompletedTask;
        }
    }
}
