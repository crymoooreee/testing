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
$playTime = (int)($data["playTime"] ?? 0);
$notesFound = (int)($data["notesFound"] ?? 0);
$deaths = (int)($data["deaths"] ?? 0);
$monsterEncounters = (int)($data["monsterEncounters"] ?? 0);

$stmt = $mysqli->prepare(
    "UPDATE player_statistics
     SET total_play_time = ?,
         notes_found = ?,
         deaths = ?,
         monster_encounters = ?
     WHERE player_id = ?"
);

$stmt->bind_param(
    "iiiii",
    $playTime,
    $notesFound,
    $deaths,
    $monsterEncounters,
    $playerId
);

$stmt->execute();

echo json_encode([
    "success" => true
]);