using System;
using MongoDB.Bson.Serialization.Attributes;
using UnityEngine;

namespace ET
{
    public sealed class Unit: Entity, IAwake<int>, IAddComponent, IGetComponent
    {
        public int ConfigId; //配置表id

        [BsonIgnore]
        public int Type;

        public int AI;


        public int SceneType;

        public long MasterId;

        private Vector3 position; //坐标

        public Vector3 Position
        {
            get => this.position;
            set
            {
                EventType.ChangePosition args = EventType.ChangePosition.Instance;
                Unit previousUnit = args.Unit;
                Vector3 previousOldPos = args.OldPos.Value;
                args.OldPos.Value = this.position;
                this.position = value;
                args.Unit = this;
                // 同步回调可能再次改坐标；内层派发结束后恢复外层数据，避免 AOI 读到被清空的 Unit。
                try
                {
                    Game.EventSystem.PublishClass(args);
                }
                finally
                {
                    args.Unit = previousUnit;
                    args.OldPos.Value = previousOldPos;
                }
            }
        }

        [BsonIgnore]
        public Vector3 Forward
        {
            get => this.Rotation * Vector3.forward;
            set => this.Rotation = Quaternion.LookRotation(value, Vector3.up);
        }

        private Quaternion rotation;
        public Quaternion Rotation
        {
            get => this.rotation;
            set
            {
                this.rotation = value;
                EventType.ChangeRotation.Instance.Unit = this;
                Game.EventSystem.PublishClass(EventType.ChangeRotation.Instance);
            }
        }
    }
}
