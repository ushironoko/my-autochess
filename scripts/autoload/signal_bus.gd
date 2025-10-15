extends Node

## グローバルシグナルバス
## ゲーム全体のイベント通知を一元管理

# ゲームフロー
signal game_started()
signal game_ended(winner: PlayerData)
signal turn_started(turn_number: int)
signal turn_ended(turn_number: int)

# フェーズ
signal shop_phase_started()
signal shop_phase_ended()
signal battle_phase_started()
signal battle_phase_ended()

# ショップ
signal piece_purchased(player: PlayerData, piece: PieceData)
signal piece_renchined(player: PlayerData, piece: PieceData)
signal piece_sold(player: PlayerData, piece: PieceData)

# 戦闘
signal battle_started(player1: PlayerData, player2: PlayerData)
signal battle_ended(winner: PlayerData, loser: PlayerData)
signal piece_attacked(attacker: PieceData, target: PieceData, damage: int)
signal piece_defeated(piece: PieceData, owner: PlayerData)

# プレイヤー
signal player_damaged(player: PlayerData, damage: int)
signal player_defeated(player: PlayerData, final_rank: int)
signal player_rank_updated(player: PlayerData, new_rank: int)

# UI
signal power_updated(player: PlayerData, current_power: int, max_power: int)
signal team_updated(player: PlayerData, team: Array[PieceData])
signal inventory_updated(player: PlayerData, inventory: Array[PieceData])
