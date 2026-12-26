# NHK2027 TR手動操作アプリ

## パケット形式

送信データは **23バイト** です。

| バイト位置 | サイズ | 内容 |
| --- | ---: | --- |
| 0 | 1 byte | 固定値 `0x4B` |
| 1–2 | 2 bytes | シーケンス番号（16-bit unsigned integer、リトルエンディアン。パケットごとに加算し、`65535` の次は `0`） |
| 3 | 1 byte | 現在のパネルモード |
| 4–7 | 4 bytes | 左スティックX（32-bit float、リトルエンディアン） |
| 8–11 | 4 bytes | 左スティックY（32-bit float、リトルエンディアン） |
| 12–15 | 4 bytes | 右スティックX（32-bit float、リトルエンディアン） |
| 16–19 | 4 bytes | 右スティックY（32-bit float、リトルエンディアン） |
| 20 | 1 byte | ボタン状態のビットフラグ |
| 21 | 1 byte | Lトリガー（0: OFF、1: ON） |
| 22 | 1 byte | 現在のチーム（0: 赤、1: 青） |

送信時のスティック値は `-1.5` ～ `1.5` に制限されます。

#### ボタン状態ビット

| ビット | 入力 |
| ---: | --- |
| 0 | Bボタン |
| 1 | Rトリガー |
| 2 | LB |
| 3 | RB |
| 4 | Lスティック押し込み |
| 5 | Rスティック押し込み |
| 6 | Sボタン（View入力に対応） |
| 7 | Aボタン |

### モード値

`PanelMode` ではパネルに次のIDが設定されています。

| モードID | パネル |
| ---: | --- |
| 0 | ControllerStatePanel |
| 1 | EarthPanel |
| 2 | SkyPanel |
| 3 | MusticaPanel |
| 4 | MapPinAreaPanel |
| 5 | NormalPanel |
| 6 | QuitPanel |

現在のモードはUDPパケットの2バイト目に含まれます。受信側でモード別の動作を行う場合は、IDの割り当てを `PanelMode.cs` と照合してください。

## トラブルシューティング

### コントローラー入力が表示されない

1. コントローラーがAndroid端末に接続されていることを確認します。
2. ControllerCheckerパネルでボタン・スティック・十字キーの表示を確認します。
3. 入力が別のボタンや軸として認識される場合は、端末・コントローラー固有の番号を確認し、ボタンマップとInputManagerの軸設定を調整します。

## 主なファイル

- `Assets/Scenes/SampleScene.unity` — 起動シーン、UIとシーン内コンポーネント設定
- `Assets/Script/ControllerInputProvider.cs` — コントローラー入力取得と入力イベント
- `Assets/Script/UdpRobotController.cs` — UDP接続、送信頻度、パケット生成
- `Assets/Script/PanelMode.cs` — パネルモードID
- `Assets/Script/ScreenSwitcher.cs` — タブとメインパネルの切り替え
- `Assets/Script/MapModeController.cs` — チーム別のマップ地点とカメラ移動
- `Assets/Script/MapPinController.cs` — マップ上のピン配置と座標表示
- `Assets/Script/InputVisalizer.cs` — コントローラー入力状態の画面表示
- `ProjectSettings/InputManager.asset` — 入力軸設定
- `Builds/Build_Android.apk` — ビルド済みAndroidアプリ