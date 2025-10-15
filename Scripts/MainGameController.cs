using Godot;
using RenchinBattle.Models;
using RenchinBattle.Autoload;
using RenchinBattle.Systems;
using System.Linq;

namespace RenchinBattle;

/// <summary>
/// メインゲームコントローラー
/// ゲーム全体のフローを制御
/// </summary>
public partial class MainGameController : Node
{
    private GameManager? _gameManager;
    private PieceDatabase? _pieceDatabase;

    private float _shopPhaseTimer;
    private const float ShopPhaseDuration = 30f; // 人間プレイヤーの制限時間

    public override void _Ready()
    {
        // システムの初期化
        _gameManager = GetNode<GameManager>("/root/GameManager");
        _pieceDatabase = GetNode<PieceDatabase>("/root/PieceDatabase");

        // ゲーム開始
        _gameManager.StartGame(7); // 7人のAIと対戦

        // 最初のターンのショップフェーズを開始
        StartShopPhase();
    }

    public override void _Process(double delta)
    {
        if (_gameManager == null)
            return;

        if (_gameManager.CurrentState == GameManager.GameState.ShopPhase)
        {
            _shopPhaseTimer += (float)delta;

            // タイムアウト（自動的にショップフェーズ終了）
            if (_shopPhaseTimer >= ShopPhaseDuration)
            {
                EndShopPhaseAndStartBattle();
            }
        }
    }

    /// <summary>
    /// ショップフェーズ開始
    /// </summary>
    private void StartShopPhase()
    {
        if (_gameManager == null || _pieceDatabase == null)
            return;

        _gameManager.EnterShopPhase();
        _shopPhaseTimer = 0f;

        // 全プレイヤーのショップを生成
        ShopSystem.GenerateShopsForAllPlayers(_gameManager.AlivePlayers, _pieceDatabase);

        // AIプレイヤーのショップフェーズを実行
        foreach (var player in _gameManager.AlivePlayers)
        {
            if (player.IsAI)
            {
                ShopSystem.ExecuteAIShopPhase(player);
            }
        }

        GD.Print($"ショップフェーズ開始（制限時間: {ShopPhaseDuration}秒）");
    }

    /// <summary>
    /// 戦闘フェーズ開始
    /// </summary>
    private void StartBattlePhase()
    {
        if (_gameManager == null || _pieceDatabase == null)
            return;

        _gameManager.EnterBattlePhase();
        GD.Print("戦闘フェーズ開始");

        // 全プレイヤーの戦闘を実行
        BattleSystem.ExecuteAllBattles(_gameManager.AlivePlayers, _pieceDatabase);

        // 戦闘フェーズ終了
        EndBattlePhase();
    }

    /// <summary>
    /// 戦闘フェーズ終了
    /// </summary>
    private void EndBattlePhase()
    {
        if (_gameManager == null)
            return;

        _gameManager.EndBattlePhase();
        GD.Print("戦闘フェーズ終了");

        // 敗北者の確認と順位更新
        _gameManager.UpdateAlivePlayers();

        // ゲーム終了チェック
        if (_gameManager.AlivePlayers.Count <= 1)
        {
            EndGame();
        }
        else
        {
            // 次のターンへ
            _gameManager.StartTurn();
            StartShopPhase();
        }
    }

    /// <summary>
    /// ゲーム終了
    /// </summary>
    private void EndGame()
    {
        if (_gameManager == null)
            return;

        // 最後の生存者を1位に
        if (_gameManager.AlivePlayers.Count == 1)
        {
            var winner = _gameManager.AlivePlayers[0];
            winner.Rank = 1;
            GD.Print($"ゲーム終了！勝者: {winner.PlayerName}");
        }
        else
        {
            GD.Print("ゲーム終了（引き分け）");
        }

        // ランキングを表示
        var rankings = _gameManager.GetRankings();
        GD.Print("最終順位:");
        for (int i = 0; i < rankings.Count; i++)
        {
            var player = rankings[i];
            GD.Print($"  {i + 1}. {player.PlayerName} (HP: {player.HP})");
        }
    }

    /// <summary>
    /// ショップフェーズを終了して戦闘フェーズへ
    /// </summary>
    private void EndShopPhaseAndStartBattle()
    {
        if (_gameManager == null)
            return;

        GD.Print("ショップフェーズ タイムアウト");
        _gameManager.EndShopPhase();
        StartBattlePhase();
    }

    /// <summary>
    /// 人間プレイヤーが準備完了ボタンを押した時
    /// </summary>
    public void OnPlayerReadyButtonPressed()
    {
        if (_gameManager == null)
            return;

        GD.Print("プレイヤー準備完了");
        _gameManager.EndShopPhase();
        StartBattlePhase();
    }
}
