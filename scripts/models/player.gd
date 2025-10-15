extends Resource
class_name PlayerData

## プレイヤーのデータクラス
## プレイヤーのHP、電力、戦団、順位などを管理

@export var player_id: int = 0
@export var player_name: String = ""
@export var is_ai: bool = false
@export var ai_difficulty: String = "normal"  # "easy", "normal", "hard"

## ゲーム状態
var hp: int = 100
var max_hp: int = 100
var current_power: int = 100  # 現在ターンの使用可能電力
var turn: int = 1
var rank: int = 0  # 順位（0は進行中）
var wins: int = 0
var losses: int = 0

## 戦団（最大8体まで）
var team: Array[PieceData] = []
var max_team_size: int = 8

## 手持ちのコマ（レンチン待ち）
var inventory: Array[PieceData] = []

func _init(id: int = 0, name: String = "", ai: bool = false, difficulty: String = "normal") -> void:
	player_id = id
	player_name = name
	is_ai = ai
	ai_difficulty = difficulty
	reset_game_state()

## ゲーム状態をリセット
func reset_game_state() -> void:
	hp = max_hp
	current_power = 100
	turn = 1
	rank = 0
	wins = 0
	losses = 0
	team.clear()
	inventory.clear()

## ターン開始時の電力更新
func update_power_for_turn() -> void:
	current_power = 100 + (turn * 100)

## コマを購入（インベントリに追加）
func purchase_piece(piece: PieceData) -> bool:
	if inventory.size() < 10:  # インベントリ上限
		inventory.append(piece)
		return true
	return false

## コマをレンチン（戦団に追加）
func renchin_piece(piece: PieceData) -> bool:
	if team.size() >= max_team_size:
		return false

	if current_power < piece.required_power:
		return false

	if not inventory.has(piece):
		return false

	current_power -= piece.required_power
	inventory.erase(piece)
	team.append(piece)
	return true

## 戦団からコマを削除
func remove_from_team(piece: PieceData) -> void:
	team.erase(piece)
	current_power += piece.required_power

## ダメージを受ける
func take_damage(damage: int) -> void:
	hp -= damage
	if hp < 0:
		hp = 0

## 生存確認
func is_alive() -> bool:
	return hp > 0

## 戦闘結果を記録
func record_battle_result(won: bool, damage_taken: int = 0) -> void:
	if won:
		wins += 1
	else:
		losses += 1
		take_damage(damage_taken)

## 次のターンへ
func next_turn() -> void:
	turn += 1
	update_power_for_turn()

## 戦団の総合力を計算（AI用）
func get_team_power() -> int:
	var power = 0
	for piece in team:
		power += piece.attack + piece.health
	return power
