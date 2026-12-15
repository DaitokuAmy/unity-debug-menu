using UnityEngine;

namespace UnityDebugMenu {
    /// <summary>
    /// DebugMenu
    /// </summary>
    partial class DebugMenu {
        // Window内描画ハンドラ
        public delegate void DrawHeaderHandler(Rect windowRect);
        public delegate void DrawHandler(Rect windowRect);
        public delegate void DrawFooterHandler(Rect windowRect);

        // 次の生成されるWindowのID
        private static int s_nextWindowID = 0;

        /// <summary>
        /// Window関連のstaticフィールドを初期状態に戻す
        /// </summary>
        private static void ResetWindowStaticState() {
            s_nextWindowID = 0;
        }

        /// <summary>
        /// デバッグウィンドウクラス
        /// </summary>
        public class Window {
            // 最小のウィンドウサイズ
            private static float MinWindowWidth => Instance.Config.minWindowWidth;
            private static float MinWindowHeight => Instance.Config.minWindowHeight;
            // ウィンドウ内のボタンサイズ
            private static float WindowButtonWidth => 24;
            private static float WindowButtonHeight => 24;
            private const float ResizeHandleSize = 24f;
            // ウィンドウの初期マージン
            private static float WindowSizeMargin => 5.0f;

            public static Rect DefaultRect {
                get {
                    var menu = Instance;
                    menu.CalcScreenRect();
                    return GetAvailableRect(menu);
                }
            }

            private static Rect GetAvailableRect(DebugMenu menu) {
                var screenRect = menu.ScreenRect;
                var min = screenRect.min + new Vector2(WindowSizeMargin, menu.ButtonSize * 2);
                var max = screenRect.max - new Vector2(WindowSizeMargin, WindowSizeMargin + menu.FooterHeight);
                return new Rect(min, Vector2.Max(Vector2.zero, max - min));
            }

            // 識別ID
            public int ID { get; private set; }
            // タイトル名
            public string Title { get; private set; }
            // 開いているか
            public bool IsOpen { get; private set; }
            // 開いたときのパス
            public string OpenPath { get; private set; } = "";
            // ウィンドウサイズ
            public Rect WindowRect {
                get => _windowRect;
                set {
                    _windowRect = value;
                    _initialWindowScale = null;
                }
            }
            private Rect _windowRect;
            private Vector2? _initialWindowScale;
            // 描画処理
            public DrawHeaderHandler OnDrawHeader { get; set; }
            public DrawHandler OnDraw { get; set; }
            public DrawFooterHandler OnDrawFooter { get; set; }
            // マウスポジション保存用
            private Vector3 _beforeMousePosition;
            private int _resizeControl;
            private Vector2 _resizeStartMouse;
            private Vector2 _resizeStartSize;
            // 拡縮領域をタッチしているかどうか
            private bool _enableScrollBar;
            // スクロールバーの位置
            private Vector2 _scrollBarPos;
            // スクロール領域をタッチしているかどうか
            private bool _isTouchScrollArea;
            private Rect _scrollViewport;
            // windowのスタイル
            private GUIStyle _windowStyle;
            private readonly GUIStyle _titleStyle;
            private float TitleBarHeight => Mathf.Max(WindowButtonHeight, _windowStyle.border.top);
            // 閉じるボタンのスタイル
            private GUIStyle _closeButtonStyle;

            // タッチスクロールの変異量
            private Vector2 _diffTouchScrollPosition;

            /// <summary>
            /// コンストラクタ
            /// </summary>
            /// <param name="title">Windowタイトル</param>
            /// <param name="onDraw">GUI描画用コールバック</param>
            /// <param name="windowRect">Windowのサイズを表すRect</param>
            /// <param name="enableScrollBar">Scrollbarを使うか</param>
            public Window(string title, DrawHandler onDraw, Rect windowRect, bool enableScrollBar) {
                ID = s_nextWindowID++;
                Title = title;
                IsOpen = false;
                WindowRect = windowRect;
                OnDraw = onDraw;
                _beforeMousePosition = Vector2.zero;
                // DebugMenuに登録
                Instance.RegisterWindow(this);
                // スクロールバーを使うかどうか
                _enableScrollBar = enableScrollBar;
                // スクロールバーの初期位置
                _scrollBarPos = Vector2.zero;
                // windowスタイル
                _windowStyle = Instance.GetCustomStyle("debugwindow");
                _titleStyle = new GUIStyle {
                    font = _windowStyle.font,
                    fontSize = _windowStyle.fontSize,
                    fontStyle = _windowStyle.fontStyle,
                    alignment = TextAnchor.MiddleCenter,
                    richText = _windowStyle.richText,
                    clipping = _windowStyle.clipping
                };
                _titleStyle.normal.textColor = _windowStyle.normal.textColor;
                // 閉じるボタン
                _closeButtonStyle = Instance.GetCustomStyle("closebutton");
            }

