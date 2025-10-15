using Godot;
using System;
using System.Collections.Generic;

namespace RenchinBattle.Models;

/// <summary>
/// コマのデータ
/// record typeで不変データとして扱う
/// </summary>
public record PieceData
{
    public string Id { get; init; } = "";
    public string Name { get; init; } = "";
    public string Race { get; init; } = "";
    public int Attack { get; init; }
    public int Health { get; init; }
    public int MaxHealth { get; init; }
    public int RequiredPower { get; init; }
    public string Rarity { get; init; } = "common";
    public string Ability { get; init; } = "";

    // 戦闘中の動的ステータス
    public int CurrentHealth { get; init; }
    public int AttackBonus { get; init; }
    public int DefenseBonus { get; init; }
    public float CritRate { get; init; }
    public float EvasionRate { get; init; }
    public bool IsStunned { get; init; }
    public bool IsFrozen { get; init; }

    public PieceData() { }

    /// <summary>
    /// JSONデータから作成
    /// </summary>
    public static PieceData FromDictionary(Godot.Collections.Dictionary data)
    {
        var attack = data.ContainsKey("attack") ? data["attack"].AsInt32() : 0;
        var health = data.ContainsKey("health") ? data["health"].AsInt32() : 0;

        return new PieceData
        {
            Id = data.ContainsKey("id") ? data["id"].AsString() : "",
            Name = data.ContainsKey("name") ? data["name"].AsString() : "",
            Race = data.ContainsKey("race") ? data["race"].AsString() : "",
            Attack = attack,
            Health = health,
            MaxHealth = health,
            CurrentHealth = health,
            RequiredPower = data.ContainsKey("required_power") ? data["required_power"].AsInt32() : 0,
            Rarity = data.ContainsKey("rarity") ? data["rarity"].AsString() : "common",
            Ability = data.ContainsKey("ability") ? data["ability"].AsString() : ""
        };
    }

    /// <summary>
    /// 戦闘用の複製を作成（純粋関数）
    /// </summary>
    public PieceData DuplicateForBattle() => this with
    {
        CurrentHealth = MaxHealth,
        AttackBonus = 0,
        DefenseBonus = 0,
        CritRate = 0f,
        EvasionRate = 0f,
        IsStunned = false,
        IsFrozen = false
    };

    /// <summary>
    /// 総攻撃力を取得（純粋関数）
    /// </summary>
    public int GetTotalAttack() => Attack + AttackBonus;

    /// <summary>
    /// ダメージを受ける（新しいインスタンスを返す）
    /// </summary>
    public PieceData TakeDamage(int damage)
    {
        var actualDamage = Math.Max(0, damage - DefenseBonus);
        var newHealth = Math.Max(0, CurrentHealth - actualDamage);
        return this with { CurrentHealth = newHealth };
    }

    /// <summary>
    /// 回復（新しいインスタンスを返す）
    /// </summary>
    public PieceData Heal(int amount)
    {
        var newHealth = Math.Min(MaxHealth, CurrentHealth + amount);
        return this with { CurrentHealth = newHealth };
    }

    /// <summary>
    /// 生存確認（純粋関数）
    /// </summary>
    public bool IsAlive() => CurrentHealth > 0;

    /// <summary>
    /// シナジーボーナスを適用（新しいインスタンスを返す）
    /// </summary>
    public PieceData ApplyAttackBonus(int bonus) => this with
    {
        AttackBonus = AttackBonus + bonus
    };

    public PieceData ApplyHealthBonus(int bonus)
    {
        var healthIncrease = bonus;
        return this with
        {
            MaxHealth = MaxHealth + healthIncrease,
            CurrentHealth = CurrentHealth + healthIncrease
        };
    }

    public PieceData ApplyDefenseBonus(int bonus) => this with
    {
        DefenseBonus = DefenseBonus + bonus
    };

    public PieceData ApplyCritRateBonus(float bonus) => this with
    {
        CritRate = CritRate + bonus
    };

    public PieceData ApplyEvasionRateBonus(float bonus) => this with
    {
        EvasionRate = EvasionRate + bonus
    };
}
