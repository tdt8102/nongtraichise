**THIẾT KẾ TRÒ CHƠI  /  BẢN ĐỀ XUẤT**

# THUNG LŨNG ĐÈN SƯƠNG

## *Mist Lantern Valley*

Trồng trọt · Câu cá · Chiến đấu  
Offline & Online co-op 1–4 người

*“Một mình vẫn có thể xây nên một mái nhà; cùng bạn bè, cả thung lũng sẽ sáng trở lại.”*

GAME DESIGN DOCUMENT — v0.1

Ngày 12/10/2026

PC-first · Pixel art 2D · Host-owned world

Trạng thái: đề xuất thiết kế, chưa kiểm chứng bằng prototype/playtest. Thông số, phạm vi và tiến độ là giả định ban đầu, cần xác nhận trước khi triển khai.

# Mục lục

1\. Tóm tắt dự án

2\. Trụ cột thiết kế và giới hạn

3\. Đối tượng và mục tiêu trải nghiệm

4\. Bối cảnh và cấu trúc thế giới

5\. Vòng lặp gameplay và nhịp ngày

6\. Hệ thống trồng trọt

7\. Hệ thống câu cá

8\. Chiến đấu và phế tích

9\. Chế tạo, kinh tế và tài sản

10\. Tiến trình, nhiệm vụ và quan hệ

11\. Thiết kế offline và online co-op

12\. UX, điều khiển và khả năng tiếp cận

13\. Định hướng hình ảnh và âm thanh

14\. Kiến trúc kỹ thuật đề xuất

15\. Phạm vi nội dung và các mốc sản phẩm

16\. Hướng dẫn và kịch bản chơi mẫu

17\. Kế hoạch sản xuất và nguồn lực

18\. QA và tiêu chí nghiệm thu

19\. Đo lường và rủi ro

20\. Quyết định cần xác nhận trước khi khóa GDD

Phụ lục A. User story cốt lõi

Phụ lục B. Thuật ngữ

*Lưu ý sử dụng: yêu cầu gốc gồm trồng trọt, câu cá, đánh quái, offline và online co-op. Nền tảng PC, pixel art, quy mô 4 người và mô hình host lưu thế giới là lựa chọn đề xuất, không phải yêu cầu đã được xác nhận.*

# **1\. Tóm tắt dự án**

| Hạng mục | Đề xuất |
| :---- | :---- |
| Thể loại | Cozy farming / life simulation / action adventure |
| Nền tảng đầu tiên | Windows PC; ưu tiên chuột–bàn phím và tay cầm |
| Góc nhìn | 2D top-down, di chuyển 8 hướng |
| Phong cách | Pixel art, fantasy nhẹ, làng ven sông và thiên nhiên nhiệt đới |
| Chế độ | Offline 1 người; online co-op 2–4 người trong cùng một thế giới |
| Mô hình phiên | Chủ thế giới mở phiên; bạn bè tham gia bằng lời mời/mã phòng |
| Đối tượng | Người thích làm nông, khám phá, xây dựng và phối hợp nhẹ nhàng |
| Thời lượng phiên mục tiêu | 20–60 phút; có thể lưu và rời ở giữa ngày |
| Thời lượng mục tiêu bản 1.0 | 20–30 giờ đến kết thúc tuyến chính, tiếp tục chơi sau kết thúc |
| Kinh doanh | Trả tiền một lần; không năng lượng trả phí, không gacha, không pay-to-win |
| Định hướng nội dung | Chiến đấu phi hiện thực, không máu me; phân loại tuổi cần đánh giá riêng |

## **1.1. High concept**

Người chơi tiếp quản một khu vườn bỏ hoang trong thung lũng đang bị sương kỳ lạ bao phủ. Ban ngày, họ trồng cây và câu cá để nuôi sống nông trại. Khi đủ trang bị, họ khám phá phế tích, chiến đấu với sinh vật sương và tìm lõi sáng. Nông sản, sản vật sông hồ và tài nguyên phế tích cùng được dùng để khôi phục các đèn cổ, mở những vùng đất mới và đưa cuộc sống trở lại ngôi làng.

**Lời hứa trải nghiệm:** “Một mình vẫn có thể xây nên một mái nhà; cùng bạn bè, cả thung lũng sẽ sáng trở lại.”

## **1.2. Quan hệ với game tham chiếu**

Stardew Valley là tham chiếu về nhịp sinh hoạt theo ngày, quyền tự chọn hoạt động và cảm giác phát triển nông trại. Dự án không sử dụng lại tên, nhân vật, bản đồ, hội thoại, âm nhạc, hình ảnh, mã nguồn hoặc chuỗi nhiệm vụ của game tham chiếu.

Các tham chiếu bổ trợ chỉ dùng để phân tích nguyên tắc: Terraria cho cảm giác khám phá cùng bạn bè; các game cozy cho giao diện dễ đọc và thất bại ít trừng phạt. Không đặt mục tiêu tái tạo toàn bộ độ sâu hoặc quy mô nội dung của bất kỳ game nào.

## **1.3. Ba điểm khác biệt**

1\. **Khôi phục đèn sương:** tiến trình chung yêu cầu cả trồng trọt, câu cá và chiến đấu; mỗi đèn thay đổi rõ màu sắc, âm thanh và khả năng tiếp cận một vùng.

2\. **Co-op không bắt buộc chuyên môn cố định:** một người có thể làm nông hôm nay và đi phế tích ngày mai; tất cả nội dung bắt buộc đều hoàn thành được khi chơi một mình.

3\. **Một thế giới, hai cách chơi:** chủ thế giới có thể tiếp tục offline rồi mở chính thế giới đó cho bạn bè; không phải khởi tạo lại nông trại.

# **2\. Trụ cột thiết kế và giới hạn**

## **2.1. Trụ cột**

| Trụ cột | Cách thể hiện | Dấu hiệu đi chệch thiết kế |
| :---- | :---- | :---- |
| Mỗi ngày có tiến bộ | Một vụ thu hoạch, nâng cấp, món chế tạo hoặc khám phá nhỏ | Nhiều ngày chỉ grind mà không mở lựa chọn mới |
| Thư giãn nhưng có chiều sâu | Tối ưu mùa vụ, lựa chọn thức ăn, né đòn có báo trước | Phạt mất đồ lớn hoặc bắt người chơi phản xạ cao |
| Ba hoạt động hỗ trợ nhau | Nông sản làm thức ăn; cá làm món hỗ trợ; quặng nâng dụng cụ | Một hoạt động cho mọi tài nguyên và thay thế toàn bộ phần còn lại |
| Chơi cùng dễ chịu | Phân công linh hoạt, chiến lợi phẩm rõ ràng, tiền cá nhân | Người chơi tranh boss loot hoặc có thể tiêu sạch tiền của nhau |
| Tôn trọng người chơi đơn | Không puzzle bắt buộc nhiều người, không phụ thuộc máy chủ để chơi offline | Nội dung cốt lõi bị khóa sau tính năng online |

## **2.2. Không thuộc phạm vi nền tảng**

* Không MMO, PvP, đấu giá toàn cầu, giao dịch tiền thật hoặc bảng xếp hạng cạnh tranh.  
* Không thế giới mở vô hạn; dùng các khu vực hữu hạn có kết nối rõ ràng.  
* Không yêu cầu server hoạt động 24/7 để cây lớn lên.  
* Không bắt buộc tình cảm/hôn nhân, chăn nuôi hay sinh con để đáp ứng fantasy nông trại.  
* Không split-screen, cross-play, dedicated server hoặc chuyển host trực tiếp trong MVP.  
* Không triển khai cả PC, mobile và console trong cùng đợt đầu.

# **3\. Đối tượng và mục tiêu trải nghiệm**

## **3.1. Nhóm người chơi**

* **Người xây dựng:** thích bố trí nông trại, trang trí, sưu tầm và tự đặt mục tiêu.  
* **Người tối ưu:** quan tâm chu kỳ cây, thu nhập và đường nâng cấp dụng cụ.  
* **Người khám phá:** thích bản đồ, cá hiếm, quái và câu chuyện môi trường.  
* **Nhóm bạn 2–4 người:** muốn có một địa điểm chung để chơi 1–3 buổi mỗi tuần, không phải cùng cấp độ kỹ năng.

## **3.2. Mục tiêu có thể kiểm chứng**

* Trong 20 phút đầu, người chơi hiểu cách gieo–tưới, câu thử và đánh một mục tiêu an toàn.  
* Trong 30 phút đầu, người chơi biết mục tiêu tiếp theo và có ít nhất hai lựa chọn hoạt động có ý nghĩa.  
* Người chơi solo hoàn thành được toàn bộ tuyến bắt buộc mà không cần nhân vật thứ hai.  
* Co-op cho phép người trong làng và người trong phế tích hoạt động đồng thời, không kéo cả nhóm sang cùng bản đồ.  
* Rời phiên đúng quy trình không làm mất vật phẩm/giao dịch đã báo thành công.  
* Không có nội dung bắt buộc chỉ xuất hiện ở một ngày duy nhất và gây kẹt tiến trình nếu bỏ lỡ.

# **4\. Bối cảnh và cấu trúc thế giới**

## **4.1. Tiền đề**

Người chơi đến Làng Bến Lau theo lời mời của người trông đèn cuối cùng. Ba đèn cổ từng bảo vệ nguồn nước và đường qua rừng đã tắt. Sương không giết cây ngay lập tức nhưng làm các vùng xa không thể tiếp cận. Dân làng vẫn sinh sống, trồng trọt và chờ khôi phục các tuyến đường cũ.

Cốt truyện nhẹ, ưu tiên khám phá hơn exposition dài. Không có đếm ngược khiến người chơi mất làng nếu chậm hoàn thành nhiệm vụ.

## **4.2. Các khu vực**

