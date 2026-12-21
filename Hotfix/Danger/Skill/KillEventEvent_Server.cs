using System;
using System.Collections.Generic;

namespace ET
{

    //击杀事件
    [Event]
    public class KillEventEvent_Server : AEvent<EventType.KillEvent>
    {
        private async ETTask OnRemoveUnit(EventType.KillEvent args, long waittime)
        {
            Unit unitDefend = args.UnitDefend;
            // 所有死亡路径都经过这里，包括自爆和击杀者已失效；在等待移除尸体前检查通关。
            if (unitDefend.Type == UnitType.Monster
                && unitDefend.DomainScene().GetComponent<MapComponent>().MapTypeEnum == MapTypeEnum.TeamDungeon)
            {
                unitDefend.DomainScene().GetComponent<TeamDungeonComponent>().OnKillEvent(unitDefend);
            }
            if (unitDefend.Type == UnitType.Monster && args.WaitRevive == 0)
            {
                if (DllHelper.BattleCheck && unitDefend.GetComponent<MonsterBodyComponent>() == null)
                {
                    unitDefend.AddComponent<MonsterBodyComponent>();
                }
                return;
            }
            long instanceId = unitDefend.InstanceId;
            await TimerComponent.Instance.WaitAsync(waittime);
            if (unitDefend.IsDisposed || unitDefend.InstanceId != instanceId)
            {
                return;
            }
            if (unitDefend.Type != UnitType.Player && args.WaitRevive == 0 && DllHelper.BattleCheck)
            {
                unitDefend.GetParent<UnitComponent>().Remove(unitDefend.Id);
            }
        }

