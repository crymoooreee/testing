<?php

header('Content-Type: application/json; charset=utf-8');

try {

    require_once __DIR__ . '/../config/database.php';

    $data = json_decode(
        file_get_contents("php://input"),
        true
    );

    if (!is_array($data)) {
        http_response_code(400);

        echo json_encode([
            "success" => false,
            "error" => "Invalid JSON"
        ]);

        exit;
    }

    $id = (int)($data["monsterId"] ?? 0);

    if ($id <= 0) {
        http_response_code(400);

        echo json_encode([
            "success" => false,
            "error" => "Invalid monsterId"
        ]);

        exit;
    }

    $stmt = $db->prepare(
        "SELECT id, name, danger_level, behavior_type, description
         FROM monsters
         WHERE id = ?"
    );

    $stmt->bind_param("i", $id);
    $stmt->execute();

    $result = $stmt->get_result();
    $monster = $result->fetch_assoc();

    if ($monster) {

        echo json_encode([
            "success" => true,
            "id" => (int)$monster["id"],
            "name" => $monster["name"],
            "danger_level" => (int)$monster["danger_level"],
            "behavior_type" => $monster["behavior_type"],
            "description" => $monster["description"]
        ], JSON_UNESCAPED_UNICODE);

    } else {

        http_response_code(404);

        echo json_encode([
            "success" => false,
            "error" => "Monster not found"
        ]);

    }

    $stmt->close();

} catch (Throwable $e) {

    error_log($e->getMessage());

    http_response_code(500);

    echo json_encode([
        "success" => false,
        "error" => "Internal server error"
    ]);

}