| Khu vực | Vai trò | Có trong MVP | Mở khóa |
| :---- | :---- | :---- | :---- |
| Nông trại Bến Lau | Nhà, ruộng, giếng, chế tạo, kho, thùng bán | Có | Từ đầu |
| Làng Bến Lau | Cửa hàng, thợ rèn, bảng việc, NPC | Có | Từ đầu |
| Rừng Lau | Gỗ, đá, vật nhặt, đường đến phế tích | Có | Từ đầu; vùng nguy hiểm có cảnh báo |
| Hồ Gương và bờ sông | Câu cá, nhiệm vụ ngư dân | Có, chung một khu | Sau giới thiệu ngắn, không khóa theo ngày |
| Phế tích Đèn Một | Chiến đấu, quặng, boss, lõi đèn | Có, 3 tầng | Sửa cầu vào bằng vật liệu và tiền |
| Đầm Sương | Cá theo thời tiết, cây nguyên liệu mới | Bản 1.0 | Khôi phục đèn thứ nhất |
| Đồi Gió | Tài nguyên cấp cao và phế tích cuối | Bản 1.0 | Khôi phục đèn thứ hai |

MVP có 5 khu chức năng; 3 tầng phế tích là các bản đồ chiến đấu con. Bản 1.0 có tổng 7 khu chức năng và 12 tầng phế tích chia thành 3 nhánh.

## **4.3. NPC cốt lõi**

| NPC | Vai trò gameplay | Nét tính cách/đường phát triển |
| :---- | :---- | :---- |
| Bà Mây | Hướng dẫn nông trại và đèn sương | Điềm tĩnh, muốn trao lại việc trông đèn |
| Nhi | Bán hạt giống và đồ cơ bản | Thực tế, muốn làng tự cung tự cấp |
| Tùng | Thợ rèn, nâng dụng cụ | Ít nói, tìm lại kỹ thuật đèn cổ |
| Vy | Dạy câu cá, mua bộ sưu tập cá | Tò mò, ghi chép sự thay đổi của nguồn nước |
| Lâm | Hướng dẫn rừng và chiến đấu | Cẩn trọng, giúp người chơi chuẩn bị thay vì cấm khám phá |
| An | Nhà thám hiểm và nhiệm vụ phế tích | Hài hước, quan tâm lịch sử thung lũng |

NPC có lịch trình đơn giản, tránh đứng chặn lối. Trong co-op, lịch trình và vị trí do host quyết định; nhiều người có thể trò chuyện cùng một NPC. Mua bán dùng tồn kho riêng theo người chơi đối với đồ thiết yếu để tránh một người mua hết hạt giống của cả nhóm.

# **5\. Vòng lặp gameplay và nhịp ngày**

## **5.1. Core loop**

**Lập kế hoạch → chăm nông trại → chọn câu cá/khám phá/chiến đấu → thu tài nguyên → bán hoặc chế tạo → nâng cấp → mở vùng mới → quay lại nông trại.**

* Vòng ngắn 15–90 giây: tưới một luống, kéo được một con cá, né rồi hạ một quái.  
* Vòng một ngày 15–20 phút: thực hiện một mục tiêu nhỏ và chuẩn bị ngày tiếp theo.  
* Vòng nhiều ngày: thu hoạch, hoàn thành hợp đồng, mua nâng cấp, sửa một công trình.  
* Vòng dài: thắp sáng ba đèn, hoàn thiện bộ sưu tập, tự thiết kế nông trại.

## **5.2. Thời gian**

* Một ngày bắt đầu 06:00, kết thúc bắt buộc 24:00.  
* Mốc ban đầu: 1 giây thực \= 1 phút trong game; một ngày đủ dài khoảng 18 phút, chưa tính pause/loading.  
* Không có tăng trưởng theo đồng hồ thực khi game tắt hoặc host không chạy thế giới.  
* Các vùng dùng chung một đồng hồ; chuyển vùng không đổi ngày và không dừng phiên của người khác.  
* Thời gian chỉ được tăng tốc để qua đêm khi mọi người đang tham gia phiên đều đã sẵn sàng.  
* Khi chuyển ngày, host chạy một giao dịch duy nhất: chốt thùng bán → cập nhật cây/máy → thay ngày/thời tiết → lưu checkpoint → cho phép điều khiển.

## **5.3. Lịch mùa**

Bản 1.0 có 4 mùa × 28 ngày. MVP chỉ có mùa Xuân 28 ngày lặp lại để kiểm tra gameplay; việc đổi mùa đầy đủ không được tính là tính năng đã hoàn thành trong MVP.

Bản 1.0: cây ngoài mùa héo khi chuyển mùa, trừ cây có nhiều mùa hợp lệ. UI hiển thị cảnh báo trước khi gieo cây không kịp thu hoạch. Công thức cơ bản và vật phẩm nhiệm vụ chính luôn có đường thay thế hoặc nguyên liệu không bị khóa mùa.

## **5.4. Pause và ngủ**

| Tình huống | Offline | Online |
| :---- | :---- | :---- |
| Mở menu pause/hành trang | Dừng mô phỏng | Không dừng mô phỏng; hiện cảnh báo rõ |
| Hội thoại, cửa hàng | Dừng thời gian thế giới | Thời gian tiếp tục |
| Minigame câu cá | Thời gian tiếp tục | Thời gian tiếp tục |
| Pause toàn phiên | Ngay lập tức | Mọi người đang kết nối phải đồng ý; bất kỳ người nào có thể tiếp tục |
| Ngủ | Xác nhận và chuyển ngày | Đánh dấu sẵn sàng; người khác vẫn chơi |
| 24:00 | Tự về nhà | Tự về nhà cho mọi nhân vật đang hoạt động |

Người đang nằm giường có thể bỏ trạng thái sẵn sàng trước khi chuyển ngày. Không có tự động coi người AFK là đã đồng ý. Host có thể loại người AFK khỏi phiên; bộ đếm kết thúc ngày vẫn chạy bình thường. Nhân vật mất kết nối bị loại khỏi danh sách chờ ngủ/pause sau tối đa 10 giây.

## **5.5. Sức khỏe và thể lực**

* HP ban đầu: 100\. Thể lực ban đầu: 120\.  
* Đi bộ, mở cửa, nhặt đồ và nói chuyện không tốn thể lực.  
* Cuốc, tưới, chặt, đào: 2 thể lực/lần; câu cá: 4/lần thả câu; đánh thường: 3; né: 6\.  
* Hết thể lực: vẫn đi lại và về nhà; không thể dùng hành động cần thể lực. Không trừ HP chỉ vì hết thể lực.  
* Ngủ bình thường hồi đầy HP/thể lực. Về nhà bắt buộc lúc 24:00 khiến sáng sau chỉ có 75% thể lực, không mất đồ.  
* Thức ăn hồi theo dữ liệu vật phẩm; cooldown dùng thức ăn 8 giây để tránh spam trong combat.  
* Có nút “Về nhà khẩn cấp”: mất 5% tiền cá nhân, tối đa 200G; kết thúc hoạt động hiện tại, không thay đổi ngày của cả nhóm.  
* Không có độ bền dụng cụ trong MVP hoặc bản 1.0; tránh thêm chi phí quản lý không phục vụ vòng lặp chính.

# **6\. Hệ thống trồng trọt**

## **6.1. Quy trình và trạng thái ô đất**

**Đất thường → đất đã cuốc → gieo hạt → tưới → tăng trưởng qua đêm → thu hoạch → trồng lại.**

Một ô lưu: tọa độ, loại đất, crop\_id, growth\_days, watered\_today, fertilizer\_id, regrow\_counter và revision để xử lý tranh chấp mạng.

* Cây chỉ tăng một ngày trưởng thành nếu đã được tưới trong ngày vừa kết thúc.  
* Không tưới chỉ làm chậm tăng trưởng, không làm chết cây; cây vẫn có thể chết do đổi mùa ở bản 1.0.  
* Mưa tự tưới các ô ngoài trời từ đầu ngày; bình tưới thêm vào ô đã ướt không tốn thể lực/nước.  
* Bình tưới khởi đầu chứa 20 lần tưới; giếng trên nông trại luôn có thể dùng để nạp miễn phí.  
* Thu hoạch không tốn thể lực. Túi đầy: vật phẩm vẫn ở trên cây, không bị mất.  
* Cuốc/phá cây đang trồng cần giữ nút và xác nhận; trong co-op phụ thuộc quyền phá dỡ.  
* MVP không có chất lượng ngẫu nhiên, sâu bệnh, lai giống hoặc độ phì đất.

## **6.2. Bộ cây MVP**

Tất cả cây bên dưới hợp lệ trong mùa Xuân thử nghiệm. “Ngày lớn” là số lần chuyển ngày có tưới; gieo ngày 1, cây 4 ngày sẽ thu đầu tiên vào sáng ngày 5\.

| Cây | Giá hạt | Ngày lớn | Tái thu | Sản lượng/lần | Giá bán mỗi sản phẩm | Vai trò |
| :---- | :---- | :---- | :---- | :---- | :---- | :---- |
| Củ cải sương | 20G | 4 | Không | 1 | 40G | Học vòng lặp, vốn thấp |
| Cà rốt mật | 30G | 5 | Không | 1 | 58G | Nấu món hồi thể lực |
| Khoai vàng | 40G | 6 | Không | 1 | 85G | Thu nhập trung hạn |
| Lúa ngọc | 35G | 7 | Không | 1 | 78G | Nguyên liệu món ăn |
| Bí đèn | 70G | 7 | Không | 1 | 135G | Vốn cao, lợi nhuận cao |
| Đậu ánh sáng | 60G | 6 | 4 ngày | 1 | 25G | Thu đều, giảm công gieo |
| Trà lau | 50G | 5 | 3 ngày | 1 | 18G | Chế tạo trà hỗ trợ |
| Dâu rừng tím | 80G | 9 | 3 ngày | 2 | 22G | Đầu tư dài hạn |

