extends Node

## コマデータベース
## pieces.jsonからコマとシナジーデータを読み込み管理

var pieces: Dictionary = {}  # id -> PieceData
var races: Dictionary = {}   # race_id -> シナジー情報
var pieces_by_race: Dictionary = {}  # race -> Array[PieceData]
var pieces_by_rarity: Dictionary = {}  # rarity -> Array[PieceData]

func _ready() -> void:
	load_pieces_data()

## JSONからコマデータを読み込み
func load_pieces_data() -> void:
	var file_path = "res://data/pieces.json"

	if not FileAccess.file_exists(file_path):
		push_error("pieces.json が見つかりません: " + file_path)
		return

	var file = FileAccess.open(file_path, FileAccess.READ)
	if file == null:
		push_error("pieces.json を開けませんでした")
		return

	var json_string = file.get_as_text()
	file.close()

	var json = JSON.new()
	var parse_result = json.parse(json_string)

	if parse_result != OK:
		push_error("JSONのパースに失敗しました: " + json.get_error_message())
		return

	var data = json.data

	# コマデータの読み込み
	if data.has("pieces"):
		for piece_data in data["pieces"]:
			var piece = PieceData.new(piece_data)
			pieces[piece.id] = piece

			# 種族別に分類
			if not pieces_by_race.has(piece.race):
				pieces_by_race[piece.race] = []
			pieces_by_race[piece.race].append(piece)

			# レアリティ別に分類
			if not pieces_by_rarity.has(piece.rarity):
				pieces_by_rarity[piece.rarity] = []
			pieces_by_rarity[piece.rarity].append(piece)

	# 種族データの読み込み
	if data.has("races"):
		for race_data in data["races"]:
			races[race_data["id"]] = race_data

	print("コマデータ読み込み完了: ", pieces.size(), "種類")

## IDからコマを取得
func get_piece(piece_id: String) -> PieceData:
	if pieces.has(piece_id):
		return pieces[piece_id].duplicate_piece()
	return null

## ランダムなコマを取得
func get_random_piece() -> PieceData:
	var all_pieces = pieces.values()
	if all_pieces.is_empty():
		return null
	return all_pieces[randi() % all_pieces.size()].duplicate_piece()

## レアリティ重み付きでランダムなコマを取得
func get_random_piece_weighted() -> PieceData:
	var rand_value = randf()
	var rarity: String

	# レアリティの出現確率
	# コモン: 70%, レア: 25%, エピック: 5%
	if rand_value < 0.70:
		rarity = "common"
	elif rand_value < 0.95:
		rarity = "rare"
	else:
		rarity = "epic"

	if pieces_by_rarity.has(rarity) and not pieces_by_rarity[rarity].is_empty():
		var rarity_pieces = pieces_by_rarity[rarity]
		return rarity_pieces[randi() % rarity_pieces.size()].duplicate_piece()

	return get_random_piece()

## 指定した数のランダムなコマを取得
func get_random_pieces(count: int, weighted: bool = true) -> Array[PieceData]:
	var result: Array[PieceData] = []
	for i in range(count):
		var piece = get_random_piece_weighted() if weighted else get_random_piece()
		if piece != null:
			result.append(piece)
	return result

## 種族のシナジー情報を取得
func get_race_synergy(race_id: String) -> Dictionary:
	return races.get(race_id, {})

## シナジー効果を取得
func get_synergy_effect(race_id: String, count: int) -> Dictionary:
	var race_data = get_race_synergy(race_id)
	if not race_data.has("synergy"):
		return {}

	var synergies = race_data["synergy"]
	var active_synergy = {}

	# 該当するシナジーを取得（カウントが一致する最大のもの）
	for synergy in synergies:
		if synergy["count"] <= count:
			active_synergy = synergy

	return active_synergy

## 全種族を取得
func get_all_races() -> Array:
	return races.keys()
