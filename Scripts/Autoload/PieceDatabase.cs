using Godot;
using RenchinBattle.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace RenchinBattle.Autoload;

/// <summary>
/// コマデータベース
/// pieces.jsonからコマとシナジーデータを読み込み管理
/// </summary>
public partial class PieceDatabase : Node
{
    private readonly Dictionary<string, PieceData> _pieces = new();
    private readonly Dictionary<string, Godot.Collections.Dictionary> _races = new();
    private readonly Dictionary<string, List<PieceData>> _piecesByRace = new();
    private readonly Dictionary<string, List<PieceData>> _piecesByRarity = new();

    public override void _Ready()
    {
        LoadPiecesData();
    }

    /// <summary>
    /// JSONからコマデータを読み込み
    /// </summary>
    private void LoadPiecesData()
    {
        const string filePath = "res://data/pieces.json";

        if (!FileAccess.FileExists(filePath))
        {
            GD.PushError($"pieces.json が見つかりません: {filePath}");
            return;
        }

        using var file = FileAccess.Open(filePath, FileAccess.ModeFlags.Read);
        if (file == null)
        {
            GD.PushError("pieces.json を開けませんでした");
            return;
        }

        var jsonString = file.GetAsText();
        var json = Json.ParseString(jsonString);

        if (json.VariantType != Variant.Type.Dictionary)
        {
            GD.PushError("JSONのパースに失敗しました");
            return;
        }

        var data = json.AsGodotDictionary();

        // コマデータの読み込み
        if (data.TryGetValue("pieces", out var piecesVariant))
        {
            var piecesArray = piecesVariant.AsGodotArray();
            foreach (var pieceVariant in piecesArray)
            {
                var pieceDict = pieceVariant.AsGodotDictionary();
                var piece = PieceData.FromDictionary(pieceDict);
                _pieces[piece.Id] = piece;

                // 種族別に分類
                if (!_piecesByRace.ContainsKey(piece.Race))
                    _piecesByRace[piece.Race] = new List<PieceData>();
                _piecesByRace[piece.Race].Add(piece);

                // レアリティ別に分類
                if (!_piecesByRarity.ContainsKey(piece.Rarity))
                    _piecesByRarity[piece.Rarity] = new List<PieceData>();
                _piecesByRarity[piece.Rarity].Add(piece);
            }
        }

        // 種族データの読み込み
        if (data.TryGetValue("races", out var racesVariant))
        {
            var racesArray = racesVariant.AsGodotArray();
            foreach (var raceVariant in racesArray)
            {
                var raceDict = raceVariant.AsGodotDictionary();
                var raceId = raceDict.ContainsKey("id") ? raceDict["id"].AsString() : "";
                _races[raceId] = raceDict;
            }
        }

        GD.Print($"コマデータ読み込み完了: {_pieces.Count}種類");
    }

    /// <summary>
    /// IDからコマを取得
    /// </summary>
    public PieceData? GetPiece(string pieceId)
    {
        return _pieces.TryGetValue(pieceId, out var piece) ? piece : null;
    }

    /// <summary>
    /// ランダムなコマを取得
    /// </summary>
    public PieceData? GetRandomPiece()
    {
        if (_pieces.Count == 0)
            return null;

        var pieces = _pieces.Values.ToList();
        return pieces[(int)(GD.Randi() % pieces.Count)];
    }

    /// <summary>
    /// レアリティ重み付きでランダムなコマを取得
    /// </summary>
    public PieceData? GetRandomPieceWeighted()
    {
        var randValue = GD.Randf();
        string rarity;

        // レアリティの出現確率
        // コモン: 70%, レア: 25%, エピック: 5%
        if (randValue < 0.70f)
            rarity = "common";
        else if (randValue < 0.95f)
            rarity = "rare";
        else
            rarity = "epic";

        if (_piecesByRarity.TryGetValue(rarity, out var pieces) && pieces.Count > 0)
        {
            return pieces[(int)(GD.Randi() % pieces.Count)];
        }

        return GetRandomPiece();
    }

    /// <summary>
    /// 指定した数のランダムなコマを取得
    /// </summary>
    public List<PieceData> GetRandomPieces(int count, bool weighted = true)
    {
        var result = new List<PieceData>();
        for (int i = 0; i < count; i++)
        {
            var piece = weighted ? GetRandomPieceWeighted() : GetRandomPiece();
            if (piece != null)
                result.Add(piece);
        }
        return result;
    }

    /// <summary>
    /// 種族のシナジー情報を取得
    /// </summary>
    public Godot.Collections.Dictionary GetRaceSynergy(string raceId)
    {
        return _races.TryGetValue(raceId, out var race) ? race : new Godot.Collections.Dictionary();
    }

    /// <summary>
    /// シナジー効果を取得
    /// </summary>
    public Godot.Collections.Dictionary GetSynergyEffect(string raceId, int count)
    {
        var raceData = GetRaceSynergy(raceId);
        if (!raceData.ContainsKey("synergy"))
            return new Godot.Collections.Dictionary();

        var synergies = raceData["synergy"].AsGodotArray();
        Godot.Collections.Dictionary? activeSynergy = null;

        foreach (var synergyVariant in synergies)
        {
            var synergy = synergyVariant.AsGodotDictionary();
            var synergyCount = synergy.ContainsKey("count") ? synergy["count"].AsInt32() : 0;

            if (synergyCount <= count)
                activeSynergy = synergy;
        }

        return activeSynergy ?? new Godot.Collections.Dictionary();
    }

    /// <summary>
    /// 全種族を取得
    /// </summary>
    public List<string> GetAllRaces() => _races.Keys.ToList();
}
