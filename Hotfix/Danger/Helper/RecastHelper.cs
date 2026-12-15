using System.Collections.Generic;
using UnityEngine;

namespace ET
{
    public static class RecastHelper
    {
        
        /// <summary>沿 XZ 击退直线每 0.5 米检查前后两点的寻路结果；不可达或需要绕路时停在上一个可达点。</summary>
        public static Vector3 GetCanChongJiPath(this MapComponent self, Unit unit, Vector3 start, Vector3 target, bool trace = false)
        {
            float distance = PositionHelper.Distance2D(start, target);
            if (distance <= 0.001f || float.IsNaN(distance) || float.IsInfinity(distance))
            {
                return start;
            }

            using var list = ListComponent<Vector3>.Create();
            Vector3 last = start;
            int mapId = ConfigData.OldNavMesh ? RecastFileReader.ToNavId(self.NavMeshId) : 0;
            // 固定步长并限制次数；每次从上一个可达点寻路，不使用单位尚未变化的当前位置。
            int steps = (int)System.Math.Min(4096d, System.Math.Ceiling(distance / 0.5d));
            for (int i = 1; i <= steps; i++)
            {
                Vector3 next = Vector3.Lerp(start, target, System.Math.Min(i * 0.5f / distance, 1f));
                next.y = last.y;
                list.Clear();
                if (ConfigData.OldNavMesh)
                {
                    // 普通寻路的 0.5 米平滑误差会吞掉短路径；仅本次击退查询缩小误差。
                    if (RecastInterface.FindPath(mapId, last, next, unit.Type)
                        && RecastInterface.Smooth(mapId, 0.5f, 0.001f))
                    {
                        float[] points = RecastInterface.GetPathSmooth(mapId, out int count);
                        for (int p = 0; p < count; p++)
                        {
                            list.Add(new Vector3(points[p * 3], points[p * 3 + 1], points[p * 3 + 2]));
                        }
                    }
                }
                else
                {
                    unit.GetComponent<PathfindingComponent>().Find(last, next, list);
                }

                if (list.Count < 2 || PositionHelper.Distance2D(list[list.Count - 1], next) > 0.01f)
                {
                    if (trace)
                    {
                        string queryEnd = list.Count > 0 ? list[list.Count - 1].ToString() : "none";
                        //Log.Console($"[技能位移1734] 阶段=地形截断 原因=路径点不足或终点偏离 target={unit.Id} step={i} from={last} sample={next} queryCount={list.Count} queryEnd={queryEnd} lastReachable={last}");
                    }
                    return last;
                }

                Vector3 direction = next - last;
                direction.y = 0f;
                if (direction.sqrMagnitude <= 0.000001f)
                {
                    return last;
                }
                for (int p = 0; p < list.Count; p++)
                {
                    Vector3 offset = list[p] - last;
                    offset.y = 0f;
                    float amount = Vector3.Dot(offset, direction) / direction.sqrMagnitude;
                    Vector3 projected = last + direction * Mathf.Clamp01(amount);
                    if (PositionHelper.Distance2D(list[p], projected) > 0.01f)
                    {
                        if (trace)
                        {
                            //Log.Console($"[技能位移1734] 阶段=地形截断 原因=寻路绕行 target={unit.Id} step={i} from={last} sample={next} queryIndex={p} queryPoint={list[p]} projected={projected} lastReachable={last}");
                        }
                        return last;
                    }
                }
                last = next;
                last.y = list[list.Count - 1].y;
            }
            if (trace)
            {
                //Log.Console($"[技能位移1734] 阶段=地形寻路 target={unit.Id} start={start} requested={target} final={last} distance={PositionHelper.Distance2D(start, last)}");
            }
            return last;
        }

		public static Vector3 GetCanReachPath(this MapComponent self, Unit unit, Vector3 start, Vector3 target)
		{
            using var list = ListComponent<Vector3>.Create();
            Vector3 dir = (start - target).normalized;
            while (true)
            {
                //Game.Scene.GetComponent<RecastPathComponent>().SearchPath(self.NavMeshId, start, target, list, 2);
                self.SearchPath( unit, target, list);

                if (list.Count >= 2)
                {
                    target = list[list.Count - 1];
                    break;
                }
                if (Vector3.Distance(start, target) < 0.5f)
                {
                    break;
                }
                target = target + (0.5f * dir);
            }
            return target;
        }

		public static void SearchPath(this MapComponent self, Unit unit, Vector3 target, List<Vector3> result)
		{

			if (ConfigData.OldNavMesh)
			{
				Game.Scene.GetComponent<RecastPathComponent>().SearchPath(self.NavMeshId, unit.Position, target, result, unit.Type);
			}
			else
			{
				unit.GetComponent<PathfindingComponent>().Find(unit.Position, target, result);
			}
		}

    }
}