Tái thu vẫn cần được tưới trong từng ngày đếm chu kỳ. MVP không chặn di chuyển bằng giàn cây. Không thể thu nhiều lần cùng một cây do hai người tương tác đồng thời: host chấp nhận hành động hợp lệ đầu tiên theo revision của ô.

## **6.3. Công cụ và mở rộng**

MVP: dụng cụ cấp cơ bản và cấp đồng; bình tưới đồng tăng sức chứa, dụng cụ khác giảm số lần đánh vào nút tài nguyên. Bản 1.0 bổ sung cấp sắt, thép và tưới theo vùng.

Bản 1.0 có vòi tưới 8 ô lân cận, phân bón và phẩm cấp nông sản. Đây là nội dung mở rộng, không đưa vào prototype đầu tiên. Đặt thiết bị phải thể hiện vùng tác dụng và không cho chặn mọi lối ra khỏi nhà.

## **6.4. Công thức kinh tế cây**

Với cây thu một lần: **lợi nhuận ròng mỗi ô mỗi ngày \= (giá bán × sản lượng − giá hạt) / số ngày lớn**. Công thức chưa tính thể lực, công chăm, phân bón và tiền chế biến.

Ví dụ 10 ô củ cải: vốn 200G, doanh thu 400G, lãi 200G sau 4 lần qua đêm, tức 50G/ngày cho cả 10 ô. Cần 20 thể lực/ngày để tưới, cộng chi phí cuốc ban đầu. Đây là điểm xuất phát cân bằng, không khẳng định hiệu suất cuối cùng.

# **7\. Hệ thống câu cá**

## **7.1. Mục tiêu**

Câu cá là hoạt động kiếm tiền chủ động, sưu tầm và lấy nguyên liệu hỗ trợ chiến đấu; không trở thành nút thắt phản xạ khiến người chơi không thể hoàn thành tuyến chính.

## **7.2. Quy trình**

1\. Đứng ở bờ hợp lệ, chọn hướng và thả câu; trừ 4 thể lực một lần.

2\. Cá cắn sau khoảng 3–8 giây; tín hiệu bằng hình, âm thanh và rung tùy chọn.

3\. Nhấn để đóng lưỡi trong cửa sổ phản hồi; sau đó vào minigame 8–18 giây.

4\. Giữ/thả nút để kiểm soát lực kéo, duy trì kim trong vùng an toàn của thanh căng dây.

5\. Thanh thu cá đạt 100% thì bắt thành công; dây quá căng quá lâu hoặc tiến độ về 0 thì cá thoát.

6\. Túi đầy mở lựa chọn thay vật phẩm hoặc thả cá; không cho nhân vật nhặt cá vô hạn ngoài túi.

Không yêu cầu spam nút hoặc xoay cần liên tục. Cá khó có vùng an toàn hẹp hơn và nhịp đổi hướng nhanh hơn; dữ liệu điều khiển vẫn có giới hạn để tránh chuỗi không thể phản ứng.

## **7.3. Hỗ trợ tiếp cận**

* Chế độ thường: vùng an toàn tiêu chuẩn, cửa sổ đóng lưỡi 1,5 giây.  
* Chế độ hỗ trợ: vùng an toàn rộng hơn 50%, cửa sổ 3 giây.  
* Chế độ thư giãn: giữ một nút để tự kéo sau khi cá cắn; vẫn phải chờ, tiêu thể lực và dùng bảng cá bình thường.

Đây là thiết lập cá nhân, không giảm giá trị cá và không hạn chế tiến trình. Vì game không có PvP/bảng xếp hạng, khả năng tiếp cận được ưu tiên hơn so sánh thành tích giữa người chơi.

## **7.4. Bộ cá MVP**

| Cá | Khu vực | Điều kiện chính | Độ khó 1–5 | Giá |
| :---- | :---- | :---- | :---- | :---- |
| Cá mương | Sông | Mọi giờ, mọi thời tiết | 1 | 25G |
| Cá rô lá | Hồ | Mọi giờ | 1 | 30G |
| Cá diếc bạc | Hồ | 06:00–18:00 | 2 | 40G |
| Cá chép rêu | Sông | Mọi giờ | 2 | 45G |
| Cá trê bùn | Sông | 18:00–24:00 | 2 | 50G |
| Cá lóc lau | Hồ | Mọi giờ | 3 | 60G |
| Tôm sông | Sông | Mọi giờ | 1 | 28G |
| Cá ngọc nhỏ | Hồ | Trời quang | 3 | 75G |
| Cá đuôi đèn | Hồ | 18:00–24:00 | 4 | 95G |
| Lươn mưa | Sông | Trời mưa | 4 | 110G |

Mọi lượt thả đều có ít nhất một loài hợp lệ. Cá cần cho đèn đầu tiên là nhóm cá phổ thông không phụ thuộc mưa. Bảng trọng số cá cấu hình riêng; cần cân bằng theo thu nhập/phút, không chỉ giá mỗi con.

## **7.5. Co-op và tính hợp lệ**

Mỗi người có lượt câu riêng; không tồn tại một lượng cá chung khiến người chơi giành cá ở bờ hồ. Host chọn kết quả tiềm năng, seed và điều kiện; client hiển thị minigame. Host kiểm tra phiên câu, thời lượng, thể lực và quyền nhận cá, không tin yêu cầu “thêm vật phẩm” trực tiếp từ client. Đây là chống lỗi/chống gian lận cơ bản, không phải hệ thống chống cheat tuyệt đối.

# **8\. Chiến đấu và phế tích**

## **8.1. Phong cách chiến đấu**

* Action real-time nhìn từ trên xuống: đánh thường, đòn nặng, né, dùng thức ăn.  
* Không chém trúng đồng đội; không va chạm cứng giữa người chơi để tránh chắn cửa.  
* Đòn nguy hiểm có báo trước bằng hình dạng, âm thanh và chuyển động, không chỉ màu.  
* Bản MVP dùng kiếm một tay; bản 1.0 mở thêm giáo và búa với cùng bộ điều khiển.  
* Không có combo nhiều nút bắt buộc. Skill tree không khóa nhân vật vào một vai trò cố định.

## **8.2. Bộ thông số prototype**

| Thành phần | Giá trị xuất phát |
| :---- | :---- |
| Đánh thường | 12 sát thương, 0,45 giây/đòn, 3 thể lực |
| Đòn nặng | 22 sát thương, 0,9 giây chuẩn bị/thực hiện, 6 thể lực |
| Né | Cooldown 1,2 giây, 6 thể lực; cửa sổ miễn sát thương mục tiêu 0,2 giây |
| Công thức sát thương | max(1, sát thương cơ bản × hệ số đòn − giáp) |
| Trúng đòn | Có đẩy lùi nhẹ, cửa sổ bảo vệ ngắn để tránh bị đánh liên tục |
| Thức ăn cơ bản | Hồi 25 thể lực hoặc 30 HP tùy món; cooldown chung 8 giây |

Thời gian hitbox, cửa sổ né và độ trễ cảm nhận phải xác minh bằng prototype online; không coi các con số trên là đã cân bằng.

## **8.3. Quái MVP**

| Quái | HP solo | Hành vi | Cách đối phó | Tài nguyên |
| :---- | :---- | :---- | :---- | :---- |
| Giọt sương | 30 | Nhảy tới vị trí báo trước | Bước ngang rồi phản công | Gel sương |
| Bọ đá | 50 | Giáp phía trước, quay chậm | Đánh sau lưng | Mảnh đá/quặng |
| Dơi lau | 24 | Bay vòng rồi lao thẳng | Né khi thấy đường lao | Sợi cánh |
| Mầm lạc | 40 | Bắn hạt theo nhịp | Tránh đường bắn, áp sát | Hạt rừng |

Boss “Hộ Vệ Rễ Đèn”: 450 HP solo, 2 giai đoạn. Giai đoạn đầu dùng quét rễ và đập đất; dưới 50% HP thêm vùng gai chậm và gọi tối đa 2 mầm. Mỗi đòn có khoảng nghỉ đủ để hồi vị trí. Lõi đèn là phần thưởng tiến trình chung, không phải vật rơi ngẫu nhiên.

## **8.4. Scaling 1–4 người**

Khi phòng chiến đấu bắt đầu, chốt N \= số người trong phòng, từ 1 đến 4:

* HP quái thường \= HP cơ bản × \[1 \+ 0,45 × (N − 1)\].  
* HP boss \= HP cơ bản × \[1 \+ 0,65 × (N − 1)\].  
* Sát thương không tăng theo số người; số quái chỉ tăng trong giới hạn dữ liệu từng phòng.  
* Người đang câu cá ở nơi khác không làm phòng khó hơn.  
* Người mới vào giữa một encounter chờ ở vùng an toàn đến khi phòng kết thúc; không đổi HP quái đang đánh.  
* Mất kết nối không hạ HP tối đa ngay giữa phòng; nhóm có thể rút lui/reset nếu thiếu người. Tính lại N ở lần bắt đầu tiếp theo.

Scaling để giữ nhịp, không nhằm triệt tiêu lợi ích của phối hợp. Phải kiểm tra solo, 2, 3 và 4 người riêng.

## **8.5. Hạ gục và cứu đồng đội**

* Solo khi HP về 0: trở lại điểm an toàn ngoài phế tích, hồi 50% HP, không hồi thể lực miễn phí; mất 5% tiền cá nhân tối đa 200G, không rơi đồ.  
* Co-op: nhân vật gục trong 30 giây; đồng đội giữ tương tác 3 giây để cứu, bị ngắt nếu người cứu trúng đòn.  
* Được cứu: hồi 30% HP, giữ thể lực hiện tại. Hết 30 giây hoặc chọn “Về điểm an toàn”: áp dụng quy tắc solo.  
* Tất cả người trong phòng gục: reset encounter; loot chưa nhận của encounter chưa hoàn thành bị hủy, vật phẩm đã nhận hợp lệ giữ nguyên.  
* Không tính hai lần tiền phạt cho cùng một lần gục do mất mạng hoặc chuyển vùng.

