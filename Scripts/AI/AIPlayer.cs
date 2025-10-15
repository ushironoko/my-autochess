using Godot;
using RenchinBattle.Models;
using RenchinBattle.Systems;
using System.Collections.Generic;
using System.Linq;

namespace RenchinBattle.AI;

/// <summary>
/// AIプレイヤー
/// ショップフェーズでの購入・レンチン判断を自動実行
/// </summary>
public static class AIPlayer
{
    /// <summary>
    /// ショップフェーズの行動を実行
    /// </summary>
    public static void ExecuteShopPhase(PlayerData player, List<PieceData> shopPieces)
    {
        if (!player.IsAI)
            return;

        // 難易度に応じて行動
        switch (player.AIDifficulty)
        {
            case "easy":
                ExecuteEasyStrategy(player, shopPieces);
                break;
            case "normal":
                ExecuteNormalStrategy(player, shopPieces);
                break;
            case "hard":
                ExecuteHardStrategy(player, shopPieces);
                break;
        }
    }

    /// <summary>
    /// Easy AI: ランダムに購入
    /// </summary>
    private static void ExecuteEasyStrategy(PlayerData player, List<PieceData> shopPieces)
    {
        // シャッフルしてランダムに購入
        var shuffled = shopPieces.ToList();
        shuffled.Shuffle();

        foreach (var piece in shuffled)
        {
            // 電力の50%以上残っていれば購入を検討
            if (player.CurrentPower >= piece.RequiredPower && GD.Randf() > 0.5f)
            {
                TryPurchaseAndRenchin(player, piece);
            }
        }
    }

    /// <summary>
    /// Normal AI: 電力効率重視
    /// </summary>
    private static void ExecuteNormalStrategy(PlayerData player, List<PieceData> shopPieces)
    {
        var scoredPieces = AIEvaluator.EvaluateShopPieces(shopPieces, player, "normal");

        // 上位3つまで購入を検討
        var purchaseCount = 0;
        foreach (var (piece, score) in scoredPieces)
        {
            if (purchaseCount >= 3)
                break;

            // スコアが一定以上なら購入
            if (score > 100f)
            {
                if (TryPurchaseAndRenchin(player, piece))
                    purchaseCount++;
            }
        }
    }

    /// <summary>
    /// Hard AI: 総合最適化
    /// </summary>
    private static void ExecuteHardStrategy(PlayerData player, List<PieceData> shopPieces)
    {
        var scoredPieces = AIEvaluator.EvaluateShopPieces(shopPieces, player, "hard");

        // 最適な組み合わせを検討
        OptimizeTeamComposition(player, scoredPieces);
    }

    /// <summary>
    /// チーム編成を最適化
    /// </summary>
    private static void OptimizeTeamComposition(
        PlayerData player,
        List<(PieceData Piece, float Score)> scoredPieces)
    {
        var budget = player.CurrentPower;
        var selectedPieces = new List<PieceData>();

        // 貪欲法で最適な組み合わせを選択
        foreach (var (piece, _) in scoredPieces)
        {
            if (piece.RequiredPower <= budget)
            {
                selectedPieces.Add(piece);
                budget -= piece.RequiredPower;

                // チームサイズの上限チェック
                if (player.Team.Count + selectedPieces.Count >= player.MaxTeamSize)
                    break;
            }
        }

        // 選択したコマを購入・レンチン
        foreach (var piece in selectedPieces)
        {
            TryPurchaseAndRenchin(player, piece);
        }
    }

    /// <summary>
    /// コマを購入してレンチンを試行
    /// </summary>
    private static bool TryPurchaseAndRenchin(PlayerData player, PieceData piece)
    {
        // 購入
        if (!player.PurchasePiece(piece))
            return false;

        // すぐにレンチンを試行
        if (PowerSystem.CanRenchin(player, piece))
        {
            return PowerSystem.RenchinPiece(player, piece);
        }

        return true;
    }
}

/// <summary>
/// Listのシャッフル拡張メソッド
/// </summary>
public static class ListExtensions
{
    public static void Shuffle<T>(this List<T> list)
    {
        var n = list.Count;
        while (n > 1)
        {
            n--;
            var k = (int)(GD.Randi() % (n + 1));
            (list[k], list[n]) = (list[n], list[k]);
        }
    }
}
