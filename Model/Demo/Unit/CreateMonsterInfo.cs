namespace ET
{
    /// <summary>服务端创建怪物的参数，由 UnitFactory.CreateMonster 及其调用方使用。</summary>
    public struct CreateMonsterInfo
    {
        public int SkillId;             //魔能房间台子技能
        public int PlayerLevel;
        public string AttributeParams;
        public int Camp;                //阵营
        public long MasterID;
        public int Rotation;            //朝向
        public long BornTime;           //出生的时间(毫秒)
        public long UnitId;
        public int AI;
        public int SkinId;
        public int SceneCreateId;
    }
}