## **8.6. Loot và tái xuất hiện**

* Quái/boss cho loot cá nhân có quyền sở hữu rõ ràng, dành cho người thuộc encounter; người ở nông trại không tự nhận loot chiến đấu.  
* Nút quặng, cây rừng và rương môi trường là tài nguyên chung, chỉ bị khai thác một lần.  
* Lõi nhiệm vụ chính phát sinh một lần ở cấp thế giới; hạ boss lại chỉ nhận phần thưởng tái đấu.  
* Phòng đã dọn giữ trạng thái đến hết ngày; tài nguyên tái tạo sau chuyển ngày theo dữ liệu từng vùng.  
* Không có yêu cầu vào cùng một cửa hoặc phải chờ cả nhóm để đi giữa các tầng đã mở.

# **9\. Chế tạo, kinh tế và tài sản**

## **9.1. Tiền tệ và nguồn tài nguyên**

Một tiền tệ duy nhất: G. Không có tiền premium. Mỗi nhân vật mới bắt đầu với 500G, 4 hạt củ cải và bộ công cụ cơ bản (cuốc, bình tưới, rìu, cuốc chim, cần câu, kiếm tập); công cụ được giới thiệu dần qua hướng dẫn nhưng không bị khóa nếu bỏ qua hướng dẫn.

**Nguồn tiền:** bán nông sản/cá/vật nhặt, hợp đồng, phần thưởng một số nhiệm vụ phụ.  
**Nơi tiêu tiền:** hạt giống, nâng túi, nâng công cụ, công trình, đồ trang trí, thức ăn và phí cứu hộ giới hạn.

Quặng và vật liệu chiến đấu bán được nhưng giá thấp hơn giá trị sử dụng; mục đích là nâng cấp, không biến đánh quái thành nguồn thu tốt nhất cho mọi tình huống.

## **9.2. Quy tắc tiền trong co-op**

* Mỗi nhân vật có ví riêng. Không có người nào được tự động trừ tiền của người khác.  
* Công trình chung dùng bảng đóng góp tiền/vật liệu. Đã đóng góp thì thuộc dự án chung; UI yêu cầu xác nhận trước khi nộp.  
* Hoàn thành công trình có lợi cho mọi người, kể cả người đang offline.  
* Có thể chuyển tiền/vật phẩm qua giao dịch hai bên cùng xác nhận; nếu không kịp triển khai UI giao dịch trong MVP, chỉ cho đưa đồ qua rương chung, không mở chuyển tiền trực tiếp.  
* Không hỗ trợ chuyển vật phẩm/tiền sang thế giới khác.

## **9.3. Bán hàng**

Cửa hàng mua tức thời theo giá cơ bản. Thùng bán ở nông trại là hàng đợi bán cuối ngày, không phải rương chung:

* Mỗi stack gửi vào có contributor\_id; tiền thuộc người gửi.  
* Người gửi chỉ rút lại phần hàng của mình trước khi chốt ngày.  
* Chủ thế giới nhìn được nhật ký tổng nhưng không thể đổi người nhận tiền.  
* Nếu người gửi đã rời phiên, tiền vẫn được cộng vào hồ sơ của họ trong thế giới đó.  
* Mỗi lệnh chốt có transaction\_id; tải lại, reconnect hoặc retry không được cộng tiền lần hai.

## **9.4. Túi và kho**

* Túi khởi đầu 20 ô; vật liệu thông thường stack 99\. Có thanh nhanh 10 vị trí liên kết với túi, không phải dung lượng bổ sung.  
* Dụng cụ dùng ô riêng không được bán/xóa để không kẹt tiến trình. Vật phẩm khóa tuyến chính dùng sổ nhiệm vụ của thế giới, không chiếm túi cá nhân.  
* Mỗi nhân vật có kho riêng; rương đặt ngoài nông trại là rương chung theo mặc định và có biểu tượng phân biệt.  
* Hai người lấy stack cuối cùng cùng lúc: chỉ một giao dịch thành công, người còn lại nhận cập nhật số lượng và thông báo, không hoàn thành animation giả.  
* Túi đầy khi nhận phần thưởng bắt buộc: gửi vào hòm nhận thưởng cá nhân ở nhà.

## **9.5. Giá nâng cấp ban đầu**

| Hạng mục | Giá/vật liệu | Mục đích |
| :---- | :---- | :---- |
| Nâng túi 20 → 30 ô | 300G | Giảm gián đoạn, lựa chọn mua sớm |
| Công cụ cơ bản → đồng | 400G \+ 5 quặng đồng | Nâng hiệu suất, hoàn thành qua 1 đêm |
| Cầu vào phế tích | 250G \+ 40 gỗ \+ 20 đá | Mục tiêu chung đầu game |
| Rương chung | 20 gỗ | Tổ chức tài nguyên |
| Bàn nấu ăn | 30 gỗ \+ 10 đá \+ 100G | Chuyển nông sản/cá thành đồ hỗ trợ |
| Mở thêm khoảnh ruộng | 600G \+ 50 gỗ | Tăng năng lực dài hạn |

Khi gửi dụng cụ đi nâng cấp, thợ rèn cho dùng bản cơ bản tạm thời; sáng sau nhận bản nâng cấp. Không khiến người chơi mất khả năng tưới cả ngày. Công trình không bị đình trệ chỉ vì người đóng góp lớn nhất vắng mặt.

## **9.6. Công thức chế tạo mẫu**

| Thành phẩm | Đầu vào | Công dụng |
| :---- | :---- | :---- |
| Canh củ | 1 củ cải \+ 1 cà rốt | Hồi 25 thể lực |
| Cá nướng | 1 cá phổ thông \+ 1 gỗ | Hồi 30 HP |
| Cơm cá | 1 lúa ngọc \+ 1 cá phổ thông | Hồi 20 HP và 20 thể lực |
| Trà ấm | 2 trà lau | Hồi 30 thể lực |
| Đuốc lau | 2 gỗ \+ 1 gel sương | Nguồn sáng trang trí/khám phá |
| Rương chung | 20 gỗ | 24 ô chứa chung |

MVP tổng 12 recipe, gồm thức ăn, rương, đuốc và vật dụng cơ bản. Không có hàng đợi máy chế biến trong MVP; bản 1.0 có tối đa 4 loại máy và timer theo thời gian game, được lưu bền khi rời phiên.

## **9.7. Nguyên tắc cân bằng**

* So sánh tiền/phút chủ động, tiền/ngày, vốn ban đầu, chi phí thể lực và lợi ích chế tạo; không chỉ so giá bán.  
* Trồng trọt là đầu tư dài hạn; câu cá sinh tiền tức thời; chiến đấu mở tài nguyên và vùng mới.  
* Không có arbitrage mua nguyên liệu → chế tạo → bán chắc chắn lời mà không tiêu thời gian/tài nguyên có giới hạn.  
* Không tăng giá vật phẩm theo số người một cách tùy tiện. Thời lượng co-op ngắn hơn solo là chấp nhận được; không cần nhân bốn mọi chi phí.  
* Nếu playtest thấy một hoạt động lấn át, ưu tiên thay chi phí/cơ hội sử dụng trước khi áp hạn mức ngày khó hiểu.

# **10\. Tiến trình, nhiệm vụ và quan hệ**

## **10.1. Tiến trình nhân vật**

Ba kỹ năng: Trồng trọt, Câu cá, Thám hiểm. MVP có 3 cấp mỗi kỹ năng, bản 1.0 có 10 cấp. XP thuộc nhân vật trong thế giới hiện tại, không có global character mang đồ đi mọi server.

* Trồng trọt: XP từ chăm sóc có ích và thu hoạch, không farm XP bằng tưới lặp ô ướt.  
* Câu cá: XP khi bắt cá, bonus nhỏ cho loài mới; chế độ hỗ trợ vẫn nhận XP bình thường.  
* Thám hiểm: XP từ encounter, khám phá điểm mới và khai thác hợp lệ.  
* Perk tăng hiệu suất nhẹ hoặc mở recipe; không cộng dồn thành vai trò bắt buộc.  
* Co-op: người hiện diện trong encounter nhận XP chiến đấu; chăm cây/câu cá không chia XP toàn bản đồ.

## **10.2. Tuyến chính**

| Chặng | Yêu cầu cốt lõi | Phần thưởng | Phạm vi |
| :---- | :---- | :---- | :---- |
| An cư | Gieo, tưới, bán thử, câu một cá, tập đánh | Bộ dụng cụ cơ bản, sổ nhiệm vụ | MVP |
| Nối lại lối rừng | Đóng góp sửa cầu | Mở phế tích | MVP |
| Thắp đèn thứ nhất | 6 củ cải \+ 3 cá phổ thông \+ 10 quặng đồng \+ lõi boss | Thay đổi cảnh quan, hoàn tất tuyến MVP | MVP |
| Đèn của nguồn nước | Nông sản chế biến, cá đầm, tài nguyên phế tích nhánh 2 | Mở Đồi Gió | Bản 1.0 |
| Đèn của gió | Nguyên liệu cấp cao từ ba hoạt động, boss cuối | Kết thúc chính, khôi phục toàn thung lũng | Bản 1.0 |

MVP sau khi thắp đèn có thông báo hoàn tất bản thử nghiệm, không hiển thị khu chưa làm như một tính năng có thể chơi. Bản 1.0 thay bước kết thúc này bằng mở Đầm Sương.

## **10.3. Nhiệm vụ phụ**

* Hợp đồng bảng làng: giao cây, cá hoặc vật liệu, có thời hạn rõ nhưng không phạt âm tiền khi thất bại.  
* Nhiệm vụ NPC: không giới hạn một ngày duy nhất; có thể làm lại điều kiện nếu bỏ lỡ.  
* Bộ sưu tập: ghi nhận loài cây/cá/quái đã khám phá, không bắt buộc giữ mọi vật phẩm trong kho.  
* Không yêu cầu chuỗi nhiệm vụ chính phụ thuộc cá chỉ xuất hiện khi mưa ngẫu nhiên.

