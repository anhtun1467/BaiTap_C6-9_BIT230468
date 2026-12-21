# DreamJumb64 · Bài tập Unity chương 6–9

**Hoàng Anh Tuấn** · **BIT230468** · **23IT3** · CMC University

**Video thuyết minh:** Chưa có liên kết. Điền URL video cá nhân (tối thiểu 5 phút, 720p, có giọng thật) trước khi nộp trên EduX.

## Chạy trong Unity

1. Thêm thư mục này trong Unity Hub và mở bằng **Unity 6000.4.5f1**.
2. Mở scene `Assets/Scenes/UI/Home.unity`, bấm Play, chọn **Chơi mới → Chọn bản đồ → Chọn màn → Chọn nhân vật → Bắt đầu chơi**.
3. Dùng **A/D** hoặc phím mũi tên để di chuyển, **Space** để nhảy, **E** cho kỹ năng, **Esc** để tạm dừng. Bạn cũng có thể bấm **II** trên HUD.
4. Nhặt tinh thể, chạm biển checkpoint rồi chọn **Lưu và về menu chính** trong bảng tạm dừng. Bấm **Tiếp tục** ở menu để mở lại màn. Có thể dừng Play và chạy lại để kiểm tra file lưu.

## Đối chiếu yêu cầu

| Mục | Thành phần đang chạy | Cách kiểm tra trong Editor |
|---|---|---|
| A1–A2 | `Explorer_Locomotion.png`, `SpriteRenderer`, `LevelBuilder.cs` | Trong `Assets/Resources/Lumen/Assignment`, mở sprite sheet với chế độ Multiple. Mỗi hàng có 6 ô, pivot đặt gần chân. Trong Hierarchy lúc Play, so sánh Background (thứ tự âm), Crystal/Enemy (5) và Hero visuals (10). |
| A3–A4 | `Explorer_Idle.anim`, `Explorer_Run.anim`, `Crystal_Bob.anim`, `Explorer.controller`, `SpriteAnimation.cs` | Xem các keyframe sprite của Idle/Run và keyframe Transform của Crystal. Mở Animator trên Hero visuals, đi qua lại trên mặt đất rồi thả phím. Theo dõi tham số `Speed` và state. |
| A5–A6 | `AssignmentCanvas.cs`, Canvas Overlay, hai Text và thanh máu Image Filled | Bấm Play để thấy Canvas và RectTransform trong Hierarchy. Thử 16:9 và 4:3. Nhặt tinh thể, quan sát điểm và thời gian. Theo dõi `Button.onClick.AddListener` ở menu. |
| A7–A8 | `Crystal.prefab`, `Enemy.prefab`, `EnemyFast.prefab`, `StageSpawner.prefab`, `AssignmentSpawner.cs` | Mở Prefab Mode, sau đó Play và xem các instance trong Collectibles/Enemies. EnemyFast kế thừa Enemy, có màu và tốc độ riêng. Ngoài Play Mode, kéo Enemy vào scene tạm, chỉnh Patrol Speed và thử Overrides → Apply. Tạo thay đổi thứ hai rồi thử Revert. Khôi phục giá trị gốc 1.65 nếu chỉ dùng để quay. |
| A9 | `ScoreStorage.cs`, `GameSettings.cs`, `SceneNavigation.cs` | Điểm cao và âm lượng dùng PlayerPrefs. Đối tượng DreamJumb Session dùng `DontDestroyOnLoad` để giữ điểm trong lúc chuyển từ Stage sang Result. Trang kết quả đọc điểm từ cùng session. |
| A10 | `SessionSaveData.cs`, `SessionSaveFile.cs`, `SessionStorage.cs`, `Rules.asset` | Nút Lưu game ghi JSON tại `Application.persistentDataPath/dreamjumb-session.json`. Tiếp tục đọc lại màn, nhân vật, điểm, máu, thời gian, checkpoint và các đối tượng đã thu thập hoặc đánh bại. Rules là ScriptableObject chứa điểm thưởng. |

## Quay và nộp bài

Quay theo thứ tự giới thiệu → Sprite → Animation → UI → Prefab → lưu dữ liệu → demo. Ở mỗi phần, giải thích khái niệm, mở asset hoặc đoạn C# tương ứng và chỉ hành vi trong game. Với phần Animation, mở Crystal trong Prefab Mode, chọn Crystal_Bob trong cửa sổ Animation rồi minh họa Record/Preview. Với phần lưu, dừng Play sau khi lưu ở checkpoint và chạy lại từ Home.

Nộp hai link trên EduX. Repository đặt Public. Video YouTube để Public hoặc Unlisted, hoặc bật quyền xem qua đường liên kết trên Drive. Kiểm tra cả hai trong cửa sổ ẩn danh.
