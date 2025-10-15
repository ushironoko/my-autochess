extends Node

## 電力システム
## プレイヤーの電力管理とレンチン処理

## ターンごとの電力を計算
func calculate_power_for_turn(turn: int) -> int:
	return 100 + (turn * 100)

## コマをレンチンできるか確認
func can_renchin(player: PlayerData, piece: PieceData) -> bool:
	# 電力が足りるか
	if player.current_power < piece.required_power:
		return false

	# 戦団に空きがあるか
	if player.team.size() >= player.max_team_size:
		return false

	# インベントリにコマがあるか
	if not player.inventory.has(piece):
		return false

	return true

## コマをレンチン
func renchin_piece(player: PlayerData, piece: PieceData) -> bool:
	if not can_renchin(player, piece):
		return false

	var success = player.renchin_piece(piece)

	if success:
		SignalBus.piece_renchined.emit(player, piece)
		SignalBus.power_updated.emit(player, player.current_power, calculate_power_for_turn(player.turn))
		SignalBus.team_updated.emit(player, player.team)
		SignalBus.inventory_updated.emit(player, player.inventory)

	return success

## 戦団からコマを削除（電力を返却）
func unrenchin_piece(player: PlayerData, piece: PieceData) -> void:
	if not player.team.has(piece):
		return

	player.remove_from_team(piece)
	player.inventory.append(piece)

	SignalBus.power_updated.emit(player, player.current_power, calculate_power_for_turn(player.turn))
	SignalBus.team_updated.emit(player, player.team)
	SignalBus.inventory_updated.emit(player, player.inventory)

## コマを売却
func sell_piece(player: PlayerData, piece: PieceData) -> void:
	if player.inventory.has(piece):
		player.inventory.erase(piece)
		# 電力の一部を返却（50%）
		player.current_power += int(piece.required_power * 0.5)
		SignalBus.piece_sold.emit(player, piece)
		SignalBus.power_updated.emit(player, player.current_power, calculate_power_for_turn(player.turn))
		SignalBus.inventory_updated.emit(player, player.inventory)
