extends Node

## ゲームマネージャー
## ゲーム全体の状態、プレイヤー、ターン進行を管理

enum GameState {
	MENU,
	SHOP_PHASE,
	BATTLE_PHASE,
	GAME_OVER
}

var current_state: GameState = GameState.MENU
var current_turn: int = 0
var players: Array[PlayerData] = []
var human_player: PlayerData = null
var alive_players: Array[PlayerData] = []

const MAX_PLAYERS: int = 8

func _ready() -> void:
	# シグナル接続
	SignalBus.player_defeated.connect(_on_player_defeated)

## ゲーム開始
func start_game(num_ai_players: int = 7) -> void:
	players.clear()
	alive_players.clear()
	current_turn = 0

	# 人間プレイヤーを作成
	human_player = PlayerData.new(0, "あなた", false)
	players.append(human_player)
	alive_players.append(human_player)

	# AIプレイヤーを作成
	for i in range(num_ai_players):
		var ai_difficulty = _get_random_ai_difficulty()
		var ai_player = PlayerData.new(i + 1, "AI " + str(i + 1), true, ai_difficulty)
		players.append(ai_player)
		alive_players.append(ai_player)

	print("ゲーム開始: プレイヤー数 = ", players.size())
	SignalBus.game_started.emit()
	start_turn()

## AIの難易度をランダムに決定
func _get_random_ai_difficulty() -> String:
	var rand = randf()
	if rand < 0.3:
		return "easy"
	elif rand < 0.7:
		return "normal"
	else:
		return "hard"

## ターン開始
func start_turn() -> void:
	current_turn += 1

	# 各プレイヤーのターンを進める
	for player in alive_players:
		player.next_turn()

	print("ターン ", current_turn, " 開始")
	SignalBus.turn_started.emit(current_turn)

	# ショップフェーズへ
	enter_shop_phase()

## ショップフェーズ開始
func enter_shop_phase() -> void:
	current_state = GameState.SHOP_PHASE
	SignalBus.shop_phase_started.emit()
	print("ショップフェーズ開始")

## ショップフェーズ終了（プレイヤーが準備完了）
func end_shop_phase() -> void:
	SignalBus.shop_phase_ended.emit()
	print("ショップフェーズ終了")

	# 戦闘フェーズへ
	enter_battle_phase()

## 戦闘フェーズ開始
func enter_battle_phase() -> void:
	current_state = GameState.BATTLE_PHASE
	SignalBus.battle_phase_started.emit()
	print("戦闘フェーズ開始")

	# 対戦マッチングと実行は BattleSystem が担当

## 戦闘フェーズ終了
func end_battle_phase() -> void:
	SignalBus.battle_phase_ended.emit()
	print("戦闘フェーズ終了")

	# ゲーム終了チェック
	if check_game_over():
		end_game()
	else:
		# 次のターンへ
		SignalBus.turn_ended.emit(current_turn)
		start_turn()

## ゲーム終了チェック
func check_game_over() -> bool:
	update_alive_players()

	# 生存者が1人以下ならゲーム終了
	if alive_players.size() <= 1:
		return true

	return false

## 生存プレイヤーリストを更新
func update_alive_players() -> void:
	alive_players = players.filter(func(p): return p.is_alive())

## プレイヤー敗北時の処理
func _on_player_defeated(player: PlayerData, final_rank: int) -> void:
	print("プレイヤー敗北: ", player.player_name, " 順位: ", final_rank)
	player.rank = final_rank
	update_alive_players()

## ゲーム終了
func end_game() -> void:
	current_state = GameState.GAME_OVER

	# 最後の生存者を1位に
	if alive_players.size() == 1:
		var winner = alive_players[0]
		winner.rank = 1
		SignalBus.game_ended.emit(winner)
		print("ゲーム終了！勝者: ", winner.player_name)
	else:
		SignalBus.game_ended.emit(null)
		print("ゲーム終了（引き分け）")

## 現在のランキングを取得
func get_rankings() -> Array[PlayerData]:
	var ranked_players = players.duplicate()
	ranked_players.sort_custom(func(a, b):
		# まず生存者を優先
		if a.is_alive() != b.is_alive():
			return a.is_alive()
		# 順位がある場合は順位で
		if a.rank > 0 and b.rank > 0:
			return a.rank < b.rank
		# HPが多い方が上位
		return a.hp > b.hp
	)
	return ranked_players

## 人間プレイヤーを取得
func get_human_player() -> PlayerData:
	return human_player