## **10.4. Quan hệ**

MVP: 6 NPC, mỗi NPC có 2 mốc thiện cảm và một hội thoại mở rộng; không cutscene dài. Bản 1.0: 10 NPC, 5 mốc và câu chuyện ngắn theo nhân vật. Quan hệ thuộc từng người chơi; công trình và tuyến chính thuộc thế giới.

Tặng quà tối đa 1 món/NPC/ngày cho mỗi người. Chưa triển khai hẹn hò, kết hôn hoặc gia đình trong kế hoạch 1.0 cơ sở.

## **10.5. Người mới tham gia và tiến trình chung**

* Người mới tạo nhân vật trong thế giới, nhận bộ công cụ không bán được, 500G khởi đầu và hướng dẫn rút gọn.  
* Mỗi tài khoản/định danh chỉ nhận gói khởi đầu một lần trong một thế giới; không có xóa–tạo nhân vật để farm tiền trong UI.  
* Sử dụng vùng và công trình đã mở; không cần bắt mọi người làm lại nhiệm vụ chính.  
* XP, ví, túi, kỹ năng và quan hệ được lưu riêng; không reset khi host chơi offline.  
* Nhiệm vụ chính thưởng công trình/recipe thế giới một lần. Thưởng vật phẩm cá nhân chỉ cấp cho tập người đủ điều kiện được ghi lúc hoàn thành; người đến sau không nhân bản phần thưởng thế giới.  
* Cây, công trình và ngày tháng vẫn tiến triển khi host chơi một mình; khách không thể “đóng băng phần ruộng của tôi” khi rời phiên.

# **11\. Thiết kế offline và online co-op**

## **11.1. Quy tắc sản phẩm**

**Offline là chế độ chơi hoàn chỉnh, không phải chế độ chờ online.** Sau khi cài đặt/hoàn tất yêu cầu của nền tảng phân phối, game phải tạo, mở và lưu thế giới mà không cần dịch vụ của game hoặc kết nối mạng. Không có đăng nhập bắt buộc riêng cho offline.

**Co-op là cùng chia sẻ một thế giới do chủ thế giới sở hữu.** Khách chỉ chơi tiếp trong thế giới đó khi host mở phiên; họ có thể chơi thế giới solo khác khi host vắng mặt. Không hứa hẹn truy cập nông trại chung 24/7.

## **11.2. Luồng sử dụng**

1\. **Tạo thế giới:** đặt tên, ngoại hình, tùy chọn trợ năng; tạo world\_id và local player\_id.

2\. **Chơi offline:** tải world đó và chạy local authority.

3\. **Mở co-op:** từ menu, chọn chỉ mời/mã phòng; hệ thống tạo lobby và ánh xạ chủ thế giới với tài khoản nền tảng nếu cần.

4\. **Khách vào:** kiểm tra phiên bản, xác thực định danh, host gửi snapshot; khách xác nhận tải xong rồi nhận quyền điều khiển.

5\. **Khách rời:** host chốt giao dịch hợp lệ và lưu hồ sơ khách, phần còn lại tiếp tục chơi.

6\. **Host về offline:** thông báo, ngừng nhận giao dịch mới, chốt/lưu, ngắt khách rồi tiếp tục local authority trong cùng save.

7\. **Mở lại co-op:** khách nhận đúng nhân vật cũ của họ trong world đó.

Không đổi world\_id hoặc reset inventory khi đổi chế độ. Không gộp tự động hai bản save đã phát triển độc lập.

## **11.3. Quyền sở hữu dữ liệu**

| Dữ liệu | Phạm vi sở hữu | Nơi quyết định và lưu |
| :---- | :---- | :---- |
| Ngày, mùa, thời tiết, cây, máy, tài nguyên môi trường | Thế giới | Host |
| Công trình, đèn sương, nhiệm vụ chính | Thế giới | Host |
| Ví, túi, HP, thể lực, kỹ năng, quan hệ | Theo nhân vật trong world | Host |
| Ngoại hình nhân vật | Theo nhân vật; có thể nhập preset ngoại hình | Host lưu bản dùng trong world |
| Âm lượng, phím, trợ năng, ngôn ngữ | Cá nhân/thiết bị | Local client |
| Quyền truy cập, whitelist, quyền phá dỡ | World/session | Host |

Dữ liệu khách lưu cục bộ chỉ để thiết lập và cache, không phải nguồn quyết định số lượng tài nguyên khi reconnect. Không gửi kho riêng của người khác cho client nếu không cần hiển thị.

## **11.4. Quyền người chơi**

* **Host:** mời, kick, quản lý quyền, đặt tên world, xác nhận phá công trình chung; không tự chuyển ví của người khác.  
* **Thành viên:** trồng, tưới, thu hoạch, dùng rương chung, góp nguyên liệu, chiến đấu và làm nhiệm vụ.  
* **Người mới:** mặc định là thành viên trong phiên chỉ mời; phá cây/công trình cần quyền riêng do host bật.  
* Kho riêng và túi chỉ chủ nhân thao tác. Đồ đặt trang trí có owner\_id; chủ đồ hoặc host có thể thu hồi theo quy tắc quyền.  
* Mỗi hành động phá giá trị cao có xác nhận và log sự kiện. MVP không có rollback riêng từng ô; backup toàn world là công cụ khôi phục cuối cùng.  
* Phiên mặc định riêng tư. Không public matchmaking trong MVP.

## **11.5. Xử lý xung đột**

* Client gửi ý định “thu hoạch ô X revision R”, không gửi “cộng 40G/thêm 2 vật phẩm”.  
* Host kiểm tra khoảng cách, quyền, thời gian cooldown, vật liệu, trạng thái ô và dung lượng túi.  
* Trừ đầu vào và cộng đầu ra trong cùng giao dịch; thất bại không tiêu một nửa recipe.  
* Request có request\_id; retry được trả lại kết quả cũ, không thực hiện lại.  
* Rương sử dụng revision/transaction; snapshot cũ không được ghi đè kho mới.  
* Nội suy/prediction chỉ làm hiển thị mượt; không thay thẩm quyền quyết định kinh tế của host.

## **11.6. Mất kết nối, host thoát và reconnect**

| Sự cố | Hành vi yêu cầu |
| :---- | :---- |
| Khách mất mạng | Ngừng nhận input; sau tối đa 10 giây bỏ nhân vật khỏi mô phỏng và danh sách ready |
| Khách reconnect | Tải snapshot mới và cùng player\_id; không phát lại đầu vào cũ |
| Mất mạng khi chiến đấu | Sau grace period lưu HP/thể lực cuối; khi vào lại đặt tại điểm an toàn của vùng, không tự hồi đầy |
| Host thoát có chủ đích | Chặn lệnh mới, chốt save, báo khách, đóng phiên; chỉ báo lưu thành công sau khi ghi thành công |
| Host crash/mất điện | Khách về menu, không có host migration; phục hồi từ checkpoint/journal bền gần nhất |
| Không đủ dung lượng lưu | Dừng hành động thay đổi kinh tế/chuyển ngày, báo lỗi và cho thử lại; không thông báo thành công giả |
| Khác phiên bản/schema | Từ chối vào với thông báo rõ và hướng dẫn cập nhật |

Hành động trong 10 giây mất kết nối vẫn do host mô phỏng, nên nhân vật có thể bị đánh gục; khi đó áp quy tắc gục đúng một lần. Thiết kế không nhằm ngăn toàn bộ việc né combat bằng ngắt mạng, nhưng không cho nhân đồ, hồi miễn phí hoặc bỏ qua chi phí đã xác nhận.

## **11.7. Những giới hạn phải truyền đạt trên UI**

* “Thế giới do chủ phòng lưu. Bạn cần chủ phòng online để quay lại thế giới này.”  
* “Trong co-op, mở túi hoặc hội thoại không dừng thời gian.”  
* “Ngày tháng và cây trồng vẫn tiến triển khi chủ thế giới chơi mà bạn vắng mặt.”  
* “Không có chuyển host tự động. Phiên kết thúc nếu chủ phòng rời.”

# **12\. UX, điều khiển và khả năng tiếp cận**

## **12.1. Màn hình chính**

Tiếp tục / Chơi offline / Host co-op / Tham gia bạn bè / Cài đặt / Thoát. Các nút offline không bị vô hiệu chỉ vì dịch vụ online lỗi. Danh sách save hiển thị ngày, mùa, thời gian chơi, người sở hữu và bản schema.

## **12.2. HUD**

* Góc trái: HP, thể lực, trạng thái hỗ trợ.  
* Góc phải: giờ, ngày, thời tiết, tiền cá nhân.  
* Dưới: thanh nhanh, công cụ đang dùng và số lượng.  
* Trên cạnh HUD co-op: chân dung, khu vực hiện tại, trạng thái ngủ/gục/mất kết nối.  
* Nhiệm vụ ghim tối đa 3; có thể thu gọn.  
* Tương tác hiển thị mục tiêu rõ; tránh chọn sai ô khi dùng tay cầm.

## **12.3. Điều khiển gợi ý**

| Hành động | Chuột–bàn phím | Tay cầm |
| :---- | :---- | :---- |
| Di chuyển | WASD | Cần trái |
| Dùng công cụ/đánh | Chuột trái | X |
| Tương tác/thu hoạch | E | A |
| Đòn nặng | Giữ chuột trái | Giữ X |
| Né | Space | B |
| Túi | Tab | Y |
| Chuyển thanh nhanh | Con lăn / phím số | LB / RB |
| Bản đồ | M | View/Select |
| Ping co-op | Q / menu hướng | Giữ nút bản đồ \+ chọn hướng |
| Pause | Esc | Menu/Start |

Đây là mapping tham khảo theo layout Xbox; phải hiển thị glyph đúng thiết bị và cho remap. Kích hoạt chuột trái ở gần ô đất không tự tấn công cây trồng nếu công cụ không hợp lệ.

