using Godot;
using System;
using System.Collections.Generic;
using System.Linq;

namespace RenchinBattle.Models;

/// <summary>
/// プレイヤーのデータ
/// </summary>
public class PlayerData
{
    public int PlayerId { get; }
    public string PlayerName { get; }
    public bool IsAI { get; }
    public string AIDifficulty { get; } // "easy", "normal", "hard"

    // ゲーム状態（可変）
    public int HP { get; private set; }
    public int MaxHP { get; }
    public int CurrentPower { get; private set; }
    public int Turn { get; private set; }
    public int Rank { get; set; }
    public int Wins { get; private set; }
    public int Losses { get; private set; }

    // 戦団（最大8体）
    private readonly List<PieceData> _team = new();
    public IReadOnlyList<PieceData> Team => _team.AsReadOnly();
    public int MaxTeamSize { get; } = 8;

    // インベントリ（レンチン待ち）
    private readonly List<PieceData> _inventory = new();
    public IReadOnlyList<PieceData> Inventory => _inventory.AsReadOnly();

    public PlayerData(int id, string name, bool isAI = false, string difficulty = "normal")
    {
        PlayerId = id;
        PlayerName = name;
        IsAI = isAI;
        AIDifficulty = difficulty;
        MaxHP = 100;
        ResetGameState();
    }

    /// <summary>
    /// ゲーム状態をリセット
    /// </summary>
    public void ResetGameState()
    {
        HP = MaxHP;
        CurrentPower = 100;
        Turn = 1;
        Rank = 0;
        Wins = 0;
        Losses = 0;
        _team.Clear();
        _inventory.Clear();
    }

    /// <summary>
    /// ターン開始時の電力更新
    /// </summary>
    public void UpdatePowerForTurn()
    {
        CurrentPower = 100 + (Turn * 100);
    }

    /// <summary>
    /// コマを購入（インベントリに追加）
    /// </summary>
    public bool PurchasePiece(PieceData piece)
    {
        if (_inventory.Count >= 10) // インベントリ上限
            return false;

        _inventory.Add(piece);
        return true;
    }

    /// <summary>
    /// コマをレンチン（戦団に追加）
    /// </summary>
    public bool RenchinPiece(PieceData piece)
    {
        if (_team.Count >= MaxTeamSize)
            return false;

        if (CurrentPower < piece.RequiredPower)
            return false;

        if (!_inventory.Contains(piece))
            return false;

        CurrentPower -= piece.RequiredPower;
        _inventory.Remove(piece);
        _team.Add(piece);
        return true;
    }

    /// <summary>
    /// 戦団からコマを削除
    /// </summary>
    public void RemoveFromTeam(PieceData piece)
    {
        if (_team.Remove(piece))
        {
            CurrentPower += piece.RequiredPower;
        }
    }

    /// <summary>
    /// ダメージを受ける
    /// </summary>
    public void TakeDamage(int damage)
    {
        HP = Math.Max(0, HP - damage);
    }

    /// <summary>
    /// 生存確認（純粋関数）
    /// </summary>
    public bool IsAlive() => HP > 0;

    /// <summary>
    /// 戦闘結果を記録
    /// </summary>
    public void RecordBattleResult(bool won, int damageTaken = 0)
    {
        if (won)
            Wins++;
        else
        {
            Losses++;
            TakeDamage(damageTaken);
        }
    }

    /// <summary>
    /// 次のターンへ
    /// </summary>
    public void NextTurn()
    {
        Turn++;
        UpdatePowerForTurn();
    }

    /// <summary>
    /// 戦団の総合力を計算（AI用）
    /// </summary>
    public int GetTeamPower() => _team.Sum(p => p.Attack + p.Health);
}
