# レンチンバトル - プロジェクト概要

## 🎮 ゲーム概要

8人対戦のオートチェス形式ターン制バトルゲーム「レンチンバトル」

## ✅ 実装完了状況

### Phase 1-7: ゲームロジック（100%完了）

すべて**C# 12 (.NET 8.0)**で実装:

- ✅ データモデル（record types使用）
- ✅ コアシステム（GameManager, SignalBus, PieceDatabase）
- ✅ AIシステム（Easy/Normal/Hard 3難易度）
- ✅ 戦闘システム（シナジー計算、相互ダメージ）
- ✅ ショップシステム（ランダム生成、購入、レンチン）
- ✅ 電力管理システム（ターンごとの電力計算）
- ✅ ゲームフロー統合

### Phase 8-9: UI/テスト（未実装）

- ⬜ UIシーンの作成（Godotエディタで作成）
- ⬜ テストプレイ・バランス調整

## 📊 実装統計

- **C#ファイル数**: 12ファイル
- **総行数**: 約2,500行
- **コマ数**: 25種類（5種族）
- **AI難易度**: 3種類

## 🏗️ アーキテクチャ

### 設計原則

- **関数型プログラミング**: 純粋関数を多用
- **不変データ**: record typesで不変データ構造
- **静的メソッド**: ビジネスロジックは静的メソッドで実装
- **型安全**: Nullable有効、LINQで安全なコレクション操作

### 主要コンポーネント

```
┌─────────────────┐
│ MainGameController │ ← ゲームフロー制御
└─────────────────┘
         │
    ┌────┴────┐
    ▼         ▼
┌─────────┐ ┌──────────┐
│GameManager│ │SignalBus  │ ← Autoload（シングルトン）
└─────────┘ └──────────┘
         │
    ┌────┴────────────┐
    ▼                 ▼
┌──────────┐    ┌─────────┐
│Systems    │    │AI       │ ← 静的メソッド群
│- Battle   │    │- Evaluator│
│- Shop     │    │- Player  │
│- Synergy  │    └─────────┘
│- Power    │
└──────────┘
         │
    ┌────┴────┐
    ▼         ▼
┌─────────┐ ┌──────────┐
│PieceData │ │PlayerData │ ← データモデル
│(record)  │ │(class)    │
└─────────┘ └──────────┘
```

## 🎯 技術的ハイライト

### 1. record typesによる不変データ

```csharp
public record PieceData
{
    public int Attack { get; init; }
    public int Health { get; init; }

    // with式で部分更新
    public PieceData TakeDamage(int damage) => this with
    {
        CurrentHealth = Math.Max(0, CurrentHealth - damage)
    };
}
```

### 2. 純粋関数によるロジック

```csharp
public static class BattleSystem
{
    // 純粋関数: 副作用なし
    public static int CalculateDamage(PieceData piece) =>
        piece.Attack * 2;

    // 新しいインスタンスを返す
    public static (PieceData, PieceData) ExecuteAttack(
        PieceData attacker, 
        PieceData target)
    {
        var newTarget = target.TakeDamage(attacker.Attack);
        var newAttacker = attacker.TakeDamage(target.Attack);
        return (newAttacker, newTarget);
    }
}
```

### 3. LINQによる関数型スタイル

```csharp
// AI評価: スコアリング→ソート→上位選択
var scoredPieces = shopPieces
    .Select(piece => (Piece: piece, Score: EvaluatePiece(piece, player)))
    .OrderByDescending(x => x.Score)
    .Take(3)
    .ToList();
```

## 📝 コマデータ例

```json
{
  "id": "meat_wagyu",
  "name": "和牛",
  "race": "meat",
  "attack": 120,
  "health": 220,
  "required_power": 290,
  "rarity": "epic",
  "ability": "全肉のクリティカル率+25%、クリティカルダメージ2倍"
}
```

**5種族 × 5コマ = 計25種類**:
- 野菜: ニンジン、ブロッコリー、ジャガイモ、トウモロコシ、カボチャ
- 肉: チキン、ポーク、ビーフ、ラム、和牛
- 魚: エビ、サーモン、イカ、マグロ、ウナギ
- デザート: プリン、アイスクリーム、ケーキ、クッキー、ティラミス
- 飲み物: コーヒー、お茶、ジュース、スムージー、シャンパン

## 🤖 AI実装詳細

### Easy AI
- ランダムに購入
- 電力の50%以上残っていれば購入検討
- シナジーを考慮しない

### Normal AI
- 電力効率重視
- スコアが100以上のコマを3つまで購入
- シナジーを標準的に考慮

### Hard AI
- 総合最適化
- 貪欲法で最適な組み合わせ選択
- シナジーを2倍重視

## 📈 次のステップ

1. **Godot .NET版をインストール**
   - [SETUP_CSHARP.md](SETUP_CSHARP.md)参照

2. **プロジェクトを開く**
   - Godot (.NET版)でproject.godotを開く

3. **UIシーンを作成**
   - ショップパネル
   - 戦団表示
   - 戦闘画面

4. **テストプレイ**
   - F5でゲーム起動
   - コンソールで戦闘ログ確認

## 📚 参考資料

- [C# 12の新機能](https://learn.microsoft.com/ja-jp/dotnet/csharp/whats-new/csharp-12)
- [Godot C#ドキュメント](https://docs.godotengine.org/ja/4.x/tutorials/scripting/c_sharp/index.html)
- [関数型C#プログラミング](https://learn.microsoft.com/ja-jp/dotnet/csharp/programming-guide/concepts/linq/)

