namespace ET
{
    /// <summary>玩家战斗状态生命周期；脱战期限保存在 NumericType.PlayerBattleEndTime，随数值组件传送并同步给客户端。</summary>
    public class PlayerBattleComponent : Entity, IAwake, IDestroy
    {
        public long Timer;
    }
}
