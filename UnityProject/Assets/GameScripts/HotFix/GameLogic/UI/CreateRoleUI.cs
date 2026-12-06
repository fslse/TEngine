using Cysharp.Threading.Tasks;
using GameLogic.Hall;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using TEngine;

namespace GameLogic
{
    public partial class CreateRoleUI
    {
        protected override void OnCreate()
        {
            base.OnCreate();
            m_inputPlayerName.onValueChanged.AddListener(OnPlayerNameChanged);
            m_inputPlayerName.onEndEdit.AddListener(OnEndEditPlayerName);
        }

        private void OnEndEditPlayerName(string text)
        {
            World.GetDataLayer<UserDataMgr>().UserName = text;
        }

        private void OnPlayerNameChanged(string text)
        {
        }

        #region 事件

        private partial void OnClickEnterGameBtn()
        {
            HallWorld.EnterBattleWorld();
            Hide();
        }

        #endregion
    }
}