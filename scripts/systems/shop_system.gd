extends Node

## ショップシステム
## コマのショップ生成と購入処理

const SHOP_SIZE: int = 5  # ショップに並ぶコマの数

var current_shop_pieces: Dictionary = {}  # player_id -> Array[PieceData]
var ai_player: AIPlayer = AIPlayer.new()

## 全プレイヤーのショップを生成
func generate_shops_for_all_players(players: Array[PlayerData]) -> void:
	current_shop_pieces.clear()

	for player in players:
		if player.is_alive():
			var shop = PieceDatabase.get_random_pieces(SHOP_SIZE, true)
			current_shop_pieces[player.player_id] = shop

## プレイヤーのショップを取得
func get_shop_for_player(player: PlayerData) -> Array[PieceData]:
	if current_shop_pieces.has(player.player_id):
		return current_shop_pieces[player.player_id]
	return []

## コマを購入
func purchase_piece(player: PlayerData, piece: PieceData) -> bool:
	var shop = get_shop_for_player(player)

	if not shop.has(piece):
		print("エラー: ショップにないコマを購入しようとしました")
		return false

	if not player.purchase_piece(piece):
		print("購入失敗: インベントリがいっぱいです")
		return false

	# ショップから削除
	shop.erase(piece)

	SignalBus.piece_purchased.emit(player, piece)
	SignalBus.inventory_updated.emit(player, player.inventory)

	return true

## ショップをリフレッシュ（追加機能）
func refresh_shop(player: PlayerData, cost: int = 50) -> bool:
	if player.current_power < cost:
		return false

	player.current_power -= cost
	var new_shop = PieceDatabase.get_random_pieces(SHOP_SIZE, true)
	current_shop_pieces[player.player_id] = new_shop

	SignalBus.power_updated.emit(player, player.current_power, player.current_power + cost)

	return true

## AIプレイヤーのショップフェーズを実行
func execute_ai_shop_phase(player: PlayerData) -> void:
	if not player.is_ai:
		return

	var shop = get_shop_for_player(player)
	ai_player.execute_shop_phase(player, shop)
