using UnityEngine;

namespace TinyExpedition.Game
{
    /// <summary>
    /// 붙은 RectTransform을 Screen.safeArea(노치·펀치홀을 뺀 영역)에 맞춘다.
    /// 좌·우 가로 전환(펀치홀이 반대편으로 감), 폴드 접기·펼치기(화면 자체가 바뀜)에서도 다시 맞추도록 매 프레임 바뀌었는지 본다.
    /// 에디터·Windows에서는 safeArea가 화면 전체라 아무것도 바뀌지 않는다.
    /// </summary>
    [RequireComponent(typeof(RectTransform))]
    public sealed class SafeAreaFitter : MonoBehaviour
    {
        private Rect _lastSafe;
        private Vector2Int _lastSize;
        private ScreenOrientation _lastOrientation;

        /// <summary>화면·세이프 에어리어가 바뀌어 다시 맞춘 횟수 (QA 로그·확인용).</summary>
        public int AppliedCount { get; private set; }

        private void Update() => ApplyIfChanged();

        public void ApplyIfChanged()
        {
            var safe = Screen.safeArea;
            var size = new Vector2Int(Screen.width, Screen.height);
            if (safe == _lastSafe && size == _lastSize && Screen.orientation == _lastOrientation) return;
            _lastSafe = safe;
            _lastSize = size;
            _lastOrientation = Screen.orientation;
            if (size.x <= 0 || size.y <= 0) return;

            var rt = (RectTransform)transform;
            rt.anchorMin = new Vector2(safe.xMin / size.x, safe.yMin / size.y);
            rt.anchorMax = new Vector2(safe.xMax / size.x, safe.yMax / size.y);
            rt.offsetMin = rt.offsetMax = Vector2.zero;
            AppliedCount++;
#if DEVELOPMENT_BUILD && !UNITY_EDITOR
            // 실기기 QA 근거: 접기·펼치기·회전 때마다 화면 크기와 세이프 에어리어를 남긴다.
            Debug.Log("[QA-SCREEN] " + size.x + "x" + size.y + " dpi " + Screen.dpi.ToString("0") + " " + Screen.orientation +
                      " safe " + safe.x.ToString("0") + "," + safe.y.ToString("0") + " " + safe.width.ToString("0") + "x" + safe.height.ToString("0"));
#endif
        }
    }
}
