# Game Design Document — Nông trại Chise

**Phiên bản 0.1 · Bản thiết kế đề xuất · 25/11/2026**

## Cập nhật prototype theo ngày

Bản thử nghiệm hiện tại dùng chu kỳ ngày thay cho thời gian lớn tính bằng giây ở các mục bên dưới. Mỗi ngày bắt đầu với 16 thể lực. Xới, gieo và tưới thành công dùng 1 điểm mỗi lần. Đất đã xới dùng lại được. Mỗi ô chỉ cần tưới một lần mỗi ngày. Bấm **Nghỉ** để sang ngày mới, hồi thể lực và tăng một nấc cho từng cây đã tưới. Cà rốt cần 2 đêm được tưới, bắp cần 4 đêm. Hai loại hạt giữ giá 3 và 10 xu, sản phẩm giữ giá bán 8 và 35 xu. Thu hoạch gửi sản phẩm đi bán, nhận tiền vào sáng hôm sau. Khi hết vốn, vườn trống và không có khoản chờ nhận, chọn cà rốt để gieo một hạt hỗ trợ.

## 1. Tầm nhìn

Nông trại Chise là game nông trại 2D một người chơi trên trình duyệt. Người chơi chăm một mảnh vườn nhỏ, dùng tiền thu hoạch để mua hạt và mở thêm đất. Một phiên chơi mục tiêu kéo dài 5–10 phút. Người chơi có thể dừng giữa chừng và quay lại tiếp tục.

- **Đối tượng** — Người thích game thư giãn, muốn hiểu cách chơi ngay trong lượt đầu.
- **Trải nghiệm cốt lõi** — Nhìn màu đất và hình dáng cây để biết cần làm gì tiếp theo. Mỗi lần gieo, tưới và thu hoạch đều có phản hồi ngay.
- **Quyết định chính** — Cà rốt quay vòng vốn nhanh. Bắp lãi nhiều hơn mỗi ô nhưng cần nhiều vốn và lượt tưới hơn. Mở đất giúp trồng song song nhưng giảm lượng xu dành cho hạt.
- **Bối cảnh** — Một khu vườn nhỏ vào buổi sáng. Chise là tên nông trại. Phiên bản đầu kể câu chuyện khôi phục khu vườn qua các mốc tiến độ và thay đổi trực quan trên bản đồ.

## 2. Phạm vi phiên bản đầu

| Hạng mục | Prototype trong repo | Mục tiêu bản 1.0 |
|---|---|---|
| Bản đồ | Lưới 6 × 4, toàn bộ đất dùng được | Cùng lưới, mở 8 ô qua hai đợt |
| Cây trồng | Cà rốt, bắp | Giữ hai cây và bộ thông số gốc |
| Kinh tế | Trừ xu khi gieo, cộng xu khi thu hoạch | Thêm giá mở đất, thưởng lần đầu và cách khôi phục vốn |
| Giao diện | Một màn hình Unity, thao tác chuột | Chuột, chạm, bàn phím, hướng dẫn lượt đầu và bảng mục tiêu |
| Tiến độ | Trạng thái trong bộ nhớ | Tự lưu trên trình duyệt, tiếp tục phiên trước |
| Đồ họa | Hình vuông và hình tròn sinh lúc chạy | Sprite 2D riêng cho đất và các giai đoạn cây, hiệu ứng ngắn |
| Phân phối | WebGL đã commit, có cấu hình Vercel | WebGL trên desktop và thiết bị di động mục tiêu |

Phạm vi 1.0 dừng ở vòng lặp trồng và mở đất. Kho đồ, bán thủ công, vật nuôi, thời tiết, mùa, NPC, nhiều người chơi và đồng bộ đám mây dành cho các đợt thiết kế sau nếu cần.

## 3. Hành trình người chơi

