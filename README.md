# Unity Debug Menu

![デバッグメニューの表示例](docs~/img/debug-menu.jpg)
![デバッグウィンドウの表示例](docs~/img/debug-window.jpg)

Unity の IMGUI を使い、エディターや実機でデバッグメニューを表示できる UPM パッケージです。

## インストール

Unity の **Window > Package Management > Package Manager** を開き、**+ > Install package from git URL** を選んで次の URL を入力します。

![Package Manager の Install package from git URL](docs~/img/package-manager-git-url.png)

```text
https://github.com/DaitokuAmy/unity-debug-menu.git
```

特定のバージョンに固定する場合は、URL の末尾に公開タグを指定します。たとえば `v0.9.8` を使う場合は以下の URL です。

```text
https://github.com/DaitokuAmy/unity-debug-menu.git#v0.9.8
```

`Packages/manifest.json` で管理する場合は、既存の `dependencies` に次のエントリを追加します。

```json
{
  "dependencies": {
    "com.daitokuamy.unitydebugmenu": "https://github.com/DaitokuAmy/unity-debug-menu.git#v0.9.8"
  }
}
```

従来の URL に `?path=/Packages/com.daitokuamy.unitydebugmenu` が含まれている場合は、上の URL に置き換えてください。

## 使い方
### DebugMenuConfig の作成と有効化
![Debug Menu Config の Inspector](docs~/img/debug-menu-config.png)

1. **Assets > Create > Unity Debug Menu > Config Data** を選び、`DebugMenuConfig` アセットを作成します。
2. アセットを選択し、Inspector の **Set Define Symbol** を押します。使用可能なビルドターゲットに `USE_UNITY_DEBUG_MENU` が追加されます。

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

### デバッグメニューを表示する

- **Unity Editor** では、プレイ中に Game ビューにフォーカスを置いて `Shift + D` で表示を切り替えます。スタンドアロンでも同じキーを使えます。キーは `DebugMenuConfig` の **Editor Menu Open** で変更できます。
- **タッチ端末**では、既定で2本指を3秒、または3本指を1秒押し続けると表示を切り替えます。

### 表示倍率と折り返しを調整する

メニュー下部の `-` / `+` を押すと、文字やボタン、デバッグウィンドウの表示を
50〜150%の範囲で10%ずつ調整できます。中央の倍率ボタンを押すと100%に戻ります。
Footerのボタンは100%時の大きさを保ちます。ウィンドウの初期表示領域にはFooter分の余白が含まれます。
開いているデバッグウィンドウは画面上の位置と外枠の大きさを保ち、内部の文字やボタンに新しい倍率が適用されます。
倍率は実行中に保持されます。

Footerの `Wrap On` / `Wrap Off` は、Arrow系フィールドと `LabelField` の右側の値に適用されます。
`Wrap Off` のとき、Arrow系フィールドは一番長い候補が収まる幅まで、`LabelField` は表示中の値が収まる幅まで広がります。
スクロール対応のウィンドウでは、はみ出した部分を横スクロールで確認できます。起動時の折り返しは `DebugMenuConfig` の **Start Wrap Field Values** で設定できます。
