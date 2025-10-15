# レンチンバトル - C#セットアップガイド

## 🎯 完了した実装

✅ **全てC#で実装完了**

- データモデル（record types使用）
- コアシステム（Autoload）
- AIシステム（静的メソッド）
- 戦闘・ショップシステム
- ゲームフロー統合

## 📦 必要な環境

### 1. .NET SDK 8.0のインストール

#### Ubuntu/WSL

```bash
# Microsoft パッケージリポジトリを追加
wget https://packages.microsoft.com/config/ubuntu/$(lsb_release -rs)/packages-microsoft-prod.deb -O packages-microsoft-prod.deb
sudo dpkg -i packages-microsoft-prod.deb
rm packages-microsoft-prod.deb

# .NET SDK 8.0をインストール
sudo apt-get update
sudo apt-get install -y dotnet-sdk-8.0

# インストール確認
dotnet --version
# 出力例: 8.0.xxx
```

#### Windows

1. [.NET公式サイト](https://dotnet.microsoft.com/download/dotnet/8.0)にアクセス
2. **.NET 8.0 SDK** (x64) をダウンロード
3. インストーラーを実行
4. コマンドプロンプトで確認: `dotnet --version`

#### macOS

```bash
# Homebrewを使用
brew install dotnet@8

# または公式サイトからインストーラーをダウンロード
```

### 2. Godot Engine (.NET版) のインストール

**重要**: 通常のGodotではなく、**.NET対応版**をインストールする必要があります。

#### ダウンロード

1. [Godot公式ダウンロードページ](https://godotengine.org/download/)にアクセス
2. **「.NET版」** を選択（タブで切り替え）
3. **Godot Engine 4.4 (.NET)** をダウンロード

#### Ubuntu/WSL

```bash
# ダウンロードしたファイルを展開
unzip Godot_v4.4-stable_mono_linux_x86_64.zip

# 実行権限を付与
chmod +x Godot_v4.4-stable_mono_linux_x86_64

# 実行（オプション: PATHに追加）
./Godot_v4.4-stable_mono_linux_x86_64
```

#### Windows

1. ダウンロードしたZIPファイルを展開
2. `Godot_v4.4-stable_mono_win64.exe` を実行

## 🚀 プロジェクトのセットアップ

### 1. プロジェクトを開く

1. Godot Engine (.NET版) を起動
2. 「プロジェクトをインポート」をクリック
3. このディレクトリの `project.godot` を選択
4. 「インポートして編集」をクリック

### 2. 初回ビルド

プロジェクトを開くと、Godotが自動的に:
- C#プロジェクトをビルド
- `.godot/mono/` ディレクトリを作成
- 必要なアセンブリを生成

**ビルドが自動で始まらない場合:**
- メニュー → プロジェクト → ツール → C# → ビルド

### 3. Autoloadの確認

以下が自動ロードされていることを確認:

- `SignalBus` → `res://Scripts/Autoload/SignalBus.cs`
- `PieceDatabase` → `res://Scripts/Autoload/PieceDatabase.cs`
- `GameManager` → `res://Scripts/Autoload/GameManager.cs`

確認方法: メニュー → プロジェクト → プロジェクト設定 → Autoload

## 📁 C#プロジェクト構造

```
レンチンバトル/
├── RenchinBattle.csproj      # C#プロジェクトファイル
├── Scripts/
│   ├── Models/               # データモデル（record types）
│   │   ├── PieceData.cs     # コマデータ（不変）
│   │   └── PlayerData.cs    # プレイヤーデータ
│   ├── Autoload/            # グローバルシングルトン
│   │   ├── SignalBus.cs     # イベントバス
│   │   ├── PieceDatabase.cs # コマDB
│   │   └── GameManager.cs   # ゲーム管理
│   ├── Systems/             # ゲームシステム（静的メソッド）
│   │   ├── PowerSystem.cs   # 電力管理
│   │   ├── SynergySystem.cs # シナジー計算
│   │   ├── BattleSystem.cs  # 戦闘
│   │   └── ShopSystem.cs    # ショップ
│   ├── AI/                  # AIシステム（静的メソッド）
│   │   ├── AIEvaluator.cs   # スコアリング
│   │   └── AIPlayer.cs      # AI行動
│   └── MainGameController.cs # メインコントローラー
├── data/
│   └── pieces.json          # コマデータ
└── project.godot
```

## 🧪 動作確認

### コンソールで確認

1. Godotエディタで F5 キーを押してゲーム起動
2. **出力タブ**（エディタ下部）を確認
3. 以下のようなログが表示されるはず:

```
コマデータ読み込み完了: 25種類
ゲーム開始: プレイヤー数 = 8
ターン 1 開始
ショップフェーズ開始（制限時間: 30秒）
戦闘フェーズ開始
...
```

### エラーが出た場合

#### エラー: "CS0246: 型または名前空間の名前 'Godot' が見つかりませんでした"

→ C#プロジェクトがビルドされていません
- メニュー → プロジェクト → ツール → C# → ビルド

#### エラー: "The .NET SDK cannot be located"

→ .NET SDK 8.0がインストールされていません
- 上記の「.NET SDK 8.0のインストール」を実行

#### エラー: "pieces.json が見つかりません"

→ data/pieces.jsonが正しい位置にあるか確認

## 🎨 C#のコーディングスタイル

このプロジェクトでは以下のスタイルを採用:

### ✅ 採用している手法

- **record types**: 不変データ（PieceData）
- **静的メソッド**: ロジックを純粋関数として実装
- **with式**: レコードの部分更新
- **LINQ**: コレクション操作
- **パターンマッチング**: switch式

### 📝 コード例

```csharp
// record typeで不変データ
public record PieceData
{
    public string Name { get; init; } = "";
    public int Attack { get; init; }

    // with式で部分更新
    public PieceData TakeDamage(int damage) => this with
    {
        CurrentHealth = Math.Max(0, CurrentHealth - damage)
    };
}

// 静的メソッドで純粋関数
public static class BattleSystem
{
    public static int CalculateDamage(PieceData piece) =>
        piece.Attack * 2;
}
```

## 🔧 開発ツール（オプション）

### Visual Studio Code

C#開発に推奨:

```bash
# VS Code用の拡張機能
code --install-extension ms-dotnettools.csharp
code --install-extension ms-dotnettools.csdevkit
```

### JetBrains Rider

Godot C#開発に最適化されたIDE（有料）:
- [Rider公式サイト](https://www.jetbrains.com/rider/)

## 📚 次のステップ

1. **UIシーンの作成** - GodotエディタでUI作成
2. **テストプレイ** - F5でゲーム実行
3. **バランス調整** - `data/pieces.json`を編集

## 🐛 トラブルシューティング

### ビルドエラーが出る

```bash
# プロジェクトをクリーンビルド
dotnet clean
dotnet build
```

### Godotエディタが重い

→ C#のホットリロードが原因の可能性
- 設定 → エディタ → 「Enable C# Hot Reload」をオフ

### Git管理

`.gitignore`に以下を追加済み:

```
.godot/
*.import
.mono/
*.csproj.user
bin/
obj/
```

## 📖 参考リンク

- [Godot C#公式ドキュメント](https://docs.godotengine.org/ja/4.x/tutorials/scripting/c_sharp/index.html)
- [C# 12の新機能](https://learn.microsoft.com/ja-jp/dotnet/csharp/whats-new/csharp-12)
- [.NET 8公式ドキュメント](https://learn.microsoft.com/ja-jp/dotnet/core/whats-new/dotnet-8)

---

**質問・問題があれば、遠慮なく聞いてください！**