## **12.4. Trợ năng**

* Scale UI 100–150%, font không dùng pixel quá nhỏ cho đoạn dài.  
* Tắt rung, giảm flash, tắt camera shake, tùy chọn giữ thay cho nhấn liên tục.  
* Thông tin nguy hiểm có hình dạng/animation, không chỉ phân biệt đỏ–xanh.  
* Phụ đề cho nội dung lời nói; thông báo cá cắn có nhiều kênh tín hiệu.  
* Auto-sort, chuyển nhanh vào rương, công thức đánh dấu thiếu nguyên liệu.  
* Có chế độ câu cá thư giãn; không khóa thành tựu cốt lõi do dùng trợ năng.  
* Combat assist tùy chọn ở cấp world: giảm sát thương nhận 30%; thiết lập hiển thị với mọi thành viên, không bí mật khác nhau theo client.

## **12.5. Giao tiếp**

MVP có ping địa điểm, biểu cảm và thông báo hành động quan trọng; voice chat dùng nền tảng bên ngoài. Text chat chỉ đưa vào bản 1.0 nếu có thời gian triển khai mute, giới hạn spam và bộ lọc hiển thị phù hợp. Không xây hệ thống voice riêng ở giai đoạn đầu.

# **13\. Định hướng hình ảnh và âm thanh**

## **13.1. Hình ảnh**

* Tile gốc 16×16 px; nhân vật tham chiếu 16×24 hoặc 16×32 px tùy silhouette, thống nhất trước khi sản xuất asset.  
* Camera orthographic 2D; render theo integer scale khi phù hợp, không buộc cả UI vào cùng độ phân giải pixel thấp.  
* Bảng màu nông trại/làng ấm; khu sương giảm bão hòa; khi khôi phục đèn, vùng trở nên sáng và có thêm chuyển động môi trường.  
* Silhouette quái phân biệt ngay trên nền đất/cỏ; hitbox không giấu sau tán cây.  
* Nông sản, cá và vật liệu dùng icon riêng, không chỉ đổi màu một sprite.  
* Tùy biến ngoại hình MVP: tóc, màu tóc, màu da, 4 bộ trang phục; không chỉ số gameplay theo ngoại hình.

## **13.2. Animation tối thiểu**

Idle, đi bộ, dùng công cụ, câu cá, đánh, né, trúng đòn, gục và tương tác. Di chuyển 8 hướng nhưng sprite có thể dùng 4 hướng với lật ngang được duyệt. Áo/tóc phải tương thích hệ layer để không phải vẽ lại mọi tổ hợp.

## **13.3. Âm thanh**

Nhạc dịu tại nông trại, âm nước rõ ở hồ, nhịp căng vừa phải trong phế tích. Đèn được khôi phục thêm lớp nhạc/tiếng chim để người chơi nghe thấy tiến trình. SFX quan trọng: đất được tưới, thu hoạch, cá cắn, thanh câu nguy hiểm, telegraph boss, thao tác thành công/thất bại và xác nhận lưu.

MVP mục tiêu 5 vòng nhạc nền ngắn và khoảng 35–50 SFX tái sử dụng có kiểm soát. Con số phụ thuộc khả năng sản xuất; chất lượng tín hiệu gameplay ưu tiên hơn số lượng track.

# **14\. Kiến trúc kỹ thuật đề xuất**

## **14.1. Engine và nền tảng**

Đề xuất Godot 4.x bản ổn định được chốt lúc khởi động, do phù hợp pipeline 2D. Unity cũng khả thi nếu đội ngũ có sẵn kinh nghiệm/tooling; không có yêu cầu đổi engine chỉ để theo tài liệu.

Trước khi chốt, làm technical spike cho: pixel rendering, input tay cầm, tile interaction, save/load và kết nối 4 máy qua transport dự kiến. Không mặc định networking cấp engine đã bao gồm lobby/relay hoặc xuyên NAT.

## **14.2. Mô hình mạng**

* Host-authoritative, tối đa 4 người; offline chạy cùng logic authority trong tiến trình local.  
* Transport tách khỏi gameplay. Có thể dùng ENet cho LAN/direct-connect ở prototype; Internet cần giải pháp NAT/relay/lobby được thử nghiệm riêng.  
* Với bản phân phối Steam, đánh giá Steam Networking Sockets/relay qua integration được bảo trì và quyền sử dụng tương ứng. Đây là lựa chọn cần kiểm chứng, không phải dependency đã tích hợp.  
* Mục tiêu simulation tick 20 Hz; truyền trạng thái 10–20 Hz tùy loại entity; client render 60 FPS bằng nội suy.  
* EntityId ổn định; chỉ gửi trạng thái vùng người chơi đang ở và dữ liệu toàn cục cần thiết.  
* Vị trí/hướng có thể dùng kênh không đảm bảo theo thứ tự thích hợp; kinh tế, chuyển ngày, nhiệm vụ và thay vùng phải dùng thông điệp đáng tin cậy, có xác nhận và chống lặp.  
* Không cần deterministic lockstep hay rollback netcode toàn thế giới cho MVP.

## **14.3. Các hệ thống và dữ liệu chính**

| Module | Trách nhiệm | Ví dụ dữ liệu |
| :---- | :---- | :---- |
| WorldClock | Ngày, mùa, thời tiết, chuyển ngày | day, season, minute, weather\_seed |
| Grid/Farming | Ô đất, tưới, cây, thu hoạch | tile\_id, crop\_id, revision |
| Inventory/Economy | Túi, rương, tiền, crafting, bán | stack\_id, owner\_id, transaction\_id |
| Fishing | Phiên câu, bảng cá, kết quả | session\_id, fish\_table, difficulty |
| Combat | AI, hit, HP, loot, encounter | entity\_id, encounter\_id, loot\_owner |
| Quest/Progression | Điều kiện, đèn, skill, NPC | quest\_state, world\_flags, player\_xp |
| Session/Identity | Kết nối, quyền, mapping tài khoản | world\_id, player\_id, external\_id |
| Save/Persistence | Snapshot, journal, backup, migration | schema\_version, last\_transaction |
| UI/Accessibility | HUD, menus, input, hỗ trợ | local\_settings |

Thông số item, crop, fish, monster và recipe tách khỏi mã gameplay. ID nội bộ không đổi theo ngôn ngữ. Công cụ kiểm tra dữ liệu phải phát hiện recipe tham chiếu item không tồn tại, cá không có khung xuất hiện và nhiệm vụ thiếu đường hoàn thành.

## **14.4. Save và tính bền vững**

* Snapshot khi ngủ/chuyển ngày, khi chủ động lưu/thoát và autosave mục tiêu mỗi 5 phút thực.  
* Các giao dịch quan trọng như mua, chế tạo, chuyển kho và nhận thưởng ghi journal bền trước khi gửi thông báo thành công.  
* Khi load: đọc snapshot, phát lại journal chưa nằm trong snapshot theo transaction\_id, không áp lại giao dịch đã xử lý.  
* Snapshot mới ghi vào file tạm rồi atomic replace khi nền tảng cho phép; journal không bị xóa trước khi snapshot mới được xác nhận ghi thành công.  
* Giữ 3 backup luân phiên, có world\_id, schema\_version, checksum và mốc thời gian.  
* Schema có migration tuần tự; tạo backup trước khi nâng phiên bản, không sửa thẳng file duy nhất.  
* Tắt máy đột ngột có thể mất vị trí hoặc trạng thái không được journal kể từ checkpoint; không hứa hẹn khôi phục mọi khung hình. Mục tiêu là không nhân đồ, không tạo số dư âm và không mất giao dịch đã xác nhận trong các kịch bản test.  
* Cloud save nếu có chỉ đồng bộ khi đóng world; không merge hai tiến trình world chạy đồng thời. Xung đột yêu cầu chọn một bản, giữ backup bản còn lại.

## **14.5. Định danh và an toàn cơ bản**

Trong offline, chủ thế giới có local UUID. Khi mở online, mapping UUID với tài khoản nền tảng được tạo sau xác thực, không dựa trên tên hiển thị do client gửi. Nhân vật khách nhận định danh đã xác thực từ hệ thống lobby/transport được chọn.

Host kiểm tra độ dài input, phạm vi số lượng, tốc độ yêu cầu, quyền và khoảng cách tương tác. Không tải/chạy mã do client gửi. Không đưa token phiên vào log chia sẻ. Chỉ lưu dữ liệu định danh tối thiểu cần để nhận lại nhân vật.

Người sở hữu save offline vẫn có thể chỉnh file; game không hứa anti-cheat tuyệt đối. Không dùng tính năng cạnh tranh hoặc kinh tế toàn cầu để tránh biến giới hạn này thành rủi ro sản phẩm.

## **14.6. Mục tiêu phi chức năng**

* 60 FPS ở 1080p trên máy PC phổ thông mục tiêu, cấu hình tham chiếu phải được chốt sau prototype.  
* 4 người, mỗi người ở khu khác nhau, vẫn chạy một ngày đầy đủ không lỗi trạng thái.  
* Kịch bản kiểm thử mạng: RTT 50/100/150 ms, jitter 30 ms, packet loss 1–3%; ghi lại độ giật, kết quả giao dịch và desync.  
* Mục tiêu join phiên nhỏ dưới 15 giây trên môi trường test đã quy định; không dùng làm cam kết cho mọi Internet.  
* UI không khóa hàng giây trong autosave; theo dõi p95/p99 frame time và thời gian ghi.  
* Offline không phát sinh lời gọi mạng bắt buộc; telemetry nếu có phải tùy chọn, không cản chơi khi từ chối.

# **15\. Phạm vi nội dung và các mốc sản phẩm**

Các số lượng dưới đây là **tổng ở từng mốc**, không phải số tăng thêm. Boss được tính riêng với quái thường; tầng phế tích được tính riêng với khu chức năng.

