using System;
using System.Collections.Generic;
using UnityEngine;

namespace ET
{

   


    public static class HappySceneComponentSystem
    {

        public static long GetFubenInstanceId(this HappySceneComponent self, long unitId)
        {
            if (!self.HappyOpen)
            {
                return 0;
            }


            return 0;
        }

        public static void OnHappyBegin(this HappySceneComponent self)
        {
            Log.Warning($"OnHappyBegin :{self.DomainZone()}");
            self.HappyOpen = true;
            self.FubenPlayers.Clear();
        }

        public static  void OnHappyOver(this HappySceneComponent self)
        {
            Log.Warning($"OnHappyOver11:{self.DomainZone()}");
            self.HappyOpen = false;
            foreach (  ( long id, List<long> plays ) in self.FubenPlayers)
            {
                Scene scene = self.GetChild<Scene>(id);
                if (scene == null)
                {
                    Log.Error("scene == null");
                    continue;
                }

                scene.GetComponent<HappyDungeonComponent>().OnHappyOver().Coroutine();
            }

            self.FubenPlayers.Clear();
        }

    }
}
