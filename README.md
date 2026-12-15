# unity-debug-menu
![debug_item_sample](https://github.com/DaitokuAmy/unity-debug-menu/assets/6957962/9b614cdc-27d8-4f89-8f18-901e9cd6d105)
![debug_window_sample](https://github.com/DaitokuAmy/unity-debug-menu/assets/6957962/a380bc37-e4cf-4f1b-a96e-f20c075add74)

## 概要
#### 特徴
* UnityのIMGUIを使った簡易的なDebugMenu機能
## セットアップ
#### インストール
1. Window > Package ManagerからPackage Managerを開く
2. 「+」ボタン > Add package from git URL
3. 以下を入力してインストール
   * https://github.com/DaitokuAmy/unity-debug-menu.git?path=/Packages/com.daitokuamy.unitydebugmenu
   ![image](https://user-images.githubusercontent.com/6957962/209446846-c9b35922-d8cb-4ba3-961b-52a81515c808.png)  
あるいはPackages/manifest.jsonを開き、dependenciesブロックに以下を追記します。
```json
{
    "dependencies": {
        "com.daitokuamy.unitydebugmenu": "https://github.com/DaitokuAmy/unity-debug-menu.git?path=/Packages/com.daitokuamy.unitydebugmenu"
    }
}
```
バージョンを指定したい場合には以下のように記述します。  
https://github.com/DaitokuAmy/unity-debug-menu.git?path=/Packages/com.daitokuamy.unitydebugmenu#1.0.0

## 使い方
#### Configファイルの作成＆DebugMenuの有効化
<img width="508" height="484" alt="image" src="https://github.com/user-attachments/assets/f29ff58f-1755-43c8-853f-19f9e51ebac0" />

1. メニューから Assets > Create > Unity Debug Menu > Config Data を選択して、任意の場所に DebugMenuConfig アセットを生成する
2. ConfigのSet Define Symbolボタンを押して、DebugMenuを有効化する

### DebugMenuの登録/登録解除
* ボタンを追加し、処理を実行する場合
```csharp
// Test/Sample階層にボタンを作成し、ログを出力する
DebugMenu.AddItem("Test/Sample", _ => {
    Debug.Log("Execute Sample");
});

// Test以下の登録したボタンを削除
DebugMenu.RemoveItem("Test");
```

* ウィンドウを追加する場合
```csharp
// Test/SampleWindow階層にWindowを開くボタンを作成し、WindowのGUIを登録する
DebugMenu.AddWindowItem("Test/SampleWindow", _ => {
    GUILayout.Label("Test");
    if (GUILayout.Button("Execute")) {
        Debug.Log("Execute Sample Button");
    }

    // DebugMenuUtilクラスにLabel/ValueタイプのGUIユーティリティがある
    _testEnum = DebugMenuUtil.EnumArrowOrderField("TestEnum", _testEnum);
});

// Test以下の登録したボタンを削除(Itemの時と同じ)
DebugMenu.RemoveItem("Test");
```

### DebugMenuを表示する方法
* UnityEditorの場合
  - GameViewを右クリック

* 実機の場合
  - デフォルト指定の場合、2本指タッチで3秒長押し or 3本指タッチで1秒長押し

### DebugMenuの表示倍率を変える

メニュー下部の `-` / `+` を押すと、文字やボタン、デバッグウィンドウの表示を
50〜150%の範囲で10%ずつ調整できます。中央の倍率ボタンを押すと100%に戻ります。
Footerのボタンは100%時の大きさを保ちます。ウィンドウの初期表示領域にはFooter分の余白が含まれます。
開いているデバッグウィンドウは画面上の位置と外枠の大きさを保ち、内部の文字やボタンに新しい倍率が適用されます。
倍率は実行中に保持されます。

Footerの `Wrap On` / `Wrap Off` は、Arrow系フィールドと `LabelField` の右側の値に適用されます。
`Wrap Off` のとき、Arrow系フィールドは一番長い候補が収まる幅まで、`LabelField` は表示中の値が収まる幅まで広がります。
スクロール対応のウィンドウでは、はみ出した部分を横スクロールで確認できます。
