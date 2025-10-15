# レンチンバトル - セットアップガイド

## 現在の実装状況

✅ **完了した項目:**

- Phase 1: プロジェクト構造とGit設定
- Phase 2: コマのマスターデータ（25種類のコマ、5種族）
- Phase 3: コアシステム（GameManager, SignalBus, PieceDatabase）
- Phase 4: AIシステム（Easy/Normal/Hard難易度）
- Phase 5: ショップロジック
- Phase 6: 戦闘システム（シナジー計算含む）
- Phase 7: ゲームフロー統合

🚧 **未完了の項目:**

- Phase 8: UI実装（Godotシーンの作成）
- Phase 9: テスト・バランス調整

## 次のステップ: Godotでプロジェクトを開く

### 1. Godotのインストール

1. [Godot公式サイト](https://godotengine.org/)にアクセス
2. **Godot Engine 4.4以上**をダウンロード
3. インストール/解凍して実行

### 2. プロジェクトを開く

1. Godot Engineを起動
2. 「プロジェクトをインポート」をクリック
3. このディレクトリの`project.godot`を選択
4. 「インポートして編集」をクリック

### 3. Autoloadの確認

プロジェクト設定で以下が自動ロードされていることを確認:

- `SignalBus` - グローバルイベント通知
- `PieceDatabase` - コマデータ管理
- `GameManager` - ゲーム状態管理

確認方法:
- メニュー → プロジェクト → プロジェクト設定 → Autoload

### 4. UIシーンの作成（必須）

以下のシーンを作成する必要があります:

#### 4.1 メインゲームシーン

`scenes/main/main_game.tscn`を作成:

```
Node2D (root)
├── MainGameController (script: main_game_controller.gd)
├── UI
│   ├── ShopPanel
│   │   ├── ShopTitle (Label)
│   │   ├── ShopItemsContainer (HBoxContainer)
│   │   └── ReadyButton (Button)
│   ├── TeamPanel
│   │   ├── TeamTitle (Label)
│   │   └── TeamSlotsContainer (HBoxContainer)
│   ├── InfoPanel
│   │   ├── TurnLabel (Label)
│   │   ├── PowerLabel (Label)
│   │   └── HPLabel (Label)
│   └── BattleLog (RichTextLabel)
```

#### 4.2 コマ表示UI

`scenes/pieces/piece_card.tscn`を作成:

- PieceDataを表示するカード
- 名前、種族、アタック、ヘルス、電力を表示

#### 4.3 戦闘フィールド

`scenes/battle/battle_view.tscn`を作成:

- 自分と相手の戦団を表示
- 戦闘アニメーション

## 5. 動作確認

### テスト実行

1. Godotエディタで F5 キーを押す
2. ゲームが起動し、AIプレイヤー7人と対戦開始
3. コンソールに戦闘ログが表示される

### 確認ポイント

- [ ] ショップに5つのコマが表示される
- [ ] AIが自動的にコマを購入・レンチンする
- [ ] 戦闘が自動実行される
- [ ] ターンが進行する
- [ ] 順位が更新される

## 6. 開発用のテストスクリプト

`scripts/test_game.gd`を作成して、ロジックのみをテスト可能:

```gdscript
extends Node

func _ready():
	# ゲーム開始
	GameManager.start_game(7)

	# 各システムのテスト
	test_shop_system()
	test_battle_system()

func test_shop_system():
	var player = GameManager.get_human_player()
	var shop = PieceDatabase.get_random_pieces(5)
	print("ショップ: ", shop)

func test_battle_system():
	# テストコード
	pass
```

## トラブルシューティング

### エラー: "pieces.json が見つかりません"

→ `data/pieces.json`が正しい位置にあるか確認

### エラー: "Autoloadが見つかりません"

→ プロジェクト設定のAutoloadタブで手動で追加:
- SignalBus: `res://scripts/autoload/signal_bus.gd`
- PieceDatabase: `res://scripts/autoload/piece_database.gd`
- GameManager: `res://scripts/autoload/game_manager.gd`

### UIが表示されない

→ `scenes/main/main_game.tscn`を作成し、MainGameControllerスクリプトをアタッチ

## 次のフェーズ: UI実装の詳細

UI実装の詳細は `docs/UI_IMPLEMENTATION.md` を参照してください（作成予定）。

## 参考資料

- [Godot公式ドキュメント](https://docs.godotengine.org/)
- [GDScript言語ガイド](https://docs.godotengine.org/ja/4.x/tutorials/scripting/gdscript/gdscript_basics.html)
- [Godotのシグナル](https://docs.godotengine.org/ja/4.x/getting_started/step_by_step/signals.html)
