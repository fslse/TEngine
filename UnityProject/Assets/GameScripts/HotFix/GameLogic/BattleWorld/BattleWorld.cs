using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GameLogic.Battle
{
    public class BattleWorld : World
    {
        public override void OnCreate()
        {
            base.OnCreate();
            Debug.Log(">>> BattleWorld.OnCreate");

            var task = GameModule.Resource.LoadGameObjectAsync("Actor_1000");
        }
    }
}