using UnityEngine;

namespace Game
{
    // Keeps UI clear of notches and home indicators. Put it on a full-stretch RectTransform under each Canvas.
    [RequireComponent(typeof(RectTransform))]
    public sealed class SafeArea : MonoBehaviour
    {
        RectTransform _rect;
        Rect _safe;
        Vector2Int _screen;

        void Awake() => _rect = (RectTransform)transform;

        // Polled because rotation and foldables change the safe area without an event.
        void Update()
        {
            var safe = Screen.safeArea;
            var screen = new Vector2Int(Screen.width, Screen.height);
            if (safe == _safe && screen == _screen) return;
            _safe = safe;
            _screen = screen;
            if (screen.x <= 0 || screen.y <= 0) return;
            (_rect.anchorMin, _rect.anchorMax) = ToAnchors(safe, screen);
            _rect.offsetMin = _rect.offsetMax = Vector2.zero;
        }

        public static (Vector2 min, Vector2 max) ToAnchors(Rect safe, Vector2 screen) =>
            (safe.min / screen, safe.max / screen);
    }
}
