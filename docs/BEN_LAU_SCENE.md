# Bố trí bản đồ Bến Lau trong Unity

Mở [BenLau.unity](../Assets/Scenes/BenLau.unity) và bật **Gizmos** trong Scene View. Đây là scene khởi chạy mặc định. Chọn GameObject **Bến Lau** để xem các tham chiếu trong component **Valley Map**.

| Nhóm trong Hierarchy | Chỉnh sửa |
|---|---|
| **01 · Địa hình** | Dời nền hoặc Hồ Gương. Vùng chặn bước xuống hồ là con của Hồ Gương. |
| **02 · Công trình và tương tác** | Dời nhà, giếng, bàn, đèn, cầu và cổng. Điểm tương tác lấy vị trí từ chính Transform của công trình. |
| **03 · Cây trang trí** | Nhân bản, dời hoặc đổi sprite cây. Dùng Sorting Order để điều chỉnh lớp. |
| **04 · Mốc gameplay** | Dời tâm ruộng, điểm xuất phát, tâm camera và hai điểm xuất hiện quái. |
| **05 · Vùng di chuyển** | Dời hoặc chỉnh Size của Biên đi bộ. Để thêm vật cản, gán BoxCollider2D hoặc CircleCollider2D vào danh sách **Blockers**. |

Gizmos hiển thị ô ruộng màu vàng, biên đi bộ màu xanh và vật cản màu đỏ. Khi dời nhà, xem lại **Điểm xuất phát** để tránh nhân vật xuất hiện trong tường. Chỉnh **View Width** và **View Height** để đổi khung tối thiểu của camera. Lưới ruộng giữ 6 × 4 vì bản lưu dùng chỉ số ô, nên dời cả cụm bằng mốc thay vì đổi số ô.

## Kiểm tra sau khi chỉnh map

1. Dời **Ruộng** hoặc **Giếng**, lưu scene và bấm Play. Kiểm tra ô hoạt động theo vị trí mới và collider của giếng đi cùng công trình.
2. Mở **Esc** trong lúc trỏ chuột vào luống. Click vào lớp phủ ngoài panel để xác nhận game dừng và ruộng không nhận thao tác.
3. Kiểm tra HUD và túi đồ ở 1280 × 720 và 1024 × 768. Chọn lần lượt sáu ô công cụ.
4. Xem **File → Build Settings**. Scene đầu tiên là **BenLau**. Mở bản lưu cũ và kiểm tra ngày, vật phẩm, cây đang trồng và ngoại hình.

## Cấu trúc script

- `Assets/Scripts/Gameplay` giữ vòng chơi và tương tác.
- `Assets/Scripts/Presentation` giữ HUD, bảng túi đồ, thanh công cụ và giao diện câu.
- `Assets/Scripts/Persistence` giữ dữ liệu lưu và nạp.
- `Assets/Scripts/World` giữ dữ liệu scene, kiểm tra đi bộ và Gizmos.

## HUD web ngang

Template `Assets/WebGLTemplates/MistValleyLandscape` đặt canvas 16:9 vào cửa sổ trình duyệt và giữ cùng HUD với bản PC. Template có trạng thái tải, báo lỗi và nút toàn màn hình. Scene **BenLau** và template này được chọn sẵn khi chạy **Farm → Build WebGL**. Cần cài **WebGL Build Support** cho Unity 2022.3.62f2 để xuất bản.

[Ảnh HUD bản Linux ở 1280 × 720](ben-lau-hud-preview.png). Bố cục đã được rà thêm ở 1024 × 768. Đã kiểm tra bản WebGL thật trong Chrome, gồm khung 16:9, menu Esc và dấu tiếng Việt. Bản build nằm trong Build/WebGL.
