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

$nickname = trim(
    $data["nickname"] ?? ""
);

if (empty($nickname))
{
    echo json_encode([
        "success" => false,
        "error" => "Nickname is empty"
    ]);

    exit;
}

$stmt = $mysqli->prepare(
    "SELECT id FROM players WHERE nickname = ?"
);

$stmt->bind_param(
    "s",
    $nickname
);

$stmt->execute();

$result = $stmt->get_result();

if ($row = $result->fetch_assoc())
{
    echo json_encode([
        "success" => true,
        "playerId" => (int)$row["id"]
    ]);

    exit;
}

$stmt = $mysqli->prepare(
    "INSERT INTO players (nickname)
     VALUES (?)"
);

$stmt->bind_param(
    "s",
    $nickname
);

$stmt->execute();

echo json_encode([
    "success" => true,
    "playerId" => $mysqli->insert_id
]);