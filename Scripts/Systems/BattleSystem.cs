using Godot;
using RenchinBattle.Models;
using RenchinBattle.Autoload;
using RenchinBattle.AI;
using System;
using System.Collections.Generic;
using System.Linq;

namespace RenchinBattle.Systems;

/// <summary>
/// 戦闘システム
/// プレイヤー間の戦闘シミュレーション
/// </summary>
public static class BattleSystem
{
    /// <summary>
    /// 全プレイヤーの対戦を実行
    /// </summary>
    public static void ExecuteAllBattles(IReadOnlyList<PlayerData> players, PieceDatabase database)
    {
        var alivePlayers = players.Where(p => p.IsAlive() && p.Team.Count > 0).ToList();

        // ペアリング（ラウンドロビン風）
        var pairs = CreateBattlePairs(alivePlayers);

        // 各ペアで戦闘実行
        foreach (var (player1, player2) in pairs)
        {
            ExecuteBattle(player1, player2, database);
        }

        // 戦闘がなかったプレイヤーは自動的に小ダメージ
        foreach (var player in alivePlayers)
        {
            if (player.IsAlive() && !WasInBattle(player, pairs))
            {
                player.TakeDamage(5);
            }
        }
    }

    /// <summary>
    /// 戦闘ペアを作成（純粋関数）
    /// </summary>
    private static List<(PlayerData, PlayerData)> CreateBattlePairs(List<PlayerData> players)
    {
        var pairs = new List<(PlayerData, PlayerData)>();
        var available = new List<PlayerData>(players);

        // シャッフル
        available.Shuffle();

        while (available.Count >= 2)
        {
            var p1 = available[0];
            available.RemoveAt(0);
            var p2 = available[0];
            available.RemoveAt(0);
            pairs.Add((p1, p2));
        }

        return pairs;
    }

    /// <summary>
    /// プレイヤーが戦闘に参加したか確認（純粋関数）
    /// </summary>
    private static bool WasInBattle(PlayerData player, List<(PlayerData, PlayerData)> pairs)
    {
        return pairs.Any(pair => pair.Item1 == player || pair.Item2 == player);
    }

    /// <summary>
    /// 2人のプレイヤー間で戦闘を実行
    /// </summary>
    public static PlayerData ExecuteBattle(PlayerData player1, PlayerData player2, PieceDatabase database)
    {
        GD.Print($"戦闘開始: {player1.PlayerName} vs {player2.PlayerName}");

        // 戦団を準備
        var team1 = PrepareTeam(player1.Team, database);
        var team2 = PrepareTeam(player2.Team, database);

        // 戦闘シミュレーション
        var winner = SimulateBattle(team1, team2);

        // 結果を記録
        var player1Won = winner == 1;
        var damage = CalculateDamage(player1Won ? team1 : team2);

        if (player1Won)
        {
            player1.RecordBattleResult(true, 0);
            player2.RecordBattleResult(false, damage);
            GD.Print($"戦闘終了: {player1.PlayerName} の勝利");
            return player1;
        }
        else
        {
            player1.RecordBattleResult(false, damage);
            player2.RecordBattleResult(true, 0);
            GD.Print($"戦闘終了: {player2.PlayerName} の勝利");
            return player2;
        }
    }

    /// <summary>
    /// 戦団を戦闘用に準備
    /// </summary>
    private static List<PieceData> PrepareTeam(IReadOnlyList<PieceData> team, PieceDatabase database)
    {
        var prepared = team.Select(p => p.DuplicateForBattle()).ToList();
        return SynergySystem.ApplySynergies(prepared, database);
    }

    /// <summary>
    /// 戦闘シミュレーション
    /// </summary>
    private static int SimulateBattle(List<PieceData> team1, List<PieceData> team2)
    {
        var turn = 0;
        const int maxTurns = 100; // 無限ループ防止

        while (turn < maxTurns)
        {
            // チーム1の攻撃
            if (team1.Count > 0 && team2.Count > 0)
                TeamAttack(team1, team2);

            // チーム2の攻撃
            if (team2.Count > 0 && team1.Count > 0)
                TeamAttack(team2, team1);

            // 戦闘終了チェック
            if (team1.Count == 0)
                return 2; // チーム2の勝利

            if (team2.Count == 0)
                return 1; // チーム1の勝利

            turn++;
        }

        // 最大ターン到達時は残りHPで判定
        var team1Hp = GetTotalHealth(team1);
        var team2Hp = GetTotalHealth(team2);

        return team1Hp > team2Hp ? 1 : 2;
    }

    /// <summary>
    /// チーム全体の攻撃
    /// </summary>
    private static void TeamAttack(List<PieceData> attackers, List<PieceData> defenders)
    {
        var attackersCopy = new List<PieceData>(attackers);

        foreach (var attacker in attackersCopy)
        {
            if (!attacker.IsAlive())
                continue;

            if (defenders.Count == 0)
                break;

            // ランダムな敵を選択
            var targetIndex = (int)(GD.Randi() % defenders.Count);
            var target = defenders[targetIndex];

            // 攻撃実行
            var (newAttacker, newTarget) = ExecuteAttack(attacker, target);

            // リストを更新
            var attackerIndex = attackers.IndexOf(attacker);
            if (attackerIndex >= 0)
                attackers[attackerIndex] = newAttacker;

            defenders[targetIndex] = newTarget;

            // 倒れた敵を削除
            defenders.RemoveAll(p => !p.IsAlive());

            // 倒れた攻撃者も削除
            if (!newAttacker.IsAlive())
            {
                attackers.RemoveAll(p => !p.IsAlive());
            }
        }
    }

    /// <summary>
    /// 攻撃実行（純粋関数）
    /// </summary>
    private static (PieceData Attacker, PieceData Target) ExecuteAttack(PieceData attacker, PieceData target)
    {
        // 回避判定
        if (GD.Randf() < target.EvasionRate)
        {
            GD.Print($"{attacker.Name} の攻撃を {target.Name} が回避！");
            return (attacker, target);
        }

        // クリティカル判定
        var isCrit = GD.Randf() < attacker.CritRate;
        var damageMultiplier = isCrit ? 2.0f : 1.0f;

        // ダメージ計算
        var damage = (int)(attacker.GetTotalAttack() * damageMultiplier);
        var newTarget = target.TakeDamage(damage);

        GD.Print($"{attacker.Name} が {target.Name} に {damage} ダメージ{(isCrit ? " (クリティカル！)" : "")}");

        // 相互ダメージ（攻撃者も被ダメージ）
        var counterDamage = target.GetTotalAttack();
        var newAttacker = attacker.TakeDamage(counterDamage);
        GD.Print($"  → 反撃: {attacker.Name} が {counterDamage} ダメージ");

        // 倒されたか確認
        if (!newTarget.IsAlive())
        {
            GD.Print($"  {target.Name} が倒れた！");
        }

        if (!newAttacker.IsAlive())
        {
            GD.Print($"  {attacker.Name} が倒れた！");
        }

        return (newAttacker, newTarget);
    }

    /// <summary>
    /// チームの合計HPを計算（純粋関数）
    /// </summary>
    private static int GetTotalHealth(List<PieceData> team)
    {
        return team.Sum(p => p.CurrentHealth);
    }

    /// <summary>
    /// 敗北者へのダメージを計算（純粋関数）
    /// </summary>
    private static int CalculateDamage(List<PieceData> survivingTeam)
    {
        var damage = survivingTeam.Count * 5;
        damage += survivingTeam.Sum(p => p.CurrentHealth / 10);
        return damage;
    }
}