| Hạng mục | Vertical slice | MVP có thể playtest | Bản 1.0 mục tiêu |
| :---- | :---- | :---- | :---- |
| Chế độ | Offline \+ co-op 2 người | Offline \+ co-op 1–4 người | Offline \+ co-op 1–4 người |
| Mùa | Một ngày mẫu, có qua đêm | Xuân 28 ngày lặp | 4 mùa × 28 ngày |
| Khu chức năng | Farm \+ hồ \+ 1 phòng chiến đấu nhỏ | 5 | 7 |
| Tầng phế tích | 1 phòng | 3 tầng | 12 tầng / 3 nhánh |
| Cây | 2 | 8 | 24 |
| Cá | 3 | 10 | 32 |
| Quái thường | 2 | 4 | 12 |
| Boss | 0 | 1 | 3 |
| NPC | 1 | 6 | 10 |
| Loại vũ khí | Kiếm | Kiếm | Kiếm, giáo, búa |
| Cấp công cụ | Cơ bản | Cơ bản, đồng | Cơ bản, đồng, sắt, thép |
| Kỹ năng | XP thử nghiệm | 3 kỹ năng × 3 cấp | 3 kỹ năng × 10 cấp |
| Recipe | 3 | 12 | 40 |
| Nhiệm vụ định nghĩa thủ công | 3 hướng dẫn | 8, gồm hướng dẫn và tuyến đèn 1 | 30 |
| Đèn sương | Mock phản hồi | 1 hoàn chỉnh | 3 hoàn chỉnh |
| Máy chế biến | Không | Không | 4 loại |
| Mục tiêu thời lượng | 20–30 phút trình diễn vòng lặp | 3–5 giờ đến đèn 1 | 20–30 giờ đến kết thúc chính |

Thời lượng khác nhau theo solo/co-op, mức đọc hội thoại và trợ năng. Không kéo dài bằng cách bắt lặp nhiệm vụ vô ích để đạt số giờ.

## **15.1. Bắt buộc trong MVP**

* Gieo, tưới, tăng trưởng, thu hoạch, mua/bán, túi/rương và thức ăn.  
* Câu cá đủ vòng lặp, ít nhất một chế độ trợ năng.  
* Chiến đấu có né, 4 quái, 1 boss, loot và xử lý gục.  
* Tiến trình ba hoạt động hội tụ vào đèn đầu tiên.  
* Offline hoàn chỉnh; Internet co-op 4 người qua phương án kết nối đã chốt; host save, reconnect và quyền cơ bản.  
* Ngủ/chuyển ngày đồng bộ, đóng góp công trình, journal giao dịch và backup.  
* Hướng dẫn, cài đặt điều khiển và tín hiệu giao diện thiết yếu.

## **15.2. Hoãn khỏi MVP**

4 mùa thật, nhiều biome, thêm vũ khí, máy chế biến, chất lượng nông sản, tưới tự động, câu chuyện NPC dài, text chat và nội dung trang trí lớn. Các tính năng này chỉ được thêm sau khi core loop/save/co-op đạt tiêu chí.

## **15.3. Ngoài kế hoạch 1.0 cơ sở**

Chăn nuôi, thú cưỡi, kết hôn, con cái, modding chính thức, mobile/console, cross-play, dedicated server, public matchmaking và host migration. Có thể lập GDD mở rộng sau, không ngầm cộng vào phạm vi hiện tại.

# **16\. Hướng dẫn và kịch bản chơi mẫu**

## **16.1. 30 phút đầu**

| Thời điểm tương đối | Trải nghiệm | Điều cần học |
| :---- | :---- | :---- |
| 0–3 phút | Chọn ngoại hình, nhận đất và dụng cụ | Di chuyển, tương tác, mục tiêu đèn |
| 3–8 phút | Cuốc 4 ô, gieo 4 hạt, tưới | Đất khô/ướt, thể lực, lịch tăng trưởng |
| 8–13 phút | Ra hồ, bắt cá hướng dẫn độ khó thấp | Câu cá, trợ năng, giữ/bán cá |
| 13–18 phút | Tập kiếm ở bìa rừng, hạ 2 giọt sương | Telegraph, né, ăn, đường về |
| 18–22 phút | Về nhà, gửi thùng bán, ngủ | Ngày mới, tiền, save |
| 22–30 phút | Chăm cây ngày 2, chọn kiếm tiền hoặc góp sửa cầu | Tự chọn mục tiêu và hiểu ba hoạt động liên kết |

Không bắt người chơi chờ đủ bốn ngày để thấy thu hoạch lần đầu: có sẵn 2 cây hướng dẫn gần trưởng thành, gắn nhãn rõ. Chúng không thay đổi quy tắc tăng trưởng của hạt mới gieo. Thời lượng bảng là mục tiêu thực tế có pause hướng dẫn, không phải kịch bản chạy theo đồng hồ chính xác.

## **16.2. Một buổi co-op 4 người**

* Sáng: A chăm ruộng; B câu cá; C và D vào phế tích. Không có thưởng/phạt bắt buộc cho phân công này.  
* Trưa: A chế tạo thức ăn và góp gỗ sửa hạng mục; B gửi cá bán để kiếm tiền nâng túi cá nhân.  
* Chiều: nhóm tập hợp tại phế tích. Người đến giữa encounter chờ phòng kết thúc rồi tham gia encounter kế tiếp.  
* Tối: mọi người kiểm tra đóng góp đèn, gửi hàng và bấm ngủ. Nếu B đang câu, B hoàn thành hoặc hủy lượt câu rồi tự chọn sẵn sàng.  
* Sáng hôm sau: công trình tiến triển, tiền từ thùng bán cộng đúng người; cả nhóm tự chọn hoạt động mới.

# **17\. Kế hoạch sản xuất và nguồn lực**

## **17.1. Đội hình tham chiếu**

Một nhóm khoảng 6 người: 1 game designer/producer, 2 lập trình gameplay/network, 2 nghệ sĩ 2D/animation/UI và 1 QA/content hỗ trợ; âm nhạc/SFX có thể thuê ngoài. Đây chỉ là cấu hình để lập kế hoạch, chưa phải nhân sự được xác nhận. Hai lập trình viên cần kinh nghiệm persistence/networking, hoặc phải tăng thời gian spike và tư vấn.

Một người làm toàn bộ nên giảm số lượng nội dung và cân nhắc ưu tiên prototype offline trước; tuy nhiên phải thiết kế quyền dữ liệu/save ngay từ đầu, không giả định thêm co-op cuối dự án là công việc nhỏ.

## **17.2. Lộ trình tham chiếu**

| Mốc | Thời gian minh họa | Đầu ra và điều kiện qua mốc |
| :---- | :---- | :---- |
| A — Pre-production/technical spike | Tuần 1–3 | Chốt engine, thử transport Internet, loop di chuyển/tương tác, save atomic và transaction |
| B — Vertical slice | Tuần 4–9 | Trồng–câu–đánh–ngủ hoàn chỉnh, offline/co-op 2 người cùng dữ liệu, thử 4 client kỹ thuật |
| C — MVP alpha | Tuần 10–21 | Nội dung MVP, 4 người Internet, boss, đèn 1, phân quyền, reconnect và backup |
| D — MVP beta | Tuần 22–27 | Sửa dupe/save/desync, test 3–5 giờ, UX, trợ năng và cân bằng |
| E — Mở rộng 1.0 | Thêm khoảng 5–8 tháng nếu các gate đạt | 4 mùa, 7 khu, 3 đèn, nội dung NPC và polish |

Đây là khoảng ước lượng để thảo luận, không cam kết tiến độ hay ngân sách. Cần thêm dự phòng 20–30% sau khi có velocity thực tế; giai đoạn E không được tự động phê duyệt khi MVP còn lỗi lưu/mạng.

## **17.3. Phụ thuộc quan trọng**

* Authority \+ inventory transaction phải có trước crafting, shipping và co-op harvesting.  
* WorldClock \+ day transition phải ổn định trước crop, weather và lịch NPC.  
* Save schema \+ identity phải có trước lời hứa chuyển offline/online không mất tiến trình.  
* Transport Internet phải được thử ở mạng gia đình khác nhau trước khi sản xuất nhiều nội dung co-op.  
* Bộ quy chuẩn sprite/animation phải chốt trước khi tăng số trang phục hoặc loại công cụ.

## **17.4. Cắt phạm vi khi chậm**

Thứ tự cắt: trang trí bổ sung → hội thoại phụ → số recipe → số cá/cây ngoài bộ cân bằng tối thiểu → vũ khí phụ/bản đồ mở rộng. Không cắt kiểm thử save, giao dịch, offline độc lập, reconnect hoặc tính hợp lệ của co-op chỉ để giữ số lượng nội dung.

# **18\. QA và tiêu chí nghiệm thu**

## **18.1. Test matrix tối thiểu**

Solo offline, host online một mình, co-op 2/3/4 người, người chơi ở cùng/khác khu, join giữa ngày, join gần chuyển ngày, rời giữa giao dịch, host thoát/crash, packet loss, disk full, save phiên bản cũ và controller/keyboard.

## **18.2. Ca kiểm thử bắt buộc**

