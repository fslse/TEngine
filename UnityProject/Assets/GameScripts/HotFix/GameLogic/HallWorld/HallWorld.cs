using System.Collections;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using GameLogic.Battle;
using UnityEngine;

namespace GameLogic.Hall
{
    public class HallWorld : World
    {
        public override void OnCreate()
        {
            base.OnCreate();
            Debug.Log(">>> HallWorld.OnCreate");

            GameModule.UI.ShowUI<CreateRoleUI>();
        }

        public static void EnterBattleWorld()
        {
            var task = GameModule.Scene.LoadSceneAsync("Battle", progressCallBack: progress =>
            {
                // 刷新进度
                GameModule.UI.ShowUI<LoadingUI>(new LoadingUI.UIParams(progress));
            });

            _ = task.ContinueWith(_ =>
            {
                GameModule.UI.HideUI<LoadingUI>();
                WorldManager.CreateWorld<BattleWorld>();
            });
        }
    }
}