1. **Vào vườn.** Lần đầu mở game, người chơi thấy 10 xu, 8 ô đất có thể dùng và hạt cà rốt đang được chọn. Bảng mục tiêu chỉ một việc cần làm là gieo cà rốt.
2. **Chăm cây đầu tiên.** Gieo xong, hướng dẫn chỉ vào cây vừa gieo. Đất sẫm hơn khi tưới. Khi đất khô, cây giữ nguyên tiến độ và hiện biểu tượng giọt nước rỗng. Người chơi tưới lại đến khi cây chín.
3. **Thu hoạch và tái đầu tư.** Cây chín có hình dáng riêng. Thu hoạch trả xu ngay và cập nhật mục tiêu. Sau lượt đầu, người chơi có thể trồng nhiều ô, chọn bắp và quyết định lúc mở đất.
4. **Hoàn thành khu vườn.** Mở cả 24 ô và thu hoạch đủ hai loại cây. Game báo hoàn thành một lần. Người chơi có thể tiếp tục trồng trên cùng khu vườn.

Hướng dẫn phản ứng với hành động thực tế và không khóa các ô khác. Nếu người chơi đã làm một bước trước khi được nhắc, tiến độ vẫn được ghi nhận. Sau khi kết thúc, có thể đọc lại hướng dẫn từ menu.

## 4. Bản đồ và mở đất

Lưới có 6 cột và 4 hàng. Hàng 1 ở phía trên, cột 1 ở bên trái. Các cụm mở từ giữa ra hai bên.

| Cụm | Vị trí | Điều kiện mua | Giá |
|---|---|---|---:|
| Khởi đầu | Cột 3–4, cả 4 hàng | Có sẵn | 0 xu |
| Mở rộng 1 | Cột 2 và 5, cả 4 hàng | Thu hoạch ít nhất 3 cây bất kỳ | 30 xu |
| Mở rộng 2 | Cột 1 và 6, cả 4 hàng | Đã mua cụm 1 và thu hoạch ít nhất 2 cây bắp | 90 xu |

Chạm một ô khóa mở bảng điều kiện và giá của cả cụm. Bấm **Mở đất** mới thực hiện mua. Nếu đủ điều kiện và xu, trừ tiền một lần rồi mở cả cụm thành đất trống. Nếu thiếu điều kiện, hiển thị phần còn thiếu. Các lần thu hoạch bắp trước khi mua cụm 1 vẫn được tính.

## 5. Luật gieo, tưới và thu hoạch

| Trạng thái ô | Thao tác chính | Kết quả |
|---|---|---|
| Đất khóa | Chọn ô | Xem điều kiện mở cụm |
| Đất trống | Chọn ô khi đã chọn hạt | Đủ xu thì gieo, trừ giá hạt và đặt tiến độ về 0. Thiếu xu thì báo giá và giữ nguyên trạng thái |
| Cây non trên đất khô | Chọn ô | Tưới, đất ẩm trong 6 giây chơi |
| Cây non trên đất ẩm | Chọn ô | Làm mới thời gian ẩm về 6 giây, giữ tiến độ cây |
| Cây chín | Chọn ô | Cộng xu, tăng bộ đếm thu hoạch, trả ô về đất trống và khô |

- Gieo hạt tạo cây trên đất khô. Mỗi ô có tiến độ và thời gian ẩm riêng. Tưới miễn phí.
- Cây lớn theo số giây thực tế đất ẩm trong lúc game hoạt động. Hết ẩm thì dừng tăng tiến độ. Cây giữ nguyên khi đất khô hoặc khi đã chín.
- Khi đạt đủ thời gian lớn, ô ưu tiên hành động thu hoạch. Một lần chạm, click hoặc nhấn phím kích hoạt chỉ tạo một hành động.
- Khi đóng tab, chuyển tab, mở menu tạm dừng hoặc mở hộp thoại xác nhận, đồng hồ ẩm và tăng trưởng dừng. Khi quay lại, tính tiếp từ thời gian còn lại, kể cả sau khi tải lại trang.
- Nước tưới chỉ tác động lên ô được chọn. Phiên bản đầu dùng từng ô, với thao tác riêng cho mỗi lần gieo, tưới và thu hoạch.

## 6. Kinh tế và tiến độ

| Cây | Giá hạt | Thu về | Lãi mỗi cây | Thời gian ẩm cần | Lượt tưới tối thiểu |
|---|---:|---:|---:|---:|---:|
| Cà rốt | 3 xu | 8 xu | 5 xu | 8 giây | 2 |
| Bắp | 10 xu | 35 xu | 25 xu | 20 giây | 4 |

