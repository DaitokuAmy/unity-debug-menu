using UnityDebugMenu;
using UnityEngine;

namespace Samples {
    public class Sample : MonoBehaviour {
        private const string WindowsPath = "Sample/Windows";
        private const int LogRowCount = 48;
        private const int TableRowCount = 24;

        private enum QualityPreset {
            Low,
            Medium,
            High
        }

        private static readonly string[] RenderingModes = {
            "Forward",
            "Deferred with dynamic lighting and screen-space reflections",
            "Forward with additional shadow and post-processing diagnostics"
        };

        private static readonly string[] AllTargets = { "Player", "Camera", "Lighting", "Physics" };
        private static readonly string[] LocalTargets = { "Player" };
        private static readonly string[] TargetSets = { "All", "Local", "Empty" };
        private static readonly QualityPreset[] HiddenPresets = {
            QualityPreset.Low, QualityPreset.Medium, QualityPreset.High
        };

        private QualityPreset _qualityPreset = QualityPreset.Medium;
        private bool _showOverlay;
        private float _timeScale = 1f;
        private string _command = "status";
        private int _renderingMode = 1;
        private int _selectedLog;
        private int _selectedTableRow;
        private int _targetSet;
        private int _arrowTarget = 3;
        private int _buttonTarget = 3;
        private int _gridTarget = 3;
        private QualityPreset _filteredPreset = QualityPreset.High;

        private void Start() {
            DebugMenu.AddWindowItem($"{WindowsPath}/Controls", DrawControls);
            DebugMenu.AddWindowItem($"{WindowsPath}/Vertical Scroll", DrawLogHeader, DrawLog, DrawLogFooter,
                new Vector2(0.75f, 0.65f));
            DebugMenu.AddWindowItem($"{WindowsPath}/Two-Axis Scroll", DrawTable, new Vector2(0.65f, 0.65f));

            var origin = DebugMenu.Window.DefaultRect.position;
            DebugMenu.AddWindowItem($"{WindowsPath}/Narrow Window", DrawNarrowWindow,
                new Rect(origin + new Vector2(32f, 20f), new Vector2(340f, 235f)));
            DebugMenu.AddWindowItem($"{WindowsPath}/LabelField Wrap", DrawLabelFieldWrap,
                new Rect(origin + new Vector2(56f, 32f), new Vector2(240f, 245f)));
            DebugMenu.AddWindowItem($"{WindowsPath}/Dynamic Choices", DrawDynamicChoices,
                new Vector2(0.85f, 0.7f));
            DebugMenu.AddWindowItem($"{WindowsPath}/No Scroll", DrawNoScroll,
                new Rect(origin + new Vector2(80f, 45f), new Vector2(320f, 165f)), enableScrollBar: false);

            for (var i = 0; i < 30; i++) {
                var index = i;
                DebugMenu.AddItem($"Test/Sample_{i}", _ => {
                    Debug.Log($"Execute Sample_{index}");
                });
            }
        }

        private void DrawControls(Rect _) {
            _qualityPreset = DebugMenuUtil.EnumArrowOrderField("Quality", _qualityPreset);
            _showOverlay = DebugMenuUtil.ToggleButtonField("Overlay", _showOverlay, "Visible", "Hidden");
            _timeScale = DebugMenuUtil.SliderField("Time scale preview", _timeScale, 0f, 2f);
            _command = DebugMenuUtil.TextField("Command", _command, 48);

            if (DebugMenuUtil.ButtonField("Command log", "Print")) {
                Debug.Log($"Sample command: {_command}");
            }
        }

        private static void DrawLogHeader(Rect _) {
            GUILayout.Label($"{LogRowCount} sample events • scroll the list or select a row");
        }

        private void DrawLog(Rect _) {
            for (var row = 1; row <= LogRowCount; row++) {
                var severity = row % 8 == 0 ? "WARN" : "INFO";
                var marker = _selectedLog == row ? ">" : " ";
                if (GUILayout.Button($"{marker} {row:00}   [{severity}]   Loaded chunk {row:00}")) {
                    _selectedLog = row;
                }
            }
        }