        protected override void Run(EventType.KillEvent args)
        {
            Unit defendUnit = args.UnitDefend;
            Unit mainAttack = args.UnitAttack;

            // 先登记玩家死亡，覆盖无击杀者、自身死亡等提前返回路径；战场内部解析宠物/召唤物归属。
            if (defendUnit.DomainScene().GetComponent<MapComponent>().MapTypeEnum == MapTypeEnum.Battle)
            {
                defendUnit.DomainScene().GetComponent<BattleDungeonComponent>().OnKillEvent(defendUnit, mainAttack);
            }

            // 死亡时即登记刷新，放在自爆、无击杀者等分支之前；原地复活的单位不再额外生成。
            if (args.WaitRevive == 0)
            {
                YeWaiRefreshComponentSystem.ScheduleSceneCreatureRefresh(defendUnit);
            }

            bool selfDeath = defendUnit == mainAttack;
            if (selfDeath)
            {
                //自爆怪
                //if (defendUnit.ConfigId != 90000001 && defendUnit.ConfigId != 90000002 
                // && defendUnit.ConfigId != 90000005 && defendUnit.ConfigId != 72009001)
                //{
                //    Log.Warning($"找不到击杀方主人.defendUnit == mainAttack: {defendUnit.ConfigId}");
                //}
                OnRemoveUnit(args, 1).Coroutine();
                return;
            }

            if (mainAttack == null || mainAttack.IsDisposed)
            {
                //Log.Warning($"找不到击杀方主人.mainAttack == null ");
                OnRemoveUnit(args, 1).Coroutine();
                return;
            }
            // 按实际攻击记录和最后击杀者逐人追加公共任务掉落，不受组队全员计数或普通击杀进度人数上限影响。
            if (defendUnit.Type == UnitType.Monster)
            {
                UnitComponent units = defendUnit.GetParent<UnitComponent>();
                List<long> participants = defendUnit.GetComponent<AttackRecordComponent>().GetBeAttackPlayerList();
                long killer = mainAttack.GetMasterId();
                if (killer != 0 && !participants.Contains(killer))
                {
                    participants.Add(killer);
                }
                foreach (long playerId in participants)
                {
                    Unit player = units.Get(playerId);
                    if (player == null || player.IsDisposed || player.Type != UnitType.Player)
                    {
                        continue;
                    }
                    player.GetComponent<TaskComponentServer>().OnTaskMonsterKilled(defendUnit);
                }
            }
            int attackconfid = mainAttack.ConfigId;
            Scene domainScene = defendUnit.DomainScene();
            MapComponent mapComponent = domainScene.GetComponent<MapComponent>();
            int sceneId = mapComponent.SceneId;
            int sceneTypeEnum = mapComponent.MapTypeEnum;
            if (mainAttack.Type != UnitType.Player)
            {
                mainAttack = domainScene.GetComponent<UnitComponent>().Get(mainAttack.GetMasterId());
            }
            if ((mainAttack == null || mainAttack.IsDisposed) && defendUnit.Type == UnitType.Monster
                && defendUnit.ConfigId != 90000001 && defendUnit.ConfigId != 90000002 && defendUnit.ConfigId != 90000005)
            {
                if (sceneTypeEnum == MapTypeEnum.LocalDungeon)
                {
                    //Log.Warning($"找不到击杀方主人.LocalDungeon1： 防： {defendUnit.ConfigId}  攻： {attackconfid} ");
                    mainAttack = domainScene.GetComponent<LocalDungeonComponent>().MainUnit;
                }
                if (sceneTypeEnum == MapTypeEnum.TeamDungeon)
                {
                    //Log.Warning($"找不到击杀方主人.TeamDungeon：   防： {defendUnit.ConfigId}   攻：  {attackconfid}");
                }
            }

            if (mainAttack != null && !mainAttack.IsDisposed)
            {
                // 击杀经验只结算给击杀方玩家（宠物、召唤物沿用主人归属），不参与参战列表分发。
                if (mainAttack.Type == UnitType.Player)
                {
                    mainAttack.GetComponent<RoleInfoComponentServer>().OnKillUnit(defendUnit, sceneTypeEnum, sceneId);
                }

                int realPlayer = 1;
                List<long> allAttackIds = new List<long>();
                UnitComponent unitComponent = domainScene.GetComponent<UnitComponent>();
                if (sceneTypeEnum == MapTypeEnum.TeamDungeon)
                {
                    List<Unit> units = UnitHelper.GetUnitList(domainScene, UnitType.Player);
                    for (int k = 0; k < units.Count; k++)
                    {
                        allAttackIds.Add(units[k].Id);
                    }
                    realPlayer = UnitHelper.GetRealPlayer(domainScene);
                }
                else
                {
                    allAttackIds = defendUnit.GetComponent<AttackRecordComponent>().GetBeAttackPlayerList();
                    bool hasMainAttack = false;
                    for (int k = 0; k < allAttackIds.Count; k++)
                    {
                        if (allAttackIds[k] == mainAttack.Id)
                        {
                            hasMainAttack = true;
                            break;
                        }
                    }
                    if (!hasMainAttack)
                    {
                        allAttackIds.Add(mainAttack.Id);
                    }
                }

                if (allAttackIds.Count >= 50)
                {
                    Console.WriteLine($"allAttackIds.Count : {allAttackIds.Count >= 50}  {TimeInfo.Instance.ToDateTime(TimeHelper.ServerNow()).ToString()}");
                }

                int attackCount = allAttackIds.Count > 20 ? 20 : allAttackIds.Count;
                for (int i = 0; i < attackCount; i++)
                {
                    Unit attackUnit = unitComponent.Get(allAttackIds[i]);
                    if (attackUnit == null || attackUnit.Type != UnitType.Player)
                    {
                        continue;
                    }
                    TaskComponentServer taskComponent = attackUnit.GetComponent<TaskComponentServer>();
                    taskComponent.OnKillUnit(defendUnit, sceneTypeEnum);
                }

                UnitFactory.CreateDropItems(defendUnit, mainAttack, sceneTypeEnum, sceneId, realPlayer);

                if (mainAttack.Type == UnitType.Player && defendUnit.Type == UnitType.Player
                 && SceneConfigHelper.UseSceneConfig(sceneTypeEnum))
                {
                    LDScene ldScene = LDSceneCategory.Instance.Get(sceneId);
                    string attackname = mainAttack.GetComponent<RoleInfoComponentServer>().RoleInfo.Name;
                    string defendname = defendUnit.GetComponent<RoleInfoComponentServer>().RoleInfo.Name;
                    string killtext = $"<color=#B6FF00>{attackname}</color> 在<color=#FFA313>{ldScene.Name}</color> 击败了 <color=#00F6E6>{defendname}</color>";
                    string killtextEn = $"<color=#B6FF00>{attackname}</color> 在<color=#FFA313>{ldScene.Name}</color> Defeated <color=#00F6E6>{defendname}</color>";
                    //ServerMessageHelper.SendBroadMessage(defendUnit.DomainZone(), NoticeType.KillEvent, killtext, killtextEn);
                }
            }

            long waittime = defendUnit.IsChest() ? 1000 : 100;
            if (defendUnit.Type == UnitType.Monster)
            {
                LDMonster ldMonster = LDMonsterCategory.Instance.Get(defendUnit.ConfigId);
            }
            if (defendUnit.Type == UnitType.Pet)
            {
                waittime = 1000;
            }

            switch (sceneTypeEnum)
            {
                case MapTypeEnum.PetTianTi:
                    domainScene.GetComponent<PetTianTiComponent>().OnKillEvent();
                    break;

                case MapTypeEnum.Solo:
                    domainScene.GetComponent<SoloDungeonComponent>().OnKillEvent(mainAttack,defendUnit);
                    break;
                case MapTypeEnum.TowerDungeon:
                    domainScene.GetComponent<TowerComponent>().OnKillEvent(defendUnit);
                    break;
                case MapTypeEnum.LocalDungeon:
                    domainScene.GetComponent<LocalDungeonComponent>().OnKillEvent(defendUnit, mainAttack);
                    break;
                case MapTypeEnum.Union:
                    domainScene.GetParent<UnionSceneComponent>().OnKillEvent(domainScene, defendUnit);
                    break;
                case MapTypeEnum.TrialDungeon:
                    domainScene.GetComponent<TrialDungeonComponent>().OnKillEvent(defendUnit);
                    break;
 
                default:
                    break;
            }

            OnRemoveUnit(args, waittime).Coroutine();
        }
    }
}