            /// <summary>
            /// コンストラクタ
            /// </summary>
            /// <param name="title">Windowタイトル</param>
            /// <param name="onDraw">GUI描画用コールバック</param>
            /// <param name="windowRect">Windowのサイズを表すRect</param>
            public Window(string title, DrawHandler onDraw, Rect windowRect)
                : this(title, onDraw, windowRect, true) {
            }

            /// <summary>
            /// コンストラクタ
            /// </summary>
            /// <param name="title">Windowタイトル</param>
            /// <param name="onDraw">GUI描画用コールバック</param>
            public Window(string title, DrawHandler onDraw)
                : this(title, onDraw, Vector2.one) {
            }

            /// <summary>
            /// コンストラクタ
            /// </summary>
            /// <param name="title">Windowタイトル</param>
            /// <param name="onDraw">GUI描画用コールバック</param>
            /// <param name="windowScale">DefaultWindowサイズをベースにしたScale</param>
            public Window(string title, DrawHandler onDraw, Vector2 windowScale)
                : this(title, onDraw, GetScaledRect(DefaultRect, windowScale)) {
                _initialWindowScale = windowScale;
            }

            /// <summary>
            /// コンストラクタ
            /// </summary>
            /// <param name="title">Windowタイトル</param>
            /// <param name="onDrawHeader">ヘッダー部分のGUI描画用コール</param>
            /// <param name="onDraw">GUI描画用コールバック</param>
            /// <param name="onDrawFooter">フッター部分のGUI描画用コール</param>
            /// <param name="windowRect">Windowのサイズを表すRect</param>
            /// <param name="enableScrollBar">Scrollbarを使うか</param>
            public Window(string title, DrawHeaderHandler onDrawHeader, DrawHandler onDraw, DrawFooterHandler onDrawFooter, Rect windowRect, bool enableScrollBar)
                : this(title, onDraw, windowRect, enableScrollBar) {
                OnDrawHeader = onDrawHeader;
                OnDrawFooter = onDrawFooter;
            }

            /// <summary>
            /// コンストラクタ
            /// </summary>
            /// <param name="title">Windowタイトル</param>
            /// <param name="onDrawHeader">ヘッダー部分のGUI描画用コール</param>
            /// <param name="onDraw">GUI描画用コールバック</param>
            /// <param name="onDrawFooter">フッター部分のGUI描画用コール</param>
            /// <param name="windowRect">Windowのサイズを表すRect</param>
            public Window(string title, DrawHeaderHandler onDrawHeader, DrawHandler onDraw, DrawFooterHandler onDrawFooter, Rect windowRect)
                : this(title, onDrawHeader, onDraw, onDrawFooter, windowRect, true) {
            }

            /// <summary>
            /// コンストラクタ
            /// </summary>
            /// <param name="title">Windowタイトル</param>
            /// <param name="onDrawHeader">ヘッダー部分のGUI描画用コール</param>
            /// <param name="onDraw">GUI描画用コールバック</param>
            /// <param name="onDrawFooter">フッター部分のGUI描画用コール</param>
            public Window(string title, DrawHeaderHandler onDrawHeader, DrawHandler onDraw, DrawFooterHandler onDrawFooter)
                : this(title, onDrawHeader, onDraw, onDrawFooter, Vector2.one) {
            }

            /// <summary>
            /// コンストラクタ
            /// </summary>
            /// <param name="title">Windowタイトル</param>
            /// <param name="onDrawHeader">ヘッダー部分のGUI描画用コール</param>
            /// <param name="onDraw">GUI描画用コールバック</param>
            /// <param name="onDrawFooter">フッター部分のGUI描画用コール</param>
            /// <param name="windowScale">DefaultWindowサイズをベースにしたScale</param>
            public Window(string title, DrawHeaderHandler onDrawHeader, DrawHandler onDraw, DrawFooterHandler onDrawFooter, Vector2 windowScale)
                : this(title, onDrawHeader, onDraw, onDrawFooter, GetScaledRect(DefaultRect, windowScale)) {
                _initialWindowScale = windowScale;
            }

