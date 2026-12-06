using System.Collections;
using System.Collections.Generic;
using GameLogic.Hall;
using UnityEngine;

namespace GameLogic
{
    public class GameMain : SingletonBehaviour<GameMain>
    {
        private void Awake()
        {
            WorldManager.CreateWorld<HallWorld>();
        }
    }
}