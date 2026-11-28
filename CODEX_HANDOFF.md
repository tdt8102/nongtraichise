# Bàn giao Nông trại Chise

- **Giai đoạn** — Prototype. Màn chơi Main dùng art anime pastel trong vòng gieo, tưới và thu hoạch.
- **Tích hợp** — `Assets/Scripts/FarmGame.cs` tải 19 ảnh từ `Assets/Art/Pastel/Resources/ChisePastel`. Ba ảnh ô khóa, mục tiêu và cài đặt nằm cạnh thư mục Resources, dành cho các tính năng tương ứng trong GDD. Hai bảng tổng hợp ở `docs/`.
- **Kiểm tra** — Unity 2022.3.62f2 import và biên dịch thành công. Smoke test tạm chạy scene Main trong Play Mode headless, xác nhận 24 ô, 19 ảnh tải được, hai loại cây đổi đúng ba giai đoạn, nước và hiệu ứng cập nhật đúng, xu đi từ 10 qua 7, 15, 5 đến 40. Test gọi handler trực tiếp và đặt tiến độ tại các mốc chuyển sprite. Đã dọn script kiểm tra tạm.
- **Điểm còn mở** — Unity 2022.3.62f2 trên máy thiếu WebGL Build Support. Build đã commit vẫn là bản cũ. Bố cục hiển thị và thao tác chuột/chạm chưa được xác minh trên bản chạy có đồ họa.
- **Bước tiếp theo** — Có WebGL Build Support rồi chạy Farm → Build WebGL, sau đó kiểm tra chơi trên trình duyệt desktop và viewport điện thoại, gồm độ đọc chữ tiếng Việt và vùng chạm nút hạt.

## Prototype canh tác theo ngày

- **Luật** — Chọn cuốc, bình tưới hoặc hạt bằng nút hay phím 1–4. Xới, gieo và tưới dùng thể lực. Nghỉ hồi 16 thể lực, cho cây đã tưới lớn thêm một nấc và trả xu gửi bán. Bấm cây chín để thu hoạch. Cà rốt cần 2 đêm, bắp cần 4 đêm.
- **Tệp** — Gameplay và HUD trong `Assets/Scripts/FarmGame.cs`. Quy tắc bản thử nghiệm ghi ở đầu `docs/GDD.md`.
- **Kiểm tra** — Play Mode headless trên bản sao tạm bằng Unity 2022.3.62f2. Kịch bản kiểm tra gieo sai ô, chống trừ thể lực khi tưới lặp, đêm khô, cả hai loại cây, thanh toán một lần, hết thể lực và hạt hỗ trợ. Log `/tmp/chise-day-smoke-copy.log`.
- **Điểm còn mở** — Phiên chơi trong bộ nhớ. Cần kiểm tra HUD và thao tác thực tế trong cửa sổ Game. WebGL cần build lại với module tương ứng.

## Thung Lũng Đèn Sương

- **Giai đoạn** — Lát cắt offline đầu tiên của GDD v0.1. Scene Main mở Bến Lau với ruộng, hồ, phế tích nhỏ và đèn thử nghiệm.
- **Tệp chính** — `FarmGame.cs` giữ canh tác. `FarmGame.Valley.cs` nối di chuyển, HUD, câu cá, combat, kinh tế và đèn. `FarmGame.Save.cs` giữ checkpoint. `Assets/Art/Mist` có 28 sprite RGBA và một ảnh nền pixel art với import metadata.
- **Kiểm tra** — Unity 2022.3.62f2 chạy Play Mode headless trên bản sao tạm. Qua test import 29 ảnh, hai loại cây, ba kết quả câu cá, hai quái, chế tạo, chốt bán, thắp đèn, lưu và phục hồi dự phòng. Smoke test dùng handler trực tiếp. Đã build Linux tạm và rà cảnh, HUD lúc mở ở 1440 × 810. Chưa chơi tay trọn vòng.
- **Rủi ro** — Save cục bộ chưa có journal. Bộ WebGL đã commit là game trước khi chuyển GDD. Hai chế độ câu, hướng dẫn và cân bằng cần playtest. Co-op, NPC, boss và các điều kiện MVP còn mở.
- **Bước sau** — Chạy checklist trong `docs/MIST_VALLEY_IMPLEMENTATION.md`. Làm thử nghiệm đồng bộ hai client, quyền sở hữu giao dịch và lưu checkpoint trước khi mở rộng nội dung.

