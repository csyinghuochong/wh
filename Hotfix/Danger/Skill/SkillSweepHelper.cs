using System;
using System.Collections.Generic;
using UnityEngine;

namespace ET
{
    /// <summary>XZ 平面的连续路径检测；每个候选目标只判断是否命中，目标筛选、排序与次数仍由技能流程处理。</summary>
    public static class SkillSweepHelper
    {
        /// <summary>圆形扫为胶囊；矩形沿各段实际飞行方向平移，保持原宽度。其它形状沿用原位置检测。</summary>
        public static bool Contains(Shape shape, List<Vector3> path, Vector3 point)
        {
            for (int i = 1; i < path.Count; i++)
            {
                Vector3 start = path[i - 1];
                Vector3 end = path[i];
                if (shape is Circle circle)
                {
                    if (TryHitCircleSegment(start, end, point, circle.range * circle.range, out _))
                    {
                        return true;
                    }
                    continue;
                }

                float halfWidth;
                float minForward;
                float maxForward;
                if (shape is Rectangle rectangle)
                {
                    halfWidth = rectangle.x_range;
                    minForward = 0f;
                    maxForward = rectangle.z_range;
                }
                else if (shape is Rectangle_2 centeredRectangle)
                {
                    halfWidth = centeredRectangle.x_range;
                    minForward = -centeredRectangle.z_range;
                    maxForward = centeredRectangle.z_range;
                }
                else
                {
                    return false;
                }

                if (halfWidth < 0f || maxForward < minForward)
                {
                    return false;
                }

                float dx = end.x - start.x;
                float dz = end.z - start.z;
                float length = (float)Math.Sqrt(dx * dx + dz * dz);
                if (length <= 0f)
                {
                    continue;
                }

                float px = point.x - start.x;
                float pz = point.z - start.z;
                float forward = (px * dx + pz * dz) / length;
                float right = (px * dz - pz * dx) / length;
                if (forward >= minForward && forward <= maxForward + length
                    && right >= -halfWidth && right <= halfWidth)
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>线段第一次进入目标圆的比例 [0,1]；起点已重叠返回 0，零长度仍能判断重叠。</summary>
        public static bool TryHitCircleSegment(Vector3 start, Vector3 end, Vector3 center, float radiusSquared, out float fraction)
        {
            fraction = 0f;
            double px = start.x - center.x;
            double pz = start.z - center.z;
            double c = px * px + pz * pz - radiusSquared;
            if (c <= 0d)
            {
                return true;
            }

            double dx = end.x - start.x;
            double dz = end.z - start.z;
            double a = dx * dx + dz * dz;
            if (a <= 0d)
            {
                return false;
            }

            double b = px * dx + pz * dz;
            if (b >= 0d)
            {
                return false;
            }

            double discriminant = b * b - a * c;
            if (discriminant < 0d)
            {
                return false;
            }

            double entry = (-b - Math.Sqrt(discriminant)) / a;
            if (entry < 0d || entry > 1d)
            {
                return false;
            }

            fraction = (float)entry;
            return true;
        }
    }
}
