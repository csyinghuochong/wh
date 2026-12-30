using System;
using System.Collections.Generic;
using System.Globalization;

namespace ET
{
    public partial class StartZoneConfigCategory
    {

        private List<ServerItem> _serverItems = new List<ServerItem>();
        public List<ServerItem> ServerItems => _serverItems;

        /// <summary>战区共享 Zone → 成员游戏服 Zone 列表（不含共享区自身）</summary>
        public MultiMap<int, int> WarZoneMembers = new MultiMap<int, int>();

        /// <summary>已配置的战区共享 ZoneId 集合（如 2001、2002）</summary>
        public HashSet<int> WarShareZones = new HashSet<int>();

        /// <summary>旧游戏服 Id → PhysicZone。只含已经合走的服。</summary>
        public Dictionary<int, int> ZoneMergeMap = new Dictionary<int, int>();
        
        
        public ServerItem FindServerItem(int zone)
        {
            for (int i = 0; i < this._serverItems.Count; i++)
            {
                ServerItem item = this._serverItems[i];
                if (item.ServerId == zone)
                {
                    return item;
                }
            }

            return null;
        }

        public ServerItem GetServerItem(int id, string ip, string name, long openTime, int show)
        {
            ServerItem serverItem = new ServerItem();
            serverItem.ServerId = id;
            serverItem.ServerIp = ip;
            serverItem.ServerName = name;
            serverItem.ServerOpenTime = openTime;
            serverItem.New = 0;
            serverItem.Show = show;
            return serverItem;
        }

        /// <summary>游戏服 Zone → 战区共享 Zone；0 表示不入战区</summary>
        public int GetWarZone(int zone)
        {
            if (!this.Contain(zone))
            {
                return 0;
            }
            return this.Get(zone).WarZone;
        }

        /// <summary>是否为战区共享区（Id == WarZone 且 WarZone != 0）</summary>
        public bool IsWarShareZone(int zone)
        {
            if (!this.Contain(zone))
            {
                return false;
            }
            StartZoneConfig config = this.Get(zone);
            return config.WarZone != 0 && config.Id == config.WarZone;
        }

        /// <summary>同战区成员游戏服（不含共享区）</summary>
        public List<int> GetWarZoneMembers(int warZone)
        {
            return this.WarZoneMembers[warZone];
        }

        /// <summary>两 Zone 是否同属一个战区（均入战区且 WarZone 相同）</summary>
        public bool IsSameWarZone(int zoneA, int zoneB)
        {
            int warZone = this.GetWarZone(zoneA);
            return warZone != 0 && warZone == this.GetWarZone(zoneB);
        }
        
        public const long DefaultServerOpenTime = 1786791600000;

        public override void AfterEndInit()
        {
            this.WarZoneMembers = new MultiMap<int, int>();
            this.WarShareZones.Clear();

            foreach (StartZoneConfig config in this.GetAll().Values)
            {
                if (config.WarZone == 0)
                {
                    continue;
                }

                if (config.Id == config.WarZone)
                {
                    this.WarShareZones.Add(config.Id);
                    continue;
                }

                this.WarZoneMembers.Add(config.WarZone, config.Id);
            }

            this.RebuildServerItems();
            this.BuildZoneMergeMap();
            StartSceneConfigCategory.Instance?.EnsureGameZonesExpanded();
        }

        /// <summary>PhysicZone 不等于自身的游戏服，记入旧服到新服的表。</summary>
        public void BuildZoneMergeMap()
        {
            this.ZoneMergeMap.Clear();
            foreach (StartZoneConfig config in this.GetAll().Values)
            {
                if (config.Id <= 0 || config.Id >= StartSceneConfigCategory.GameZoneIdMax)
                {
                    continue;
                }

                if (config.PhysicZone <= 0 || config.PhysicZone == config.Id)
                {
                    continue;
                }

                this.ZoneMergeMap.Add(config.Id, config.PhysicZone);
            }
        }

        /// <summary>场景配置初始化及动态扩区后，从实际 Gate 配置重建列表地址，避免端口和 IP 与启动表脱节。</summary>
        public void RebuildServerItems()
        {
            _serverItems.Clear();

            StartSceneConfigCategory scenes = StartSceneConfigCategory.Instance;
            if (scenes == null)
            {
                return;
            }

            Dictionary<int, StartSceneConfig> gates = new Dictionary<int, StartSceneConfig>();
            foreach (StartSceneConfig scene in scenes.GetAll().Values)
            {
                if (scene.Type != SceneType.Gate)
                {
                    continue;
                }

                if (!gates.TryGetValue(scene.Zone, out StartSceneConfig gate) || scene.Id < gate.Id)
                {
                    gates[scene.Zone] = scene;
                }
            }

            List<StartZoneConfig> gameZones = new List<StartZoneConfig>();
            foreach (StartZoneConfig config in this.GetAll().Values)
            {
                if (config.Id <= 0 || config.Id >= StartSceneConfigCategory.GameZoneIdMax)
                {
                    continue;
                }

                gameZones.Add(config);
            }

            gameZones.Sort((a, b) => a.Id.CompareTo(b.Id));
            for (int i = 0; i < gameZones.Count; i++)
            {
                StartZoneConfig config = gameZones[i];
                if (!gates.TryGetValue(config.Id, out StartSceneConfig gate))
                {
                    continue;
                }

                _serverItems.Add(GetServerItem(config.Id, gate.OuterIPPort.ToString(), GetZoneDisplayName(config), ToOpenTimeStamp(config.OpenTime), 1));
            }
        }

        static long ToOpenTimeStamp(string openTime)
        {
            if (string.IsNullOrEmpty(openTime))
            {
                return DefaultServerOpenTime;
            }

            DateTime dateTime = DateTime.ParseExact(openTime, "yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
            return TimeInfo.Instance.Transition(dateTime);
        }

        static string GetZoneDisplayName(StartZoneConfig config)
        {
            if (string.IsNullOrEmpty(config.Name))
            {
                return config.Id.ToString();
            }

            return config.Name;
        }
    }
}
