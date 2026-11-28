# Thung Lũng Đèn Sương

Prototype offline của **Mist Lantern Valley**, chạy bằng Unity 2022.3.62f2. Mở scene `Assets/Scenes/BenLau.unity` và bấm Play.

| Điều khiển | Hành động |
|---|---|
| WASD hoặc phím mũi tên | Di chuyển 8 hướng |
| 1–6 | Chọn cuốc, bình tưới, hai loại hạt, cần câu và kiếm |
| Click hoặc E trên ruộng | Dùng công cụ, thu cây chín |
| E gần giếng, cầu gỗ, bàn, nhà hoặc đèn | Tương tác với địa điểm |
| F hoặc click khi chọn kiếm | Đánh thường |
| Space | Né |
| Esc / F5 | Menu tạm dừng / lưu giữa ngày |

Trong **Esc → Nhân vật**, bấm để đổi ngoại hình nam hoặc nữ. Lựa chọn được lưu vào tiến độ hiện tại.

Chăm hai cây củ cải gần chín, thử thả câu từ cầu gỗ, rồi vào bìa phế tích để kiếm quặng. Đèn thử nghiệm nhận 6 củ cải, 3 cá và 10 quặng. Tại nhà có thể gửi nông sản và cá bán hoặc nghỉ. Bàn nông trại dùng để mua hạt và làm món.

## Bản build

Tài liệu thiết kế ưu tiên PC. Chọn mục tiêu Standalone trong **File → Build Settings** và cài module tương ứng nếu Unity chưa có.

`Build/WebGL` chứa bản web Thung Lũng Đèn Sương. Để xuất lại, cài WebGL Build Support cho Unity 2022.3.62f2 rồi dùng **Farm → Build WebGL**. Vercel phục vụ trực tiếp thư mục này. Khi cập nhật bản web, commit mã nguồn và các tệp build rồi push nhánh được liên kết với Vercel.

Xem [đối chiếu GDD mới](docs/MIST_VALLEY_IMPLEMENTATION.md) và [bàn giao](CODEX_HANDOFF.md).

## Chỉnh map

Trong scene **BenLau**, bật Gizmos rồi chỉnh các nhóm địa hình, công trình, mốc gameplay và vùng di chuyển trong Hierarchy. [Hướng dẫn bố trí scene](docs/BEN_LAU_SCENE.md).
