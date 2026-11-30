using System;
using System.Collections.Generic;

namespace ET
{
    public class DBCacheComponentAwakeSystem : AwakeSystem<DBCacheComponent>
    {
        public override void Awake(DBCacheComponent self)
        {
            self.UnitCacheKeyList.Clear();
            foreach (Type type in Game.EventSystem.GetTypes().Values)
            {
                if (type != typeof(IUnitCache) && typeof(IUnitCache).IsAssignableFrom(type))
                {
                    self.UnitCacheKeyList.Add(type.Name);
                }
            }

            foreach (string key in self.UnitCacheKeyList)
            {
                UnitCache unitCache = self.AddChild<UnitCache>();
                unitCache.key = key;
                self.UnitCaches.Add(key, unitCache);
            }
        }
    }

    public static class DBCacheComponentSystem
    {
        public static async ETTask<Entity> Get(this DBCacheComponent self, long unitId, string key)
        {
            self.SetUnitCacheTime(unitId);

            if (!self.UnitCaches.TryGetValue(key, out UnitCache unitCache))
            {
                unitCache = self.AddChild<UnitCache>();
                unitCache.key = key;
                self.UnitCaches.Add(key, unitCache);
            }
            return await unitCache.Get(unitId);
        }

        public static void SetUnitCacheTime(this DBCacheComponent self, long unitId)
        {
            if (self.WaitDeletUnit.Contains(unitId))
            {
                self.WaitDeletUnit.Remove(unitId);
            }
            self.UnitCachesTime[unitId] = TimeHelper.ServerNow();
        }

        public static void CheckUnitCacheList(this DBCacheComponent self)
        {
            self.WaitDeletUnit.Clear();
            long serverTime = TimeHelper.ServerNow();
            int zone = self.DomainZone();

            foreach ((long unitid, long lasttime) in self.UnitCachesTime)
            {
                if (lasttime != 0 && serverTime - lasttime > TimeHelper.Hour * 4)
                {
                    if (!self.WaitDeletUnit.Contains(unitid))
                    {
                        self.WaitDeletUnit.Add(unitid);
                    }
                }
            }

            int removeNumber = 200;
            Log.Warning($"待移除缓存玩家: {self.DomainZone()} {self.WaitDeletUnit.Count}");
            for (int i = self.WaitDeletUnit.Count - 1; i >= 0; i--)
            {
                //Log.Console($"长期离线，移除玩家11: {zone}  {self.WaitDeletUnit[i]}");
                self.DeleteRole(self.WaitDeletUnit[i]);
                removeNumber--;
                if (removeNumber <= 0)
                {
                    break;
                }
            }
            self.WaitDeletUnit.Clear();
            self.CurHourTime = TimeHelper.ServerNow();
        }

        public static void DeleteRole(this DBCacheComponent self, long unitId)
        {
            self.Delete(unitId);
        }

        public static async ETTask<T> Get<T>(this DBCacheComponent self, long unitId) where T : Entity
        {
            self.SetUnitCacheTime(unitId);

            string key = typeof(T).Name;
            if (!self.UnitCaches.TryGetValue(key, out UnitCache unitCache))
            {
                unitCache = self.AddChild<UnitCache>();
                unitCache.key = key;
                self.UnitCaches.Add(key, unitCache);
            }
            return await unitCache.Get(unitId) as T;
        }

        public static void Delete(this DBCacheComponent self, long unitId)
        {
            foreach (UnitCache cache in self.UnitCaches.Values)
            {
                cache.Delete(unitId);
            }
            self.UnitCachesTime.Remove(unitId);
        }

        /// <summary>
        /// 单组件保存由缓存服统一落库；成功后只更新已有缓存，避免离线写入重新建立缓存。
        /// RPC 入口须持有该玩家的 DBCache 锁，未进入缓存的反序列化实体在这里释放。
        /// </summary>
        public static async ETTask AddOrUpdate(this DBCacheComponent self, long id, Entity entity)
        {
            bool cached = false;
            try
            {
                if (entity == null || id <= 0 || entity.Id != id)
                {
                    throw new ArgumentException($"玩家组件保存参数错误：UnitId={id}");
                }

                // 先写 Mongo，与是否有缓存无关。
                await Game.Scene.GetComponent<DBComponent>().Save(self.DomainZone(), id, entity);

                string key = entity.GetType().Name;
                if (!self.UnitCaches.TryGetValue(key, out UnitCache unitCache)
                    || !unitCache.CacheCompoenntsDictionary.ContainsKey(id))
                {

                    // 没有该玩家的组件缓存，直接返回，此时 Mongo 已保存完成。
                    return;
                }

                // 有缓存，才更新缓存。
                unitCache.AddOrUpdate(entity);
                cached = true;
                self.SetUnitCacheTime(id);
            }
            finally
            {
                if (!cached && entity != null)
                {
                    entity.Dispose();
                }
            }
        }

        /// <summary>整组存档全部落库成功后再替换缓存；入口与读取、删除共用该玩家的 DBCache 锁。</summary>
        public static async ETTask AddOrUpdate(this DBCacheComponent self, long id, ListComponent<Entity> entityList)
        {
            if (entityList.Count == 0)
            {
                return;
            }

            await Game.Scene.GetComponent<DBComponent>().Save(self.DomainZone(), id, entityList);
            foreach (Entity entity in entityList)
            {
                string key = entity.GetType().Name;
                if (!self.UnitCaches.TryGetValue(key, out UnitCache unitCache))
                {
                    unitCache = self.AddChild<UnitCache>();
                    unitCache.key = key;
                    self.UnitCaches.Add(key, unitCache);
                }
                unitCache.AddOrUpdate(entity);

                if (id == DBHelper.DebugUnitId)
                {
                    Log.Warning($"CacheCompoenntsDictionary.Count:  {key} {unitCache.CacheCompoenntsDictionary.Count} ");
                }
            }
            self.SetUnitCacheTime(id);
        }
    }
}
