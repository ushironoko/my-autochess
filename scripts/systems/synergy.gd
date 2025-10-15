extends Node

## シナジーシステム
## 種族シナジーの計算と適用

## 戦団の種族カウントを取得
func count_races_in_team(team: Array[PieceData]) -> Dictionary:
	var race_counts = {}

	for piece in team:
		if race_counts.has(piece.race):
			race_counts[piece.race] += 1
		else:
			race_counts[piece.race] = 1

	return race_counts

## チームにシナジー効果を適用
func apply_synergies(team: Array[PieceData]) -> void:
	var race_counts = count_races_in_team(team)

	# 各種族のシナジーを確認
	for race in race_counts.keys():
		var count = race_counts[race]
		var synergy = PieceDatabase.get_synergy_effect(race, count)

		if synergy.is_empty():
			continue

		# 該当種族のコマに効果を適用
		apply_synergy_to_race(team, race, synergy, count)

## 特定種族にシナジー効果を適用
func apply_synergy_to_race(team: Array[PieceData], race: String, synergy: Dictionary, count: int) -> void:
	for piece in team:
		if piece.race != race:
			continue

		# シナジー効果を解析して適用
		_apply_synergy_bonuses(piece, race, count)

## シナジーボーナスを計算して適用
func _apply_synergy_bonuses(piece: PieceData, race: String, count: int) -> void:
	match race:
		"vegetable":
			_apply_vegetable_synergy(piece, count)
		"meat":
			_apply_meat_synergy(piece, count)
		"fish":
			_apply_fish_synergy(piece, count)
		"dessert":
			_apply_dessert_synergy(piece, count)
		"drink":
			_apply_drink_synergy(piece, count)

## 野菜シナジー
func _apply_vegetable_synergy(piece: PieceData, count: int) -> void:
	if count >= 2:
		piece.attack_bonus += int(piece.attack * 0.10)
	if count >= 3:
		piece.attack_bonus += int(piece.attack * 0.15)  # 合計+25%
		piece.max_health += int(piece.max_health * 0.10)
		piece.current_health += int(piece.max_health * 0.10)
	if count >= 4:
		piece.attack_bonus += int(piece.attack * 0.15)  # 合計+40%
		piece.max_health += int(piece.max_health * 0.15)  # 合計+25%
		piece.current_health += int(piece.max_health * 0.15)
		piece.defense_bonus += 15

## 肉シナジー
func _apply_meat_synergy(piece: PieceData, count: int) -> void:
	if count >= 2:
		piece.attack_bonus += int(piece.attack * 0.15)
	if count >= 3:
		piece.attack_bonus += int(piece.attack * 0.15)  # 合計+30%
		piece.crit_rate += 0.10
	if count >= 4:
		piece.attack_bonus += int(piece.attack * 0.20)  # 合計+50%
		piece.crit_rate += 0.10  # 合計20%

## 魚シナジー
func _apply_fish_synergy(piece: PieceData, count: int) -> void:
	if count >= 2:
		piece.evasion_rate += 0.10
	if count >= 3:
		piece.evasion_rate += 0.10  # 合計20%
	if count >= 4:
		piece.evasion_rate += 0.15  # 合計35%

## デザートシナジー
func _apply_dessert_synergy(piece: PieceData, count: int) -> void:
	if count >= 2:
		piece.max_health += int(piece.max_health * 0.15)
		piece.current_health += int(piece.max_health * 0.15)
	if count >= 3:
		piece.max_health += int(piece.max_health * 0.15)  # 合計+30%
		piece.current_health += int(piece.max_health * 0.15)
	if count >= 4:
		piece.max_health += int(piece.max_health * 0.20)  # 合計+50%
		piece.current_health += int(piece.max_health * 0.20)

## 飲み物シナジー（バフ型、戦闘中に効果発揮）
func _apply_drink_synergy(piece: PieceData, count: int) -> void:
	# 飲み物のシナジーは全体バフなので、戦闘中に別途処理
	pass

## シナジー効果の説明を取得
func get_active_synergies_description(team: Array[PieceData]) -> Array[String]:
	var descriptions: Array[String] = []
	var race_counts = count_races_in_team(team)

	for race in race_counts.keys():
		var count = race_counts[race]
		var synergy = PieceDatabase.get_synergy_effect(race, count)

		if not synergy.is_empty():
			var race_data = PieceDatabase.get_race_synergy(race)
			var race_name = race_data.get("name", race)
			var effect = synergy.get("effect", "")
			descriptions.append("%s(%d体): %s" % [race_name, count, effect])

	return descriptions
