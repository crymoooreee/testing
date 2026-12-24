```php
<?php

header('Content-Type: application/json; charset=utf-8');

try {
    require_once __DIR__ . '/../config/database.php';

    $data = json_decode(file_get_contents("php://input"), true);

    $noteId = (int)($data["noteId"] ?? 0);

    if ($noteId <= 0) {
        http_response_code(400);
        echo json_encode(["success" => false]);
        exit;
    }

    $stmt = $db->prepare(
        "SELECT id, title, content, location
         FROM notes
         WHERE id = ?"
    );

    $stmt->bind_param("i", $noteId);
    $stmt->execute();

    $result = $stmt->get_result();
    $row = $result->fetch_assoc();

    if ($row) {
        echo json_encode([
            "success" => true,
            "id" => (int)$row["id"],
            "title" => $row["title"],
            "content" => $row["content"],
            "location" => $row["location"]
        ], JSON_UNESCAPED_UNICODE);
    } else {
        http_response_code(404);
        echo json_encode(["success" => false]);
    }

    $stmt->close();

} catch (Throwable $e) {
    error_log($e->getMessage());
    http_response_code(500);
    echo json_encode(["success" => false]);
}
```