        private void DrawLogFooter(Rect _) {
            DebugMenuUtil.LabelField("Selected event", _selectedLog == 0 ? "None" : $"#{_selectedLog:00}");
        }

        private void DrawTable(Rect _) {
            const float idWidth = 86f;
            const float nameWidth = 210f;
            const float stateWidth = 165f;
            const float detailsWidth = 410f;
            using (new GUILayout.HorizontalScope()) {
                GUILayout.Label("ID", GUILayout.Width(idWidth));
                GUILayout.Label("Entity", GUILayout.Width(nameWidth));
                GUILayout.Label("State", GUILayout.Width(stateWidth));
                GUILayout.Label("Details", GUILayout.Width(detailsWidth));
            }

            for (var row = 1; row <= TableRowCount; row++) {
                using (new GUILayout.HorizontalScope()) {
                    var marker = _selectedTableRow == row ? "> " : "";
                    if (GUILayout.Button($"{marker}{row:00}", GUILayout.Width(idWidth))) {
                        _selectedTableRow = row;
                    }

                    GUILayout.Label($"World/Diagnostics/Entity_{row:00}", GUILayout.Width(nameWidth));
                    GUILayout.Label(row % 3 == 0 ? "Sleeping" : "Simulating", GUILayout.Width(stateWidth));
                    GUILayout.Label($"Spawn group {row % 4 + 1}  |  Snapshot {1000 + row}", GUILayout.Width(detailsWidth));
                }
            }
        }

        private void DrawNarrowWindow(Rect rect) {
            using (new DebugMenuUtil.LabelFieldWidthScope(80f)) {
                _renderingMode = DebugMenuUtil.ArrowOrderField("Rendering", _renderingMode, RenderingModes);
                DebugMenuUtil.LabelField("Width", $"{rect.width:0} GUI units");
            }
        }

        private static void DrawLabelFieldWrap(Rect rect) {
            GUILayout.Label("Resize the window and toggle Wrap On/Off in the Debug Menu footer.");

            using (new DebugMenuUtil.LabelFieldWidthScope(150f)) {
                DebugMenuUtil.LabelField("Window width", $"{rect.width:0}");
                DebugMenuUtil.LabelField("Single word", "Disabled");
                DebugMenuUtil.LabelField("Multiple words", "Deferred rendering with dynamic lighting and screen-space reflections");
            }
        }

        private void DrawDynamicChoices(Rect _) {
            _targetSet = DebugMenuUtil.SelectionField("Target set", _targetSet, TargetSets, TargetSets.Length);
            var targets = _targetSet == 0 ? AllTargets : _targetSet == 1 ? LocalTargets : System.Array.Empty<string>();
            _arrowTarget = DebugMenuUtil.ArrowOrderField("Arrow", _arrowTarget, targets);
            _buttonTarget = DebugMenuUtil.ButtonOrderField("Cycle", _buttonTarget, targets);
            _gridTarget = DebugMenuUtil.SelectionField("Grid", _gridTarget, targets, 2);
            _filteredPreset = DebugMenuUtil.EnumSelectionField("Preset", _filteredPreset, 3,
                _targetSet == 2 ? HiddenPresets : null);
        }

        private static void DrawNoScroll(Rect rect) {
            DebugMenuUtil.LabelField("Scrollbars", "Disabled");
            DebugMenuUtil.LabelField("Window size", $"{rect.width:0} × {rect.height:0}");
            if (DebugMenuUtil.ButtonField("Diagnostics", "Print window size")) {
                Debug.Log($"Non-scrolling sample window: {rect.size}");
            }
        }

        private void OnDestroy() {
            DebugMenu.RemoveItem(WindowsPath);
            DebugMenu.RemoveItem("Test");
        }
    }
}
