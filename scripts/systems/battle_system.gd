extends Node

## 戦闘システム
## プレイヤー間の戦闘シミュレーション

var SynergySystem = preload("res://scripts/systems/synergy.gd").new()

## 全プレイヤーの対戦を実行
func execute_all_battles(players: Array[PlayerData]) -> void:
	var alive_players = players.filter(func(p): return p.is_alive() and p.team.size() > 0)

	# ペアリング（ラウンドロビン風）
	var pairs = _create_battle_pairs(alive_players)

	# 各ペアで戦闘実行
	for pair in pairs:
		var player1: PlayerData = pair[0]
		var player2: PlayerData = pair[1]
		execute_battle(player1, player2)

	# 戦闘がなかったプレイヤーは自動的に小ダメージ
	for player in alive_players:
		if player.is_alive() and not _was_in_battle(player, pairs):
			player.take_damage(5)
			SignalBus.player_damaged.emit(player, 5)

## 戦闘ペアを作成
func _create_battle_pairs(players: Array[PlayerData]) -> Array:
	var pairs = []
	var available = players.duplicate()
	available.shuffle()

	while available.size() >= 2:
		var p1 = available.pop_front()
		var p2 = available.pop_front()
		pairs.append([p1, p2])

	return pairs

## プレイヤーが戦闘に参加したか確認
func _was_in_battle(player: PlayerData, pairs: Array) -> bool:
	for pair in pairs:
		if player in pair:
			return true
	return false

## 2人のプレイヤー間で戦闘を実行
func execute_battle(player1: PlayerData, player2: PlayerData) -> PlayerData:
	SignalBus.battle_started.emit(player1, player2)

	# 戦団をコピー
	var team1 = _prepare_team(player1.team)
	var team2 = _prepare_team(player2.team)

	# シナジー適用
	SynergySystem.apply_synergies(team1)
	SynergySystem.apply_synergies(team2)

	# 戦闘シミュレーション
	var winner = _simulate_battle(team1, team2)

	# 結果を記録
	var player1_won = (winner == 1)
	var damage = _calculate_damage(team1 if player1_won else team2)

	if player1_won:
		player1.record_battle_result(true, 0)
		player2.record_battle_result(false, damage)
		SignalBus.battle_ended.emit(player1, player2)
		return player1
	else:
		player1.record_battle_result(false, damage)
		player2.record_battle_result(true, 0)
		SignalBus.battle_ended.emit(player2, player1)
		return player2

## 戦団を戦闘用に準備
func _prepare_team(team: Array[PieceData]) -> Array[PieceData]:
	var prepared: Array[PieceData] = []
	for piece in team:
		var copy = piece.duplicate_piece()
		copy.reset_combat_stats()
		prepared.append(copy)
	return prepared

## 戦闘シミュレーション
func _simulate_battle(team1: Array[PieceData], team2: Array[PieceData]) -> int:
	var turn = 0
	var max_turns = 100  # 無限ループ防止

	while turn < max_turns:
		# チーム1の攻撃
		if not team1.is_empty() and not team2.is_empty():
			_team_attack(team1, team2)

		# チーム2の攻撃
		if not team2.is_empty() and not team1.is_empty():
			_team_attack(team2, team1)

		# 戦闘終了チェック
		if team1.is_empty():
			return 2  # チーム2の勝利
		if team2.is_empty():
			return 1  # チーム1の勝利

		turn += 1

	# 最大ターン到達時は残りHPで判定
	var team1_hp = _get_total_health(team1)
	var team2_hp = _get_total_health(team2)

	return 1 if team1_hp > team2_hp else 2

## チーム全体の攻撃
func _team_attack(attackers: Array[PieceData], defenders: Array[PieceData]) -> void:
	# 左から順に攻撃
	for attacker in attackers.duplicate():
		if not attacker.is_alive():
			continue

		if defenders.is_empty():
			break

		# ランダムな敵を選択
		var target = defenders[randi() % defenders.size()]

		# 攻撃実行
		_execute_attack(attacker, target)

		# 倒れた敵を削除
		defenders.erase_if(func(p): return not p.is_alive())

## 攻撃実行
func _execute_attack(attacker: PieceData, target: PieceData) -> void:
	# 回避判定
	if randf() < target.evasion_rate:
		print("%s の攻撃を %s が回避！" % [attacker.piece_name, target.piece_name])
		return

	# クリティカル判定
	var is_crit = randf() < attacker.crit_rate
	var damage_multiplier = 2.0 if is_crit else 1.0

	# ダメージ計算
	var damage = int(attacker.get_total_attack() * damage_multiplier)
	target.take_damage(damage)

	SignalBus.piece_attacked.emit(attacker, target, damage)
	print("%s が %s に %d ダメージ%s" % [
		attacker.piece_name,
		target.piece_name,
		damage,
		" (クリティカル！)" if is_crit else ""
	])

	# 相互ダメージ（攻撃者も被ダメージ）
	var counter_damage = target.get_total_attack()
	attacker.take_damage(counter_damage)
	print("  → 反撃: %s が %d ダメージ" % [attacker.piece_name, counter_damage])

	# 倒されたか確認
	if not target.is_alive():
		SignalBus.piece_defeated.emit(target, null)
		print("  %s が倒れた！" % target.piece_name)

	if not attacker.is_alive():
		SignalBus.piece_defeated.emit(attacker, null)
		print("  %s が倒れた！" % attacker.piece_name)

## チームの合計HPを計算
func _get_total_health(team: Array[PieceData]) -> int:
	var total = 0
	for piece in team:
		total += piece.current_health
	return total

## 敗北者へのダメージを計算
func _calculate_damage(surviving_team: Array[PieceData]) -> int:
	# 残ったコマの数と強さに応じてダメージ
	var damage = surviving_team.size() * 5
	for piece in surviving_team:
		damage += int(piece.current_health / 10)
	return damage
