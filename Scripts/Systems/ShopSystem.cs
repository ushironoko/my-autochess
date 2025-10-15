using Godot;
using RenchinBattle.Models;
using RenchinBattle.Autoload;
using RenchinBattle.AI;
using System.Collections.Generic;

namespace RenchinBattle.Systems;

/// <summary>
/// ショップシステム
/// コマのショップ生成と購入処理
/// </summary>
public static class ShopSystem
{
    private const int ShopSize = 5; // ショップに並ぶコマの数

    private static readonly Dictionary<int, List<PieceData>> _currentShopPieces = new();

    /// <summary>
    /// 全プレイヤーのショップを生成
    /// </summary>
    public static void GenerateShopsForAllPlayers(IReadOnlyList<PlayerData> players, PieceDatabase database)
    {
        _currentShopPieces.Clear();

        foreach (var player in players)
        {
            if (player.IsAlive())
            {
                var shop = database.GetRandomPieces(ShopSize, true);
                _currentShopPieces[player.PlayerId] = shop;
            }
        }
    }

    /// <summary>
    /// プレイヤーのショップを取得
    /// </summary>
    public static List<PieceData> GetShopForPlayer(PlayerData player)
    {
        return _currentShopPieces.TryGetValue(player.PlayerId, out var shop) ? shop : new List<PieceData>();
    }

    /// <summary>
    /// コマを購入
    /// </summary>
    public static bool PurchasePiece(PlayerData player, PieceData piece)
    {
        var shop = GetShopForPlayer(player);

        if (!shop.Contains(piece))
        {
            GD.Print("エラー: ショップにないコマを購入しようとしました");
            return false;
        }

        if (!player.PurchasePiece(piece))
        {
            GD.Print("購入失敗: インベントリがいっぱいです");
            return false;
        }

        // ショップから削除
        shop.Remove(piece);

        return true;
    }

    /// <summary>
    /// ショップをリフレッシュ（追加機能）
    /// </summary>
    public static bool RefreshShop(PlayerData player, PieceDatabase database, int cost = 50)
    {
        if (player.CurrentPower < cost)
            return false;

        // TODO: PlayerDataに電力減少メソッドが必要

        var newShop = database.GetRandomPieces(ShopSize, true);
        _currentShopPieces[player.PlayerId] = newShop;

        return true;
    }

    /// <summary>
    /// AIプレイヤーのショップフェーズを実行
    /// </summary>
    public static void ExecuteAIShopPhase(PlayerData player)
    {
        if (!player.IsAI)
            return;

        var shop = GetShopForPlayer(player);
        AIPlayer.ExecuteShopPhase(player, shop);
    }
}