            private static Rect GetScaledRect(Rect available, Vector2 scale) {
                return new Rect(available.position, Vector2.Scale(available.size, scale));
            }

            /// <summary>
            /// 開く
            /// </summary>
            public void Open(string openPath) {
                IsOpen = true;
                OpenPath = openPath;

                var available = DefaultRect;
                var rect = WindowRect;
                if (_initialWindowScale is Vector2 scale) {
                    rect = GetScaledRect(available, scale);
                }

                var fittedX = FitWindowAxis(rect.x, rect.width, available.xMin, available.xMax);
                var fittedY = FitWindowAxis(rect.y, rect.height, available.yMin, available.yMax);
                WindowRect = new Rect(fittedX.position, fittedY.position, fittedX.size, fittedY.size);
            }

            private static (float position, float size) FitWindowAxis(float position, float size, float min, float max) {
                var end = position + Mathf.Max(0f, size);
                if (position >= max || end <= min) {
                    var fittedSize = Mathf.Clamp(size, 0f, max - min);
                    return (Mathf.Clamp(position, min, max - fittedSize), fittedSize);
                }

                var fittedPosition = Mathf.Max(position, min);
                return (fittedPosition, Mathf.Min(end, max) - fittedPosition);
            }

            /// <summary>
            /// 閉じる
            /// </summary>
            public void Close() {
                IsOpen = false;
                OpenPath = "";
                CancelResize();
                _isTouchScrollArea = false;
                _scrollViewport = default;
                _scrollBarPos = Vector2.zero;
                _diffTouchScrollPosition = Vector2.zero;
            }

            /// <summary>
            /// 描画処理
            /// </summary>
            public void Draw() {
                if (!IsOpen) {
                    return;
                }

                var beforeDraw = WindowRect;
                var drawnRect = GUI.Window(ID, beforeDraw, OnWindow, GUIContent.none, _windowStyle);
                if (_resizeControl != 0 && WindowRect.size != beforeDraw.size) {
                    drawnRect.size = WindowRect.size;
                }

                WindowRect = drawnRect;
            }

            /// <summary>
            /// 毎フレーム処理　親クラスのUpdateで呼ぶ
            /// </summary>
            public void UpdateWindow() {
                if (IsOpen) {
                    // Unity Updateのタイミングでスクロールを反映させたい
                    _scrollBarPos += _diffTouchScrollPosition;
                    _diffTouchScrollPosition = Vector2.zero;
                }
            }

            /// <summary>
            /// GUI.Windowイベント
            /// </summary>
            private void DrawContent(Rect contentRect, float scrollbarWidth) {
                var previousWidth = DebugMenuUtil.ArrowFieldContentWidth;
                var padding = Instance.DebugGuiSkin.label.margin.horizontal;
                DebugMenuUtil.ArrowFieldContentWidth = Mathf.Max(1f,
                    contentRect.width - _windowStyle.padding.horizontal - scrollbarWidth - padding);
                try {
                    OnDraw?.Invoke(contentRect);
                }
                finally {
                    DebugMenuUtil.ArrowFieldContentWidth = previousWidth;
                }
            }

