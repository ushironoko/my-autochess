extends Node
class_name AIEvaluator

## AIのコマ評価システム
## コマの購入・レンチン判断に使用

## コマのスコアを評価
func evaluate_piece(piece: PieceData, player: PlayerData, difficulty: String = "normal") -> float:
	var score = 0.0

	# 1. 基礎性能スコア
	score += _evaluate_base_stats(piece)

	# 2. 電力効率スコア
	score += _evaluate_power_efficiency(piece)

	# 3. シナジースコア（難易度によって重視度が変わる）
	var synergy_weight = _get_synergy_weight(difficulty)
	score += _evaluate_synergy(piece, player) * synergy_weight

	# 4. 重複スコア（星上げの可能性）
	score += _evaluate_duplicate(piece, player)

	# 5. レアリティボーナス
	score += _evaluate_rarity(piece)

	return score

## 基礎性能を評価
func _evaluate_base_stats(piece: PieceData) -> float:
	# アタックとヘルスを重み付けして評価
	var attack_weight = 1.5
	var health_weight = 1.0

	return (piece.attack * attack_weight) + (piece.health * health_weight)

## 電力効率を評価
func _evaluate_power_efficiency(piece: PieceData) -> float:
	if piece.required_power == 0:
		return 0.0

	var base_value = piece.attack + piece.health
	var efficiency = base_value / float(piece.required_power)

	# 効率スコアを100倍にして重要度を上げる
	return efficiency * 100.0

## シナジーを評価
func _evaluate_synergy(piece: PieceData, player: PlayerData) -> float:
	var synergy_score = 0.0
	var race_count = _count_race_in_team(piece.race, player.team)

	# 既に同じ種族がいる場合
	if race_count >= 1:
		synergy_score += 100.0 * race_count

	# 2体目（シナジー発動直前）
	if race_count == 1:
		synergy_score += 150.0

	# 3体目（シナジー強化）
	if race_count == 2:
		synergy_score += 200.0

	# 4体目（最大シナジー）
	if race_count == 3:
		synergy_score += 300.0

	return synergy_score

## 重複を評価（星上げシステム）
func _evaluate_duplicate(piece: PieceData, player: PlayerData) -> float:
	var duplicate_score = 0.0
	var duplicate_count = _count_duplicate_in_team(piece.id, player.team)

	# 同じコマが1体いる（2体目）
	if duplicate_count == 1:
		duplicate_score += 200.0

	# 同じコマが2体いる（3体目で星2に）
	if duplicate_count == 2:
		duplicate_score += 500.0

	return duplicate_score

## レアリティを評価
func _evaluate_rarity(piece: PieceData) -> float:
	match piece.rarity:
		"common":
			return 0.0
		"rare":
			return 50.0
		"epic":
			return 150.0
		_:
			return 0.0

## 難易度によるシナジー重視度
func _get_synergy_weight(difficulty: String) -> float:
	match difficulty:
		"easy":
			return 0.2  # シナジーをほとんど考慮しない
		"normal":
			return 1.0  # 標準的に考慮
		"hard":
			return 2.0  # シナジーを重視
		_:
			return 1.0

## 戦団内の種族カウント
func _count_race_in_team(race: String, team: Array[PieceData]) -> int:
	var count = 0
	for piece in team:
		if piece.race == race:
			count += 1
	return count

## 戦団内の同じコマのカウント
func _count_duplicate_in_team(piece_id: String, team: Array[PieceData]) -> int:
	var count = 0
	for piece in team:
		if piece.id == piece_id:
			count += 1
	return count

## ショップの全コマを評価してソート
func evaluate_shop_pieces(shop_pieces: Array[PieceData], player: PlayerData, difficulty: String) -> Array:
	var scored_pieces = []

	for piece in shop_pieces:
		var score = evaluate_piece(piece, player, difficulty)
		scored_pieces.append({"piece": piece, "score": score})

	# スコアの高い順にソート
	scored_pieces.sort_custom(func(a, b): return a["score"] > b["score"])

	return scored_pieces
