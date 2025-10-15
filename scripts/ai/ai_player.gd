extends Node
class_name AIPlayer

## AIプレイヤー
## ショップフェーズでの購入・レンチン判断を自動実行

var evaluator: AIEvaluator = AIEvaluator.new()
var power_system = preload("res://scripts/systems/power_system.gd").new()

## ショップフェーズの行動を実行
func execute_shop_phase(player: PlayerData, shop_pieces: Array[PieceData]) -> void:
	if not player.is_ai:
		return

	# 難易度に応じて行動
	match player.ai_difficulty:
		"easy":
			_execute_easy_strategy(player, shop_pieces)
		"normal":
			_execute_normal_strategy(player, shop_pieces)
		"hard":
			_execute_hard_strategy(player, shop_pieces)

## Easy AI: ランダムに購入
func _execute_easy_strategy(player: PlayerData, shop_pieces: Array[PieceData]) -> void:
	# シャッフルしてランダムに購入
	var shuffled = shop_pieces.duplicate()
	shuffled.shuffle()

	for piece in shuffled:
		# 電力の50%以上残っていれば購入を検討
		if player.current_power >= piece.required_power and randf() > 0.5:
			_try_purchase_and_renchin(player, piece)

## Normal AI: 電力効率重視
func _execute_normal_strategy(player: PlayerData, shop_pieces: Array[PieceData]) -> void:
	var scored_pieces = evaluator.evaluate_shop_pieces(shop_pieces, player, "normal")

	# 上位3つまで購入を検討
	var purchase_count = 0
	for item in scored_pieces:
		if purchase_count >= 3:
			break

		var piece: PieceData = item["piece"]
		var score: float = item["score"]

		# スコアが一定以上なら購入
		if score > 100.0:
			if _try_purchase_and_renchin(player, piece):
				purchase_count += 1

## Hard AI: 総合最適化
func _execute_hard_strategy(player: PlayerData, shop_pieces: Array[PieceData]) -> void:
	var scored_pieces = evaluator.evaluate_shop_pieces(shop_pieces, player, "hard")

	# 最適な組み合わせを検討
	_optimize_team_composition(player, scored_pieces)

## チーム編成を最適化
func _optimize_team_composition(player: PlayerData, scored_pieces: Array) -> void:
	var budget = player.current_power
	var selected_pieces: Array[PieceData] = []

	# 貪欲法で最適な組み合わせを選択
	for item in scored_pieces:
		var piece: PieceData = item["piece"]

		if piece.required_power <= budget:
			selected_pieces.append(piece)
			budget -= piece.required_power

			# チームサイズの上限チェック
			if player.team.size() + selected_pieces.size() >= player.max_team_size:
				break

	# 選択したコマを購入・レンチン
	for piece in selected_pieces:
		_try_purchase_and_renchin(player, piece)

## コマを購入してレンチンを試行
func _try_purchase_and_renchin(player: PlayerData, piece: PieceData) -> bool:
	# 購入
	if not player.purchase_piece(piece):
		return false

	SignalBus.piece_purchased.emit(player, piece)

	# すぐにレンチンを試行
	if power_system.can_renchin(player, piece):
		return power_system.renchin_piece(player, piece)

	return true

## 戦団の配置を最適化（将来的な拡張）
func optimize_team_positioning(player: PlayerData) -> void:
	# 現状は左から順なので配置最適化は不要
	# 将来的に配置が重要になる場合はここで実装
	pass
