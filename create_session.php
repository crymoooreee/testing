<?php

header('Content-Type: application/json');

$mysqli = new mysqli(
    "localhost",
    "pixelvpn",
    "T018617b_",
    "fear_night"
);

if ($mysqli->connect_error)
{
    die(json_encode([
        "success" => false,
        "error" => $mysqli->connect_error
    ]));
}

$data = json_decode(
    file_get_contents("php://input"),
    true
);

$playerId = (int)($data["playerId"] ?? 0);
$difficulty = $data["difficulty"] ?? "Normal";

$stmt = $mysqli->prepare(
    "INSERT INTO game_sessions
    (
        player_id,
        difficulty,
        start_time
    )
    VALUES
    (
        ?,
        ?,
        NOW()
    )"
);

$stmt->bind_param(
    "is",
    $playerId,
    $difficulty
);

$stmt->execute();

echo json_encode([
    "success" => true,
    "sessionId" => $mysqli->insert_id
]);