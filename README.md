# レンチンバトル (Renchin Battle)

8人対戦のオートチェス形式ターン制バトルゲーム

## 技術スタック

- **エンジン**: Godot 4.4以上 (.NET版)
- **言語**: C# 12 (.NET 8.0)
- **ジャンル**: Auto Battler (オートチェス)
- **スタイル**: 関数型プログラミング（record types、静的メソッド）

## ゲーム概要

### ルール

- **プレイヤー数**: 8人（1位〜8位を決定）
- **ターン構成**: コマ購入フェーズ → 戦闘フェーズ
- **電力システム**: 初期100W、毎ターン+100W
- **勝利条件**: 最後まで生き残る

### コマシステム

- **属性**: アタック、ヘルス、種族、固有能力、要求電力
- **種族**: 野菜、肉、魚、デザート、飲み物（各5種類、計25種類）
- **シナジー**: 同種族で戦団を組むとボーナス

### 戦闘システム

- 左から順に交互攻撃
- ランダムな相手を選択
- 相互ダメージ（攻撃側も被ダメージ）
- ヘルス0で離脱

## セットアップ

### 必要なもの

1. **.NET SDK 8.0**
   - [.NET公式サイト](https://dotnet.microsoft.com/download/dotnet/8.0)からダウンロード

2. **Godot Engine 4.4以上 (.NET版)**
   - [公式サイト](https://godotengine.org/download/)から**.NET版**をダウンロード
   - ⚠️ 注意: 通常版ではなく「.NET」タブから選択

### セットアップ手順

詳細は **[SETUP_CSHARP.md](SETUP_CSHARP.md)** を参照してください。

**簡易手順:**

1. .NET SDK 8.0をインストール
2. Godot Engine (.NET版) をダウンロード
3. Godotでこのプロジェクトを開く
4. 自動ビルドが完了するのを待つ

## 開発状況

- [x] プロジェクト構造設計
- [ ] データ設計（コママスターデータ）
- [ ] コアシステム実装
- [ ] AI実装
- [ ] ショップフェーズ
- [ ] 戦闘システム
- [ ] ゲームフロー
- [ ] UI/UX
- [ ] テスト・バランス調整

## プロジェクト構造

```
レンチンバトル/
├── RenchinBattle.csproj  # C#プロジェクト
├── Scripts/              # C#ソースコード
│   ├── Models/          # データモデル（record types）
│   │   ├── PieceData.cs
│   │   └── PlayerData.cs
│   ├── Autoload/        # グローバルシングルトン
│   │   ├── SignalBus.cs
│   │   ├── PieceDatabase.cs
│   │   └── GameManager.cs
│   ├── Systems/         # ゲームシステム（静的メソッド）
│   │   ├── PowerSystem.cs
│   │   ├── SynergySystem.cs
│   │   ├── BattleSystem.cs
│   │   └── ShopSystem.cs
│   ├── AI/              # AIシステム（静的メソッド）
│   │   ├── AIEvaluator.cs
│   │   └── AIPlayer.cs
│   └── MainGameController.cs
├── scenes/              # Godotシーン（UI）
├── data/                # ゲームデータ（JSON）
│   └── pieces.json     # 25種類のコマデータ
└── project.godot
```

## ライセンス

MIT License
