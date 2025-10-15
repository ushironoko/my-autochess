extends Resource
class_name PieceData

## コマのデータクラス
## コマの基本情報と戦闘パラメータを保持

@export var id: String = ""
@export var piece_name: String = ""
@export var race: String = ""
@export var attack: int = 0
@export var health: int = 0
@export var max_health: int = 0
@export var required_power: int = 0
@export var rarity: String = "common"
@export var ability: String = ""

## 戦闘中の動的なステータス
var current_health: int = 0
var attack_bonus: int = 0
var defense_bonus: int = 0
var crit_rate: float = 0.0
var evasion_rate: float = 0.0
var is_stunned: bool = false
var is_frozen: bool = false

func _init(data: Dictionary = {}) -> void:
	if data.is_empty():
		return

	id = data.get("id", "")
	piece_name = data.get("name", "")
	race = data.get("race", "")
	attack = data.get("attack", 0)
	health = data.get("health", 0)
	max_health = health
	current_health = health
	required_power = data.get("required_power", 0)
	rarity = data.get("rarity", "common")
	ability = data.get("ability", "")

## コマの複製を作成（戦闘用）
func duplicate_piece() -> PieceData:
	var new_piece = PieceData.new()
	new_piece.id = id
	new_piece.piece_name = piece_name
	new_piece.race = race
	new_piece.attack = attack
	new_piece.health = health
	new_piece.max_health = max_health
	new_piece.current_health = current_health
	new_piece.required_power = required_power
	new_piece.rarity = rarity
	new_piece.ability = ability
	return new_piece

## 総攻撃力を取得
func get_total_attack() -> int:
	return attack + attack_bonus

## ダメージを受ける
func take_damage(damage: int) -> void:
	var actual_damage = max(0, damage - defense_bonus)
	current_health -= actual_damage
	if current_health < 0:
		current_health = 0

## 回復
func heal(amount: int) -> void:
	current_health += amount
	if current_health > max_health:
		current_health = max_health

## 生存確認
func is_alive() -> bool:
	return current_health > 0

## ステータスリセット（戦闘開始時）
func reset_combat_stats() -> void:
	current_health = max_health
	attack_bonus = 0
	defense_bonus = 0
	crit_rate = 0.0
	evasion_rate = 0.0
	is_stunned = false
	is_frozen = false
