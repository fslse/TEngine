using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using TEngine;

namespace GameLogic
{
    public partial class LoadingUI
    {
        private UIParams _uiParams;

        protected override void OnRefresh()
        {
            base.OnRefresh();
            _uiParams = UserData as UIParams;
            UpdateProgress(_uiParams?.Progress ?? 0);
        }

        public void UpdateProgress(float progress)
        {
            m_imgProgress.fillAmount = Mathf.Clamp01(progress);
        }

        #region 事件

        #endregion

        // 外部参数
        public class UIParams
        {
            public readonly float Progress;

            public UIParams(float progress)
            {
                Progress = progress;
            }
        }
    }
}