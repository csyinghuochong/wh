
namespace ET
{
    public class StateComponent : Entity, IAwake, ITransfer, IDeserialize
    {
        //当前携带状态标志
        public long CurrentStateType;

        public long RigidityEndTime;

        // 本次硬直对应的实际技能，用于读取 Limit_Move / Limit_Rotate。
        public int RigiditySkillId;

        // 尚未出手的吟唱技能；用于放行本次读条完成，打断时清除其硬直。
        public int SingingSkillId;
    }

}