Thời gian trong bảng là tổng thời gian đất ẩm. Thời gian hoàn thành thực tế phụ thuộc vào lúc người chơi tưới lại. Tất cả hạt có sẵn từ đầu. Mỗi cây được bán ngay khi thu hoạch, với giá cố định. Xu là số nguyên và số dư tối thiểu là 0.

| Mục tiêu | Điều kiện | Kết quả |
|---|---|---|
| Vụ đầu tiên | Thu hoạch một cây bất kỳ | Thưởng một lần 5 xu |
| Mở rộng vườn | Mua cụm đất 1 | Có thể dùng 16 ô |
| Hoàn thành khu vườn | Mua cụm đất 2, đã thu hoạch ít nhất 6 cà rốt và 4 bắp | Hiện màn hình hoàn thành và tiếp tục chơi |

Một lộ trình kiểm tra kinh tế là thu 3 cà rốt từ vốn 10 xu để đạt 30 xu sau thưởng. Người chơi có thể giữ vốn bằng cách chờ mua đất: trồng thêm 2 cà rốt để có 40 xu, mua cụm 1 còn 10 xu, rồi tái đầu tư bắp. Bốn cây bắp đem lại 100 xu lãi. Thêm cây cà rốt thứ 6 là đủ điều kiện hoàn thành sau khi mua cụm cuối. Các con số mở đất và thưởng trong bảng là giá trị cân bằng ban đầu dành cho playtest.

### Khôi phục vốn

Khi số dư dưới 3 xu và tất cả ô mở đều trống, nút **Nhận hạt hỗ trợ** xuất hiện. Nút cấp đúng một lượt gieo cà rốt miễn phí và ưu tiên lượt miễn phí này khi người chơi gieo. Nút ẩn trong lúc lượt hỗ trợ còn tồn tại hoặc trong vườn còn cây. Sau khi thu hoạch, người chơi nhận giá bán bình thường. Quy tắc này cũng áp dụng nếu mua đất và dùng hết tiền.

## 7. Giao diện và điều khiển

- **Màn hình vườn** — Xu và nút cài đặt ở trên. Bảng mục tiêu thu gọn hiển thị mục tiêu kế tiếp và số cần đạt. Lưới ở giữa. Thanh hạt ở dưới, ghi tên, giá và dấu chọn. Hướng dẫn theo ngữ cảnh đặt gần lưới, chừa vùng thao tác.
- **Trạng thái ô** — Đất khóa có biểu tượng khóa. Đất ẩm có màu sẫm và biểu tượng giọt nước khi xem chi tiết. Cây khô có giọt nước rỗng. Cây chín có hình sản phẩm rõ ràng và viền sáng nhẹ. Dùng cả hình và màu để phân biệt trạng thái.
- **Bảng chi tiết** — Khi đưa chuột hoặc focus vào ô, hiện loại cây, trạng thái và tiến độ. Trên cảm ứng, chạm hành động trực tiếp, vùng thông báo mô tả kết quả của ô vừa chạm. Bảng chi tiết không cản thao tác trên lưới.
- **Điều khiển** — Click trái hoặc chạm một lần để chọn hạt và thao tác ô. Tab chuyển giữa nhóm điều khiển, phím mũi tên di chuyển focus trong lưới, Enter hoặc Space thao tác ô, phím 1 và 2 chọn hạt. Escape đóng hộp thoại hoặc mở tạm dừng khi đang ở vườn. Khi đóng hộp thoại, trả focus về nút đã mở.
- **Bố cục** — Thiết kế cho màn hình ngang desktop và màn hình dọc điện thoại. Mục tiêu kích thước vùng chạm tối thiểu 44 × 44 CSS px ở viewport 360 × 640. Chữ tiếng Việt đầy đủ dấu, nút và thông báo có tương phản rõ, thao tác thường dùng đều thực hiện được bằng bàn phím.
- **Cài đặt** — Bật/tắt nhạc, hiệu ứng âm thanh và chuyển động trang trí. Có mục xem lại hướng dẫn và mục bắt đầu lại với xác nhận xóa tiến độ.
- **Hoàn thành** — Hiện số ô mở, số cây đã thu và nút **Tiếp tục chăm vườn**. Khi quay lại, mục tiêu hoàn thành vẫn truy cập được từ bảng mục tiêu.

