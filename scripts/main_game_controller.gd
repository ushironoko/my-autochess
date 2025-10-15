extends Node

## メインゲームコントローラー
## ゲーム全体のフローを制御

var game_manager: Node
var shop_system: Node
var battle_system: Node
var power_system: Node

var shop_phase_timer: float = 0.0
const SHOP_PHASE_DURATION: float = 30.0  # 人間プレイヤーの制限時間

func _ready() -> void:
	# システムの初期化
	game_manager = get_node("/root/GameManager")
	shop_system = preload("res://scripts/systems/shop_system.gd").new()
	battle_system = preload("res://scripts/systems/battle_system.gd").new()
	power_system = preload("res://scripts/systems/power_system.gd").new()

	add_child(shop_system)
	add_child(battle_system)
	add_child(power_system)

	# シグナル接続
	SignalBus.shop_phase_started.connect(_on_shop_phase_started)
	SignalBus.shop_phase_ended.connect(_on_shop_phase_ended)
	SignalBus.battle_phase_started.connect(_on_battle_phase_started)
	SignalBus.battle_phase_ended.connect(_on_battle_phase_ended)

	# ゲーム開始
	game_manager.start_game(7)  # 7人のAIと対戦

func _process(delta: float) -> void:
	if game_manager.current_state == game_manager.GameState.SHOP_PHASE:
		shop_phase_timer += delta

		# タイムアウト（自動的にショップフェーズ終了）
		if shop_phase_timer >= SHOP_PHASE_DURATION:
			_end_shop_phase_automatically()

func _on_shop_phase_started() -> void:
	shop_phase_timer = 0.0

	# 全プレイヤーのショップを生成
	shop_system.generate_shops_for_all_players(game_manager.alive_players)

	# AIプレイヤーのショップフェーズを実行
	for player in game_manager.alive_players:
		if player.is_ai:
			shop_system.execute_ai_shop_phase(player)

	print("ショップフェーズ開始（制限時間: %d秒）" % SHOP_PHASE_DURATION)

func _on_shop_phase_ended() -> void:
	print("ショップフェーズ終了")

func _on_battle_phase_started() -> void:
	print("戦闘フェーズ開始")

	# 全プレイヤーの戦闘を実行
	battle_system.execute_all_battles(game_manager.alive_players)

	# 戦闘フェーズ終了
	game_manager.end_battle_phase()

func _on_battle_phase_ended() -> void:
	print("戦闘フェーズ終了")

	# 敗北者の確認と順位更新
	_check_defeated_players()

func _check_defeated_players() -> void:
	var defeated_players = game_manager.players.filter(func(p): return not p.is_alive() and p.rank == 0)

	for player in defeated_players:
		var remaining = game_manager.alive_players.size()
		var rank = remaining + 1  # 残り人数+1が順位
		SignalBus.player_defeated.emit(player, rank)

func _end_shop_phase_automatically() -> void:
	print("ショップフェーズ タイムアウト")
	game_manager.end_shop_phase()

## 人間プレイヤーが準備完了ボタンを押した時
func on_player_ready_button_pressed() -> void:
	game_manager.end_shop_phase()