## Ngoại hình nhân vật và hiệu ứng

- Menu Esc cho phép đổi nhân vật nam hoặc nữ. Sprite nữ da trắng hồng, tóc tết. Lựa chọn lưu cùng tiến độ, bản lưu cũ mở với nhân vật nam.
- Ba VFX mới là nước tưới, tia sáng thu hoạch và vệt kiếm. Cả hai ngoại hình dùng chuyển động nghiêng, nảy và co giãn khi đi, né, dùng công cụ. Bộ này dùng sprite tĩnh kết hợp chuyển động runtime.
- Play Mode headless qua kiểm tra đổi sprite giữ nguyên vị trí, nạp lựa chọn nữ, bản lưu cũ, chuyển động và ba VFX. Log `/tmp/mist-avatar-vfx-smoke-final.log`.

## Scene thiết kế Bến Lau và HUD

- **Scene** — `Assets/Scenes/BenLau.unity` thay scene Main, giữ GUID. Công trình và nền hiển thị trong editor. Mốc ruộng, xuất phát, camera, quái và vùng va chạm chỉnh trong Hierarchy. Build Settings và menu WebGL trỏ tới scene mới.
- **Cấu trúc** — Script tách theo Gameplay, Presentation, Persistence và World. HUD có menu phủ, thanh công cụ và trạng thái tập trung, cùng template web ngang 16:9.
- **Xác minh** — Unity Play Mode đạt test scene mặc định, ruộng theo mốc, collider theo giếng, chặn click qua menu và tải save trước đây. Linux build thành công, đã rà HUD ở 1280 × 720, 1024 × 768 và menu ở 1280 × 720. Chrome thử template bằng loader mô phỏng, đạt tỉ lệ 16:9 và báo lỗi khi loader thiếu.
- **Còn mở** — Máy thiếu WebGL Build Support. Bước tiếp theo là xuất WebGL rồi kiểm tra chuột, bàn phím, âm thanh và toàn màn hình trên trình duyệt bằng bản Unity thật.

## Kiểm tra build WebGL

- **Build** — Unity 2022.3.62f2 đã có WebGL Build Support. Build thành công trên bản sao tạm và đồng bộ đầu ra đã kiểm tra vào `Build/WebGL`.
- **Xác minh** — Chrome tải scene Bến Lau qua HTTP cục bộ, giữ 16:9 và mở menu Esc. Đã nhúng Noto Sans và kiểm tra trực quan HUD tiếng Việt sau build. Unity log ở `/tmp/mist-webgl-release.log`.
- **GitHub và Vercel** — GitHub `main` còn ở `d04872a` tại thời điểm kiểm tra. Cấu hình Vercel trỏ `Build/WebGL`. Chưa commit, push hay xác minh project Vercel liên kết với repo.

## Hiệu ứng môi trường Bến Lau

- `ValleyAmbience.cs` gắn dòng thác, gợn nước và quầng đèn vào sprite hồ và đèn đang có trong scene. Hiệu ứng theo đồng hồ mô phỏng và dừng khi mở menu.
- Play Mode đạt kiểm tra chuyển động nước, đèn tắt trước khi khôi phục, quầng đèn dao động sau khi khôi phục, tạm dừng, collider và nạp save. Build WebGL thành công. Chrome xác nhận hai vùng thác và cầu câu có thay đổi giữa hai khung hình.
- Đầu ra mới đã đồng bộ vào `Build/WebGL`. Chưa push hoặc deploy.