| ID | Kịch bản | Kết quả chấp nhận |
| :---- | :---- | :---- |
| OFF-01 | Chặn mạng, tạo và chơi world mới | Trồng/câu/đánh/lưu/load hoạt động, không buộc đăng nhập dịch vụ game |
| OFF-02 | Chơi offline → mở co-op → về offline | Cùng world\_id, tiền/đồ/ngày không reset |
| FARM-01 | Gieo củ cải ngày 1, tưới đủ 4 ngày | Thu được sáng ngày 5, không sớm hoặc trễ 1 ngày |
| FARM-02 | Bỏ tưới 1 ngày | Tăng trưởng dừng đúng 1 ngày, không chết cây |
| FARM-03 | Hai người thu cùng ô | Chỉ một sản lượng, không nhân đồ hoặc mất cây không nhận đồ |
| FISH-01 | Câu mọi khung giờ/thời tiết MVP | Luôn có bảng cá hợp lệ; hỗ trợ câu không khóa nhiệm vụ |
| COMBAT-01 | Một người solo boss bằng trang bị phù hợp | Có đường thắng không cần đồng đội; telegraph đọc được |
| COMBAT-02 | Hai người đánh, hai người ở farm | Scaling theo 2 người trong encounter, không theo 4 người trong lobby |
| INV-01 | Hai người lấy món cuối khỏi rương | Tổng số lượng trước/sau được bảo toàn |
| CRAFT-01 | Mất mạng sau khi gửi craft | Hoặc không craft và giữ đầu vào, hoặc craft đúng một lần; không trạng thái nửa chừng |
| SELL-01 | Hai người gửi hàng rồi một người rời | Tiền chia đúng contributor\_id, reconnect không cộng lần hai |
| TIME-01 | Ngủ với 4 người, 1 người chưa ready | Chưa chuyển ngày; đến 24:00 vẫn xử lý được |
| TIME-02 | Người đang chờ ngủ mất kết nối | Sau grace period không khóa chuyển ngày |
| NET-01 | Reconnect cùng tài khoản | Nhận đúng nhân vật, không nhận lại starter, không replay input cũ |
| SAVE-01 | Kill process ở từng bước commit/save | File phục hồi được; không nhân đồ, âm tiền hoặc mất transaction đã ACK trong test |
| SAVE-02 | Disk full/quyền ghi bị từ chối | Báo lỗi, không ACK lưu thành công, giữ bản save cũ hợp lệ |
| SAVE-03 | Load save cũ và migration thất bại | Có backup, không phá bản cũ; thông báo phục hồi rõ |
| PERM-01 | Khách yêu cầu mở kho riêng/phá công trình trái quyền | Host từ chối, không thay dữ liệu |
| PROG-01 | Chủ world tiến triển khi bạn bè offline | Nhiệm vụ chung tiến; đồ/kỹ năng của khách giữ nguyên |
| ECON-01 | Kiểm tra mọi recipe/mua/bán | Không có loop sinh tiền vô hạn đã biết |

## **18.3. Gate phát hành MVP**

* Không còn blocker làm hỏng save, nhân/mất vật phẩm hoặc kẹt tuyến chính trong tập test đã quy định.  
* Hoàn thành playthrough solo và co-op 4 người từ đầu tới đèn thứ nhất.  
* Soak test 4 người tối thiểu 2 giờ, thực hiện đổi khu, ngủ, crafting và reconnect nhiều lần.  
* Ít nhất 5 người mới ngoài nhóm phát triển thử onboarding; mục tiêu 4/5 người hoàn thành các thao tác chính mà không cần chỉ tay trực tiếp. Đây là gate thử nhỏ, không thay thế nghiên cứu thị trường.  
* Cửa hàng/README/UI nói đúng giới hạn host-owned world, không quảng bá server luôn mở.  
* Các lỗi không chặn còn lại có danh sách, mức ưu tiên và quyết định chấp nhận cụ thể.

# **19\. Đo lường và rủi ro**

## **19.1. Số liệu nên theo dõi trong playtest**

* Thời gian tới lần gieo, thu hoạch, bắt cá và thắng combat đầu tiên.  
* Tiền/ngày, thể lực/ngày và tỷ lệ thời gian theo ba hoạt động.  
* Tỷ lệ bỏ minigame câu, số lần dùng trợ năng, số lần gục và trở về quá muộn.  
* Số ngày đến nâng túi, công cụ đồng và đèn thứ nhất, tách solo/co-op.  
* Session join success, disconnect, reconnect success, thời gian join và độ lệch trạng thái.  
* Transaction bị từ chối/trùng, thời gian save, phục hồi backup và lỗi migration.

Thu thập log local cho QA trước. Nếu gửi telemetry ra ngoài, phải thông báo, xin lựa chọn phù hợp và không thu nội dung chat/định danh không cần thiết. Chưa đặt mục tiêu retention/doanh thu khi chưa có prototype và nhóm người chơi thử.

## **19.2. Rủi ro và đối sách**

| Rủi ro | Tác động | Đối sách |
| :---- | :---- | :---- |
| Phạm vi “giống Stardew Valley” không giới hạn | Nội dung tăng không kiểm soát | Chốt MVP một mùa, một đèn; backlog tách khỏi cam kết |
| Thêm multiplayer quá muộn | Phải viết lại save/inventory/AI | Authority và transaction từ vertical slice |
| Kết nối LAN tốt nhưng Internet thất bại | Co-op không dùng được với bạn bè | Spike relay/NAT trên nhiều mạng từ giai đoạn A |
| Nhân đồ do retry/chuyển ngày | Phá kinh tế, mất tin tưởng | Journal, request\_id, atomic commit, fault injection |
| Một hoạt động cho lợi ích vượt trội | Người chơi bỏ hai hệ thống còn lại | Cân bằng theo thời gian \+ thể lực \+ nguồn tài nguyên độc đáo |
| Chênh tiến trình trong nhóm | Người mới thấy mình vô ích | Mở vùng chung, trang bị đầu đủ dùng, không khóa vai trò |
| Host rời làm gián đoạn | Kỳ vọng sai về online | UI rõ, save khi rời, không hứa host migration |
| Khối lượng pixel animation lớn | Chậm sản xuất | Quy chuẩn layer, giới hạn outfit và vũ khí MVP |
| Cảm giác giống bản sao | Thiếu bản sắc | Đèn sương, làng ven sông, nhân vật và asset nguyên gốc |

# **20\. Quyết định cần xác nhận trước khi khóa GDD**

1\. **Nền tảng:** giữ PC-first hay cần mobile/console? Nếu có nền tảng khác, phải ước lượng lại UI, input, hiệu năng và multiplayer.

2\. **Quy mô:** giữ co-op tối đa 4 người? Tăng số người không chỉ tăng một con số mà còn thay đổi kinh tế, bản đồ và tải mô phỏng.

3\. **Đội ngũ/ngân sách:** có bao nhiêu người, kinh nghiệm engine/networking thế nào và thời hạn mong muốn?

4\. **Định hướng hình ảnh:** pixel art nguyên gốc như đề xuất, hay 2D vẽ tay/3D low-poly?

5\. **Mô hình online:** world của host như đề xuất hay world luôn mở trên server? Phương án sau cần backend, vận hành và thiết kế quyền sở hữu khác.

6\. **Độ sâu life sim:** chỉ NPC/nhiệm vụ nhẹ trong 1.0, hay bắt buộc chăn nuôi/tình cảm? Nếu thêm, cần bỏ hoặc hoãn hạng mục khác.

Không cần trả lời các câu này mới dùng được GDD v0.1 để thảo luận. Trước khi cam kết sản xuất, các giả định ảnh hưởng lớn phải được xác nhận và cập nhật thành v0.2.

## **20.1. Bước triển khai khuyến nghị**

Ưu tiên một vertical slice có thể chơi được: **gieo 2 loại cây → bắt 3 loại cá → đánh 2 loại quái → chế tạo/bán → ngủ → lưu/load → chơi lại cùng một người khác**. Đồng thời thử tải 4 client và đường kết nối Internet thật. Chỉ mở rộng nội dung sau khi vòng lặp này vừa vui vừa không lỗi dữ liệu.

# **Phụ lục A. User story cốt lõi**

* Là người chơi solo, tôi muốn tiếp tục nông trại khi mất Internet để tiến trình không phụ thuộc dịch vụ online.  
* Là chủ thế giới, tôi muốn mời bạn vào world đang chơi mà không tạo nông trại mới.  
* Là người tham gia, tôi muốn giữ tiền, đồ và kỹ năng khi reconnect để không bị mất công sức.  
* Là người làm nông, tôi muốn biết cây còn bao nhiêu ngày lớn và có kịp mùa không.  
* Là người câu cá, tôi muốn giảm độ khó thao tác mà không bị loại khỏi tuyến nhiệm vụ.  
* Là người chiến đấu, tôi muốn đọc được đòn nguy hiểm và có cơ hội cứu đồng đội.  
* Là thành viên nhóm, tôi muốn biết tiền bán hàng thuộc ai và không thể bị tiêu tiền cá nhân trái ý.  
* Là host, tôi muốn hạn chế phá dỡ và phục hồi backup khi có sai sót.

# **Phụ lục B. Thuật ngữ**

| Thuật ngữ | Nghĩa trong tài liệu |
| :---- | :---- |
| GDD | Game Design Document, tài liệu thiết kế trò chơi |
| MVP | Bản tối thiểu đủ kiểm chứng trải nghiệm đầy đủ đã xác định |
| Vertical slice | Lát cắt nhỏ nhưng chạy xuyên suốt các hệ thống quan trọng |
| Host | Máy/người sở hữu và đang vận hành thế giới trong phiên |
| Client | Máy người tham gia kết nối tới host |
| Authority | Nơi có quyền quyết định trạng thái hợp lệ cuối cùng |
| Snapshot | Bản chụp dữ liệu thế giới/nhân vật tại một thời điểm |
| Journal | Nhật ký giao dịch để phục hồi thay đổi sau snapshot |
| ACK | Xác nhận rằng thao tác đã được xử lý theo quy tắc |
| Encounter | Một cuộc chạm trán trong phòng/vùng chiến đấu |
| Telegraph | Tín hiệu báo trước một đòn hoặc vùng nguy hiểm |
| RTT | Thời gian gói tin đi và phản hồi qua mạng |

**Kết luận thiết kế:** Một game nông trại phiêu lưu có bản sắc riêng, trong đó trồng trọt, câu cá và chiến đấu cùng phục vụ việc khôi phục thung lũng; offline là chế độ hoàn chỉnh và co-op được xây trên cùng dữ liệu, không phải tính năng ghép thêm ở cuối dự án.