            private void OnWindow(int id) {
                var resizeHandle = new Rect(WindowRect.width - ResizeHandleSize,
                    WindowRect.height - ResizeHandleSize, ResizeHandleSize, ResizeHandleSize);
                HandleResizeInput(resizeHandle);

                using (new GUILayout.VerticalScope()) {
                    var titleInset = WindowButtonWidth + 3.0f;
                    var titleRect = new Rect(titleInset, 0f,
                        Mathf.Max(0f, WindowRect.width - titleInset * 2f), TitleBarHeight);
                    GUI.Label(titleRect, Title, _titleStyle);

                    // 閉じるボタン描画
                    var closeButtonRect = new Rect(WindowRect.width - titleInset,
                        (TitleBarHeight - WindowButtonHeight) * 0.5f,
                        WindowButtonWidth, WindowButtonHeight);

                    if (GUI.Button(closeButtonRect, "", _closeButtonStyle)) {
                        Close();
                    }

                    // 描画処理
                    var contentRect = new Rect(0.0f, 0.0f, WindowRect.width, WindowRect.height);

                    OnDrawHeader?.Invoke(contentRect);

                    if (_enableScrollBar) {
                        var skinScroll = Instance.DebugGuiSkin.horizontalScrollbar;

                        using (var scope = new GUILayout.ScrollViewScope(_scrollBarPos, skinScroll,
                                   Instance.DebugGuiSkin.verticalScrollbar)) {
                            var scrollbar = Instance.DebugGuiSkin.verticalScrollbar;
                            DrawContent(contentRect, Mathf.Max(scrollbar.fixedWidth, scrollbar.CalcSize(GUIContent.none).x)
                                + scrollbar.margin.left);
                            _scrollBarPos = scope.scrollPosition;
                        }

                        if (Event.current.type == EventType.Repaint) {
                            _scrollViewport = GUILayoutUtility.GetLastRect();
                        }
                    }
                    else {
                        DrawContent(contentRect, 0f);
                    }

                    OnDrawFooter?.Invoke(contentRect);
                }

                var eventType = Event.current.type;
                var currentMousePosition = Event.current.mousePosition;
                if (eventType == EventType.Repaint) {
                    DrawResizeHandle(resizeHandle);
                }

                if (eventType == EventType.MouseDown) {
                    _isTouchScrollArea = _enableScrollBar
                        && currentMousePosition.y >= TitleBarHeight && _scrollViewport.Contains(currentMousePosition);

                    _beforeMousePosition = currentMousePosition;
                }
                else if (Event.current.rawType == EventType.MouseUp) {
                    _isTouchScrollArea = false;
                }

                if (!_isTouchScrollArea) {
                    var dragRect = new Rect(0.0f, 0.0f, WindowRect.width, TitleBarHeight);
                    GUI.DragWindow(dragRect);
                }
                else if (eventType == EventType.MouseDrag) {
                    var diffY = currentMousePosition.y - _beforeMousePosition.y;
                    _diffTouchScrollPosition += new Vector2(0, -diffY);
                    _beforeMousePosition = currentMousePosition;
                }

                // window裏のボタンなどを押せないようにタッチ伝搬キャンセル
                if (eventType == EventType.MouseDown || eventType == EventType.MouseDrag) {
                    Event.current.Use();
                }
            }

            private static void DrawResizeHandle(Rect handle) {
                const float dotSize = 2f;
                const float spacing = 4f;
                const float inset = 5f;
                var previousColor = GUI.color;
                GUI.color = previousColor * new Color(0.72f, 0.82f, 0.94f, 0.58f);

                for (var row = 0; row < 3; row++) {
                    for (var column = 0; column < 3 - row; column++) {
                        var dot = new Rect(handle.xMax - inset - dotSize - column * spacing,
                            handle.yMax - inset - dotSize - row * spacing, dotSize, dotSize);
                        GUI.DrawTexture(dot, Texture2D.whiteTexture);
                    }
                }

                GUI.color = previousColor;
            }

            private void HandleResizeInput(Rect handle) {
                var control = GUIUtility.GetControlID(FocusType.Passive);
                var current = Event.current;
                switch (current.GetTypeForControl(control)) {
                    case EventType.MouseDown when current.button == 0 && GUIUtility.hotControl == 0
                        && handle.Contains(current.mousePosition):
                        _resizeControl = control;
                        _resizeStartMouse = current.mousePosition;
                        _resizeStartSize = WindowRect.size;
                        _isTouchScrollArea = false;
                        GUIUtility.hotControl = control;
                        current.Use();
                        break;
                    case EventType.MouseDrag when _resizeControl == control && GUIUtility.hotControl == control:
                        var size = _resizeStartSize + (current.mousePosition - _resizeStartMouse);
                        size = Vector2.Max(size, new Vector2(MinWindowWidth, MinWindowHeight));
                        WindowRect = new Rect(WindowRect.position, size);
                        current.Use();
                        break;
                    case EventType.MouseUp when current.button == 0 && _resizeControl == control
                        && GUIUtility.hotControl == control:
                        CancelResize();
                        current.Use();
                        break;
                }
            }

            internal void CancelResize() {
                if (_resizeControl != 0 && GUIUtility.hotControl == _resizeControl) {
                    GUIUtility.hotControl = 0;
                }

                _resizeControl = 0;
            }
        }
    }
}