## 8. Hình ảnh, âm thanh và nội dung

Góc nhìn từ trên xuống, cây và ô đất đọc rõ trên màn hình nhỏ. Bảng màu dùng nền xanh dịu, đất nâu và hai màu nhận diện cà rốt, bắp. Mỗi cây có ba hình chính là mầm, cây đang lớn và cây chín. Mốc đổi hình giữa mầm và cây lớn là 50% tiến độ.

| Nhóm | Nội dung cần cho bản 1.0 |
|---|---|
| Đất và cây | Đất khô, đất ẩm, đất khóa và 3 hình mỗi loại cây |
| UI | Biểu tượng xu, hạt, nước, khóa, mục tiêu và cài đặt |
| Phản hồi | Giọt nước khi tưới, xu nổi khi thu hoạch, viền chọn và focus |
| Âm thanh | Gieo, tưới, thu hoạch, mở đất, hoàn thành và một vòng nhạc nền |
| Văn bản | Hướng dẫn, mục tiêu, thiếu xu, ô khóa, trạng thái lưu và xác nhận chơi lại |

Nhạc nền bắt đầu sau tương tác đầu tiên với game. Các hành động quan trọng có phản hồi bằng hình hoặc chữ kể cả khi tắt âm thanh. Chế độ giảm chuyển động giữ phản hồi tĩnh và bỏ lắc, nảy hoặc xu bay.

## 9. Lưu và khôi phục

Bản 1.0 có một hồ sơ cục bộ cho mỗi trình duyệt và địa chỉ game. Hồ sơ lưu phiên bản dữ liệu, xu, cụm đất đã mở, hạt đang chọn, lượt hỗ trợ, trạng thái thưởng và hướng dẫn, số cây thu theo loại, loại cây và tiến độ cùng thời gian ẩm còn lại của từng ô. Cài đặt âm thanh và chuyển động được lưu riêng.

- Lưu ngay sau giao dịch, thay đổi mục tiêu và cài đặt. Khi có cây đang lớn, lưu định kỳ mỗi 2 giây chơi và thử lưu ngay khi tab bị ẩn. Mỗi bản lưu ghi toàn bộ ảnh chụp trạng thái để xu, đất và cây nhất quán.
- Khi mở game, tải trạng thái hợp lệ gần nhất. Giữ một bản hợp lệ trước đó làm dự phòng. Nếu cả hai bản đều không đọc được, hiển thị thông báo và nút bắt đầu vườn mới.
- Nếu trình duyệt từ chối lưu, game vẫn chơi được trong phiên và hiển thị thông báo về trạng thái lưu. Khi người chơi xác nhận bắt đầu lại, tạo vườn mới và giữ cài đặt.
- Khi mở hai tab cùng địa chỉ, tab thứ hai hiển thị lựa chọn quay lại tab đang chơi hoặc tiếp quản phiên. Tab mất quyền ghi chuyển sang tạm dừng để tránh ghi đè tiến độ.

## 10. Triển khai và mục tiêu kỹ thuật

Tận dụng Unity 2022.3.62f2, scene Main và chuỗi build WebGL sẵn có. Tách trạng thái vườn và luật giao dịch khỏi phần hiển thị để kiểm tra tiến độ, mua đất và lưu dữ liệu độc lập. Dữ liệu giống cây và giá mở đất nên chỉnh được tập trung để cân bằng qua playtest.

