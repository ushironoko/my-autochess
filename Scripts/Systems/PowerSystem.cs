using Godot;
using RenchinBattle.Models;
using System.Linq;

namespace RenchinBattle.Systems;

/// <summary>
/// 電力システム
/// プレイヤーの電力管理とレンチン処理
/// 静的メソッドで純粋関数として実装
/// </summary>
public static class PowerSystem
{
    /// <summary>
    /// ターンごとの電力を計算（純粋関数）
    /// </summary>
    public static int CalculatePowerForTurn(int turn) => 100 + (turn * 100);

    /// <summary>
    /// コマをレンチンできるか確認（純粋関数）
    /// </summary>
    public static bool CanRenchin(PlayerData player, PieceData piece)
    {
        // 電力が足りるか
        if (player.CurrentPower < piece.RequiredPower)
            return false;

        // 戦団に空きがあるか
        if (player.Team.Count >= player.MaxTeamSize)
            return false;

        // インベントリにコマがあるか
        if (!player.Inventory.Contains(piece))
            return false;

        return true;
    }

    /// <summary>
    /// コマをレンチン
    /// </summary>
    public static bool RenchinPiece(PlayerData player, PieceData piece)
    {
        if (!CanRenchin(player, piece))
            return false;

        return player.RenchinPiece(piece);
    }

    /// <summary>
    /// 戦団からコマを削除（電力を返却）
    /// </summary>
    public static void UnrenchinPiece(PlayerData player, PieceData piece)
    {
        if (!player.Team.Contains(piece))
            return;

        player.RemoveFromTeam(piece);
    }

    /// <summary>
    /// コマを売却
    /// </summary>
    public static void SellPiece(PlayerData player, PieceData piece)
    {
        if (!player.Inventory.Contains(piece))
            return;

        // 電力の50%を返却
        // TODO: PlayerDataに売却メソッドを追加する必要がある
    }
}
