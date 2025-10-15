using Godot;
using RenchinBattle.Models;
using RenchinBattle.Autoload;
using System.Collections.Generic;
using System.Linq;

namespace RenchinBattle.Systems;

/// <summary>
/// シナジーシステム
/// 種族シナジーの計算と適用
/// 純粋関数として実装
/// </summary>
public static class SynergySystem
{
    /// <summary>
    /// 戦団の種族カウントを取得（純粋関数）
    /// </summary>
    public static Dictionary<string, int> CountRacesInTeam(IReadOnlyList<PieceData> team)
    {
        var raceCounts = new Dictionary<string, int>();

        foreach (var piece in team)
        {
            if (raceCounts.ContainsKey(piece.Race))
                raceCounts[piece.Race]++;
            else
                raceCounts[piece.Race] = 1;
        }

        return raceCounts;
    }

    /// <summary>
    /// チームにシナジー効果を適用（新しいリストを返す）
    /// </summary>
    public static List<PieceData> ApplySynergies(IReadOnlyList<PieceData> team, PieceDatabase database)
    {
        var raceCounts = CountRacesInTeam(team);
        var result = new List<PieceData>();

        foreach (var piece in team)
        {
            var modifiedPiece = piece;

            // 各種族のシナジーを確認
            foreach (var (race, count) in raceCounts)
            {
                if (piece.Race == race)
                {
                    modifiedPiece = ApplySynergyToPiece(modifiedPiece, race, count);
                }
            }

            result.Add(modifiedPiece);
        }

        return result;
    }

    /// <summary>
    /// 特定のコマにシナジー効果を適用（純粋関数）
    /// </summary>
    private static PieceData ApplySynergyToPiece(PieceData piece, string race, int count)
    {
        return race switch
        {
            "vegetable" => ApplyVegetableSynergy(piece, count),
            "meat" => ApplyMeatSynergy(piece, count),
            "fish" => ApplyFishSynergy(piece, count),
            "dessert" => ApplyDessertSynergy(piece, count),
            "drink" => ApplyDrinkSynergy(piece, count),
            _ => piece
        };
    }

    /// <summary>
    /// 野菜シナジー（純粋関数）
    /// </summary>
    private static PieceData ApplyVegetableSynergy(PieceData piece, int count)
    {
        var result = piece;

        if (count >= 2)
            result = result.ApplyAttackBonus((int)(piece.Attack * 0.10f));

        if (count >= 3)
        {
            result = result.ApplyAttackBonus((int)(piece.Attack * 0.15f)); // 合計+25%
            result = result.ApplyHealthBonus((int)(piece.MaxHealth * 0.10f));
        }

        if (count >= 4)
        {
            result = result.ApplyAttackBonus((int)(piece.Attack * 0.15f)); // 合計+40%
            result = result.ApplyHealthBonus((int)(piece.MaxHealth * 0.15f)); // 合計+25%
            result = result.ApplyDefenseBonus(15);
        }

        return result;
    }

    /// <summary>
    /// 肉シナジー（純粋関数）
    /// </summary>
    private static PieceData ApplyMeatSynergy(PieceData piece, int count)
    {
        var result = piece;

        if (count >= 2)
            result = result.ApplyAttackBonus((int)(piece.Attack * 0.15f));

        if (count >= 3)
        {
            result = result.ApplyAttackBonus((int)(piece.Attack * 0.15f)); // 合計+30%
            result = result.ApplyCritRateBonus(0.10f);
        }

        if (count >= 4)
        {
            result = result.ApplyAttackBonus((int)(piece.Attack * 0.20f)); // 合計+50%
            result = result.ApplyCritRateBonus(0.10f); // 合計20%
        }

        return result;
    }

    /// <summary>
    /// 魚シナジー（純粋関数）
    /// </summary>
    private static PieceData ApplyFishSynergy(PieceData piece, int count)
    {
        var result = piece;

        if (count >= 2)
            result = result.ApplyEvasionRateBonus(0.10f);

        if (count >= 3)
            result = result.ApplyEvasionRateBonus(0.10f); // 合計20%

        if (count >= 4)
            result = result.ApplyEvasionRateBonus(0.15f); // 合計35%

        return result;
    }

    /// <summary>
    /// デザートシナジー（純粋関数）
    /// </summary>
    private static PieceData ApplyDessertSynergy(PieceData piece, int count)
    {
        var result = piece;

        if (count >= 2)
            result = result.ApplyHealthBonus((int)(piece.MaxHealth * 0.15f));

        if (count >= 3)
            result = result.ApplyHealthBonus((int)(piece.MaxHealth * 0.15f)); // 合計+30%

        if (count >= 4)
            result = result.ApplyHealthBonus((int)(piece.MaxHealth * 0.20f)); // 合計+50%

        return result;
    }

    /// <summary>
    /// 飲み物シナジー（バフ型、戦闘中に効果発揮）（純粋関数）
    /// </summary>
    private static PieceData ApplyDrinkSynergy(PieceData piece, int count)
    {
        // 飲み物のシナジーは全体バフなので、戦闘中に別途処理
        return piece;
    }

    /// <summary>
    /// シナジー効果の説明を取得（純粋関数）
    /// </summary>
    public static List<string> GetActiveSynergiesDescription(IReadOnlyList<PieceData> team, PieceDatabase database)
    {
        var descriptions = new List<string>();
        var raceCounts = CountRacesInTeam(team);

        foreach (var (race, count) in raceCounts)
        {
            var synergy = database.GetSynergyEffect(race, count);

            if (synergy.Count > 0)
            {
                var raceData = database.GetRaceSynergy(race);
                var raceName = raceData.ContainsKey("name") ? raceData["name"].AsString() : race;
                var effect = synergy.ContainsKey("effect") ? synergy["effect"].AsString() : "";
                descriptions.Add($"{raceName}({count}体): {effect}");
            }
        }

        return descriptions;
    }
}
