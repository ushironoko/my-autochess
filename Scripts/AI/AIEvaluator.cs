using Godot;
using RenchinBattle.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace RenchinBattle.AI;

/// <summary>
/// AIのコマ評価システム
/// コマの購入・レンチン判断に使用
/// 関数型スタイルで純粋関数として実装
/// </summary>
public static class AIEvaluator
{
    /// <summary>
    /// コマのスコアを評価（純粋関数）
    /// </summary>
    public static float EvaluatePiece(PieceData piece, PlayerData player, string difficulty = "normal")
    {
        var score = 0f;

        // 1. 基礎性能スコア
        score += EvaluateBaseStats(piece);

        // 2. 電力効率スコア
        score += EvaluatePowerEfficiency(piece);

        // 3. シナジースコア（難易度によって重視度が変わる）
        var synergyWeight = GetSynergyWeight(difficulty);
        score += EvaluateSynergy(piece, player) * synergyWeight;

        // 4. 重複スコア（星上げの可能性）
        score += EvaluateDuplicate(piece, player);

        // 5. レアリティボーナス
        score += EvaluateRarity(piece);

        return score;
    }

    /// <summary>
    /// 基礎性能を評価（純粋関数）
    /// </summary>
    private static float EvaluateBaseStats(PieceData piece)
    {
        const float attackWeight = 1.5f;
        const float healthWeight = 1.0f;

        return (piece.Attack * attackWeight) + (piece.Health * healthWeight);
    }

    /// <summary>
    /// 電力効率を評価（純粋関数）
    /// </summary>
    private static float EvaluatePowerEfficiency(PieceData piece)
    {
        if (piece.RequiredPower == 0)
            return 0f;

        var baseValue = piece.Attack + piece.Health;
        var efficiency = baseValue / (float)piece.RequiredPower;

        // 効率スコアを100倍にして重要度を上げる
        return efficiency * 100f;
    }

    /// <summary>
    /// シナジーを評価（純粋関数）
    /// </summary>
    private static float EvaluateSynergy(PieceData piece, PlayerData player)
    {
        var synergyScore = 0f;
        var raceCount = CountRaceInTeam(piece.Race, player.Team);

        // 既に同じ種族がいる場合
        if (raceCount >= 1)
            synergyScore += 100f * raceCount;

        // 2体目（シナジー発動直前）
        if (raceCount == 1)
            synergyScore += 150f;

        // 3体目（シナジー強化）
        if (raceCount == 2)
            synergyScore += 200f;

        // 4体目（最大シナジー）
        if (raceCount == 3)
            synergyScore += 300f;

        return synergyScore;
    }

    /// <summary>
    /// 重複を評価（星上げシステム）（純粋関数）
    /// </summary>
    private static float EvaluateDuplicate(PieceData piece, PlayerData player)
    {
        var duplicateScore = 0f;
        var duplicateCount = CountDuplicateInTeam(piece.Id, player.Team);

        // 同じコマが1体いる（2体目）
        if (duplicateCount == 1)
            duplicateScore += 200f;

        // 同じコマが2体いる（3体目で星2に）
        if (duplicateCount == 2)
            duplicateScore += 500f;

        return duplicateScore;
    }

    /// <summary>
    /// レアリティを評価（純粋関数）
    /// </summary>
    private static float EvaluateRarity(PieceData piece) => piece.Rarity switch
    {
        "common" => 0f,
        "rare" => 50f,
        "epic" => 150f,
        _ => 0f
    };

    /// <summary>
    /// 難易度によるシナジー重視度（純粋関数）
    /// </summary>
    private static float GetSynergyWeight(string difficulty) => difficulty switch
    {
        "easy" => 0.2f,   // シナジーをほとんど考慮しない
        "normal" => 1.0f, // 標準的に考慮
        "hard" => 2.0f,   // シナジーを重視
        _ => 1.0f
    };

    /// <summary>
    /// 戦団内の種族カウント（純粋関数）
    /// </summary>
    private static int CountRaceInTeam(string race, IReadOnlyList<PieceData> team)
    {
        return team.Count(p => p.Race == race);
    }

    /// <summary>
    /// 戦団内の同じコマのカウント（純粋関数）
    /// </summary>
    private static int CountDuplicateInTeam(string pieceId, IReadOnlyList<PieceData> team)
    {
        return team.Count(p => p.Id == pieceId);
    }

    /// <summary>
    /// ショップの全コマを評価してソート（純粋関数）
    /// </summary>
    public static List<(PieceData Piece, float Score)> EvaluateShopPieces(
        List<PieceData> shopPieces,
        PlayerData player,
        string difficulty)
    {
        return shopPieces
            .Select(piece => (Piece: piece, Score: EvaluatePiece(piece, player, difficulty)))
            .OrderByDescending(x => x.Score)
            .ToList();
    }
}
