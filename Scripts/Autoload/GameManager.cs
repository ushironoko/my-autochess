using Godot;
using RenchinBattle.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace RenchinBattle.Autoload;

/// <summary>
/// ゲームマネージャー
/// ゲーム全体の状態、プレイヤー、ターン進行を管理
/// </summary>
public partial class GameManager : Node
{
    public enum GameState
    {
        Menu,
        ShopPhase,
        BattlePhase,
        GameOver
    }

    public GameState CurrentState { get; private set; } = GameState.Menu;
    public int CurrentTurn { get; private set; }

    private readonly List<PlayerData> _players = new();
    public IReadOnlyList<PlayerData> Players => _players.AsReadOnly();

    private PlayerData? _humanPlayer;
    public PlayerData? HumanPlayer => _humanPlayer;

    private List<PlayerData> _alivePlayers = new();
    public IReadOnlyList<PlayerData> AlivePlayers => _alivePlayers.AsReadOnly();

    private const int MaxPlayers = 8;

    /// <summary>
    /// ゲーム開始
    /// </summary>
    public void StartGame(int numAIPlayers = 7)
    {
        _players.Clear();
        _alivePlayers.Clear();
        CurrentTurn = 0;

        // 人間プレイヤーを作成
        _humanPlayer = new PlayerData(0, "あなた", false);
        _players.Add(_humanPlayer);
        _alivePlayers.Add(_humanPlayer);

        // AIプレイヤーを作成
        for (int i = 0; i < numAIPlayers; i++)
        {
            var aiDifficulty = GetRandomAIDifficulty();
            var aiPlayer = new PlayerData(i + 1, $"AI {i + 1}", true, aiDifficulty);
            _players.Add(aiPlayer);
            _alivePlayers.Add(aiPlayer);
        }

        GD.Print($"ゲーム開始: プレイヤー数 = {_players.Count}");
        StartTurn();
    }

    /// <summary>
    /// AIの難易度をランダムに決定（純粋関数風）
    /// </summary>
    private static string GetRandomAIDifficulty()
    {
        var rand = GD.Randf();
        return rand switch
        {
            < 0.3f => "easy",
            < 0.7f => "normal",
            _ => "hard"
        };
    }

    /// <summary>
    /// ターン開始
    /// </summary>
    public void StartTurn()
    {
        CurrentTurn++;

        // 各プレイヤーのターンを進める
        foreach (var player in _alivePlayers)
        {
            player.NextTurn();
        }

        GD.Print($"ターン {CurrentTurn} 開始");
    }

    /// <summary>
    /// ショップフェーズ開始
    /// </summary>
    public void EnterShopPhase()
    {
        CurrentState = GameState.ShopPhase;
        GD.Print("ショップフェーズ開始");
    }

    /// <summary>
    /// ショップフェーズ終了
    /// </summary>
    public void EndShopPhase()
    {
        GD.Print("ショップフェーズ終了");
    }

    /// <summary>
    /// 戦闘フェーズ開始
    /// </summary>
    public void EnterBattlePhase()
    {
        CurrentState = GameState.BattlePhase;
        GD.Print("戦闘フェーズ開始");
    }

    /// <summary>
    /// 戦闘フェーズ終了
    /// </summary>
    public void EndBattlePhase()
    {
        GD.Print("戦闘フェーズ終了");
    }

    /// <summary>
    /// ゲーム終了チェック
    /// </summary>
    private bool CheckGameOver()
    {
        UpdateAlivePlayers();
        return _alivePlayers.Count <= 1;
    }

    /// <summary>
    /// 生存プレイヤーリストを更新
    /// </summary>
    public void UpdateAlivePlayers()
    {
        var newAlivePlayers = _players.Where(p => p.IsAlive()).ToList();

        // 新たに敗北したプレイヤーの順位を設定
        foreach (var player in _alivePlayers)
        {
            if (!newAlivePlayers.Contains(player) && player.Rank == 0)
            {
                var remaining = newAlivePlayers.Count;
                player.Rank = remaining + 1;
                GD.Print($"プレイヤー敗北: {player.PlayerName} 順位: {player.Rank}");
            }
        }

        _alivePlayers = newAlivePlayers;
    }

    /// <summary>
    /// ゲーム終了
    /// </summary>
    private void EndGame()
    {
        CurrentState = GameState.GameOver;

        // 最後の生存者を1位に
        if (_alivePlayers.Count == 1)
        {
            var winner = _alivePlayers[0];
            winner.Rank = 1;
            GD.Print($"ゲーム終了！勝者: {winner.PlayerName}");
        }
        else
        {
            GD.Print("ゲーム終了（引き分け）");
        }
    }

    /// <summary>
    /// 現在のランキングを取得
    /// </summary>
    public List<PlayerData> GetRankings()
    {
        var ranked = _players.ToList();
        ranked.Sort((a, b) =>
        {
            // まず生存者を優先
            if (a.IsAlive() != b.IsAlive())
                return b.IsAlive() ? 1 : -1;

            // 順位がある場合は順位で
            if (a.Rank > 0 && b.Rank > 0)
                return a.Rank.CompareTo(b.Rank);

            // HPが多い方が上位
            return b.HP.CompareTo(a.HP);
        });
        return ranked;
    }
}