- **Nền tảng mục tiêu** — Chrome và Edge trên desktop, Chrome trên Android và Safari trên iOS. Kiểm tra bản build thực tế trước khi công bố hỗ trợ.
- **Hiệu năng** — Mục tiêu tối thiểu 30 FPS trên thiết bị di động thử nghiệm khi cả 24 ô có cây. Ghi thiết bị và bản trình duyệt trong kết quả kiểm tra.
- **Tải game** — Mục tiêu tổng nội dung tải lần đầu tối đa 15 MB và vào vườn trong 15 giây với cache trống trên đường truyền 20 Mbps. Hiển thị trạng thái tải và nút thử lại khi tải thất bại.
- **Phân phối** — Build vào Build/WebGL và kiểm tra qua máy chủ HTTP. Dùng cấu hình Vercel hiện có cho bản tĩnh. Có bản preview để kiểm tra trước khi cập nhật bản chính.

## 11. Kế hoạch sản xuất

| Mốc | Phạm vi | Điều kiện hoàn tất |
|---|---|---|
| 1. Vòng chơi | Trạng thái ô, kinh tế, mở cụm, hỗ trợ vốn, điều kiện hoàn thành | Chơi được từ vườn mới đến hoàn thành bằng dữ liệu 1.0 |
| 2. Phiên chơi | Lưu, khôi phục, tạm dừng, hướng dẫn và cài đặt | Tải lại hoặc chuyển tab vẫn giữ được trạng thái đúng |
| 3. Trình bày | Sprite, âm thanh, bố cục, chuột, chạm và bàn phím | Trạng thái rõ ở các kích thước mục tiêu và mọi điều khiển chính hoạt động |
| 4. Playtest và phát hành | Kiểm tra thiết bị, cân bằng, hiệu năng và preview WebGL | Đạt các tiêu chí nghiệm thu và ghi lại kết quả playtest |

## 12. Tiêu chí nghiệm thu

- **Gieo và tưới** — Vườn mới có 10 xu và 8 ô mở. Gieo cà rốt còn 7 xu. Tưới một lần cho tối đa 6 giây tiến độ. Để khô rồi tưới thêm 2 giây thì cây chín. Thu hoạch lần đầu đưa số dư lên 20 xu, gồm 8 xu giá bán và 5 xu thưởng.
- **Kinh tế** — Gieo và mở đất kiểm tra số dư trước khi trừ. Thao tác lặp hoặc sự kiện chạm phát sinh click chỉ tính một lần. Chạm ô khóa không tự động mua đất. Mua từng cụm mở đúng 8 ô.
- **Hỗ trợ** — Với 0 xu và vườn trống, nhận một lượt gieo miễn phí, tưới và thu hoạch để quay lại vòng chơi. Tải lại sau khi nhận vẫn giữ đúng một lượt hỗ trợ.
- **Lưu** — Tải lại sau gieo, thu hoạch hoặc mở đất khôi phục đúng giao dịch. Sau 60 giây ở tab ẩn, cây và độ ẩm tiếp tục từ trạng thái lúc tab ẩn. Lỗi lưu được báo trong game. Khi tiếp quản từ tab khác, tab trước dừng ghi.
- **Điều khiển** — Hoàn thành lượt gieo, tưới và thu hoạch đầu bằng cả chuột, cảm ứng và bàn phím. Không có nút chính bị khuất trên kích thước mục tiêu.
- **Hoàn thành** — Sau khi mở đủ 24 ô và đạt 6 cà rốt, 4 bắp, thông báo xuất hiện một lần. Sau đó vẫn gieo, tưới, thu hoạch và tiếp tục được từ bản lưu.
- **Playtest** — Mời tối thiểu 5 người chưa chơi. Mục tiêu ít nhất 4 người tự thu hoạch cây đầu trong 60 giây và ít nhất 3 người hoàn thành vườn trong 10 phút. Ghi thời điểm cây đầu chín, mở từng cụm, số lượt thiếu xu, đoạn người chơi ngừng thao tác và thiết bị dùng để chơi. Dùng kết quả để chốt hướng dẫn, giá mở đất và thời gian cây lớn.

## 13. Tệp tham chiếu của prototype

- [Vòng chơi và thông số cây](../Assets/Scripts/FarmGame.cs)
- [Scene chính](../Assets/Scenes/Main.unity)
- [Quy trình build WebGL](../Assets/Editor/WebGLBuilder.cs)
- [Hướng dẫn build và triển khai](../README.md)
- [Cấu hình Vercel](../vercel.json)
