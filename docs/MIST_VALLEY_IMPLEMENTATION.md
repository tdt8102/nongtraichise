# Thung Lũng Đèn Sương trong Unity

Bản hiện tại là lát cắt offline đầu tiên. [GDD v0.1](GDD_Thung_Lung_Den_Suong_v0.1.md) mô tả cả lát cắt, MVP và bản 1.0. Unity 2022.3.62f2 tiếp tục là engine của repo.

| Hạng mục | Lát cắt hiện tại |
|---|---|
| Bến Lau | Đi 8 hướng qua một bản đồ có nhà, ruộng, giếng, bàn, hồ và bìa phế tích |
| Nhịp ngày | 06:00–24:00, 1 giây thực tương ứng 1 phút game, 100 HP và 120 thể lực, tự về lúc nửa đêm còn 90 thể lực sáng hôm sau |
| Trồng trọt | 4 hạt củ cải ban đầu, 2 cây hướng dẫn gần chín, hai cây theo dữ liệu GDD, bình 20 lượt, nạp tại giếng |
| Hồ Gương | Cá rô lá, cá diếc bạc trước 18:00, cá lóc lau. Câu thường và thư giãn |
| Phế tích | Giọt sương và bọ đá, báo vị trí đòn, đánh thường, né, xử lý gục solo. Bọ đá cho quặng, cả hai hồi sinh sáng hôm sau |
| Kinh tế | 500 G ban đầu, mua hạt, gửi bán cuối ngày, 3 công thức, dùng thức ăn |
| Đèn cổ | Điểm kết thúc thử nghiệm, dùng 6 củ cải, 3 cá và 10 quặng. Lõi boss thuộc tuyến MVP |
| Lưu cục bộ | Checkpoint khi sang ngày, F5, lưu từ menu và tự lưu mỗi 5 phút chơi. Có bản dự phòng PlayerPrefs, vị trí nạp tại nhà |

Các hạng mục tiếp theo gồm phòng phế tích riêng, NPC và hướng dẫn theo nhiệm vụ, mùa và thời tiết, túi có giới hạn, gói animation và âm thanh, NPC/boss/cầu cho MVP, rồi mô hình host và kiểm thử Internet co-op. Bản lưu thử nghiệm chưa có journal, thay file nguyên tử hay migration. Các mô hình đó là điều kiện cần cho giao dịch và co-op theo GDD.

## Asset đồ họa

Hai atlas ImageGen chuyển tông concept sang pixel art nhiệt đới với mái ngói đỏ, đá phủ rêu, nước xanh, ánh đèn hổ phách và công cụ có viền rõ. Bộ tách có **28 PNG RGBA** với thiết lập import Point và alpha trong Unity.

- [Atlas bản đồ, nhân vật và củ cải](mist-world-atlas.png)
- [Atlas nền, cà rốt, quái và công cụ](mist-tools-atlas.png)
- [Ảnh chụp bản Unity Linux ở 1440 × 810](mist-valley-preview.png)

File riêng nằm trong `Assets/Art/Mist/Resources/MistValley`. Game dùng các lớp địa hình, đạo cụ, cây, nhân vật và đòn báo riêng. Nền đường đất là một ảnh pixel art riêng của ImageGen. Một số dấu hiệu độ ẩm, lựa chọn và hiệu ứng ngắn dùng lại bộ cũ.

## Checklist chơi tay

- [ ] Mở scene BenLau, đi bằng WASD và phím mũi tên. Xác nhận thấy gợi ý E ở nhà, bàn, giếng, hồ và đèn.
- [ ] Tưới hai cây hướng dẫn, nghỉ và hái. Gieo mới để kiểm tra củ cải 4 đêm, cà rốt 5 đêm, tưới lặp không tốn lượt và bỏ tưới dừng tăng trưởng.
- [ ] Nạp lại bình ở giếng. Thử ngủ thường và chờ qua 24:00 để đối chiếu 120 và 90 thể lực.
- [ ] Thả cần tại cầu gỗ, thử cả hai chế độ. Kiểm tra thả câu tốn 4 thể lực, chờ 3–8 giây, cá có thể thoát và cá diếc bạc xuất hiện trước 18:00.
- [ ] Dùng kiếm và né báo đòn với cả hai quái. Kiểm tra gục đưa về nhà với 50 HP và tiền phạt có giới hạn.
- [ ] Thử mua hạt, chế món, ăn hoặc gửi bán. So số G và nguyên liệu trước, sau giao dịch và qua đêm.
- [ ] Tích đủ 6 củ cải, 3 cá, 10 quặng rồi thắp đèn. Tương tác lần hai để kiểm tra vật phẩm chỉ bị trừ một lần.
- [ ] Lưu giữa ngày, khởi động lại, đối chiếu tiền, túi, ô đất và tiến độ đèn. Lặp lại sau khi chốt bán qua đêm.
