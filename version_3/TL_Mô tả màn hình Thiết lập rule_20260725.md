## Tong quan
| Mô tả màn hình: Thiết lập Rule tự động gán Benefit (C&B)\_Ver1.0 |
| --- |
| 26/07/2026 - Người lập: HoangNV121 |
| LINK màn hình: https://fptsoftware362.sharepoint.com/:u:/r/sites/FPT\_HRDX/Shared%20Documents/02.%20FIS/10.%20WIP/40.%20DESIGN/FSD/05.%20PR/07.%20Giai%20%C4%91o%E1%BA%A1n%2002/02.%20C%26B/05.%20Wireframe,%20m%C3%A0n%20h%C3%ACnh%20Demo/10\_C\_B\_Benefit\_Rule\_M%E1%BB%9AI\_Ver1\_6.html?d=wdba85db0630c424bba9bf3d5a86091b8&csf=1&web=1&e=FDHWu5 |
| NaN |
| NaN |
| 1. Mục đích màn hình |
| Màn hình cho phép người dùng C&B tự thiết lập rule: khai báo điều kiện (IF) để xác định nhân viên nào thỏa, khai báo kết quả (THEN) là benefit gì và giá trị bao nhiêu, khai báo trường hợp loại trừ, và thiết lập lịch để hệ thống tự động quét + gán benefit theo rule. |
| NaN |
| 2. Phạm vi màn hình này KHÔNG bao gồm |
| - Không tự xây lại màn hình theo dõi tiến trình chạy (Job Monitor/Job Scheduler) vì PeopleX đã có sẵn Scheduled Job Manager dùng chung cho mọi module. Lịch sử chạy thật sự (thành công/thất bại, lý do lỗi) sẽ nằm ở đó, màn hình này chỉ có link trỏ sang. |
| - Không có màn hình riêng để quản lý "Job" tách khỏi "Rule" — mỗi Rule tự mang theo lịch trình của nó, không có khái niệm Job trung gian. |
| NaN |
| 3. Cấu trúc màn hình |
| - Thông tin chung: thông tin định danh rule, benefit áp dụng, tần suất hưởng. |
| - Điều kiện áp dụng (IF): điều kiện để nhân viên được xét gán benefit. |
| - Trường hợp loại trừ (Exclusion): điều kiện tuy thỏa IF nhưng vẫn bị loại. |
| - Kết quả áp dụng (THEN): benefit được gán là gì, giá trị bao nhiêu, có chi trả qua Payroll không. |
| - Lịch trình đồng bộ: khi nào hệ thống tự quét/gán, và link xem lịch sử chạy. |
| - AI diễn giải rule: diễn giải bằng ngôn ngữ tự nhiên nội dung rule đang khai báo, để người dùng tự kiểm tra logic trước khi lưu. |

## Field Dictionary
| Mô tả nhanh về các field, nút, hoặc các dữ liệu trong màn hình | Unnamed: 1 | Unnamed: 2 | Unnamed: 3 | Unnamed: 4 | Unnamed: 5 | Unnamed: 6 |
| --- | --- | --- | --- | --- | --- | --- |
| Khu vực (Card) | Tên field | Bắt buộc | Kiểu | Giá trị / Option | Điều kiện hiển thị | Mô tả / Logic xử lý |
| Toolbar | Đóng | - | Button | - | Luôn hiện | Thoát màn hình, không lưu thay đổi. |
| Toolbar | Lưu nháp | - | Button | - | Luôn hiện | Lưu rule ở trạng thái Nháp. |
| Toolbar | Đồng bộ ngay | - | Button | - | Chỉ bấm được khi rule đang Active | Submit 1 lần chạy thật (quét + gán) vào Scheduled Job Manager. Bị khoá (disabled) khi rule còn Nháp. |
| Toolbar | Xoá rule | - | Button | - | Luôn hiện | Xoá rule. |
| Toolbar | Kích hoạt | - | Button | - | Luôn hiện | Chuyển trạng thái Nháp -> Active. Đồng thời mở khoá nút Đồng bộ ngay. |
| Thông tin chung | Tên rule | Có | Text | - | Luôn hiện | Tên hiển thị của rule. |
| Thông tin chung | Benefit áp dụng | Có | Select | Danh mục Benefit Master | Luôn hiện | Chọn benefit sẽ được gán. Thuộc tính Cash/Non-cash của benefit lấy từ Benefit Master, quyết định field hiển thị ở card THEN. |
| Thông tin chung | Ngày hiệu lực | Có | Date | - | Luôn hiện | Ngày rule bắt đầu có hiệu lực (khác với ngày hiệu lực của từng bản ghi ERN sinh ra cho từng nhân viên - xem mục Business Rules, mục 6). |
| Thông tin chung | Độ ưu tiên | Không | Number | Mặc định 1 | Luôn hiện | Dùng để xử lý khi 2 rule cùng thỏa 1 nhân viên và xung đột kết quả. Số nhỏ hơn = ưu tiên cao hơn. |
| Thông tin chung | Mã rule | - | Text (readonly) | Tự sinh | Luôn hiện | Mã hệ thống tự sinh, không sửa được. |
| Thông tin chung | Phạm vi áp dụng | Không | Select | Toàn Tập đoàn / Theo Pháp nhân | Luôn hiện | - |
| Thông tin chung | Tần suất | Không | Select | Một lần/năm, Hằng tháng, Một lần duy nhất | Luôn hiện | Tần suất NHÂN VIÊN được hưởng benefit. Khác với "Occurs" ở Lịch trình đồng bộ (đó là tần suất hệ thống quét/kiểm tra, không phải tần suất hưởng). |
| Thông tin chung | Người phụ trách | Không | Text | - | Luôn hiện | - |
| Điều kiện áp dụng (IF) | AND/OR | - | Toggle | AND / OR | Luôn hiện | Cách kết hợp nhiều dòng điều kiện trong bảng bên dưới. |
| Điều kiện áp dụng (IF) | Tiêu chí | Có | Select | Element (PR\_105) hoặc Element Rule (PR\_039) | Luôn hiện | Element lấy trực tiếp từ hồ sơ HR. Element Rule là kết quả sau khi hệ thống chạy công thức lương. |
| Điều kiện áp dụng (IF) | Toán tử | Có | Select | IN, = | Luôn hiện | - |
| Điều kiện áp dụng (IF) | Giá trị | Có | Text | - | Luôn hiện | - |
| Điều kiện áp dụng (IF) | Thêm điều kiện / Thêm nhóm lồng nhau | - | Button | - | Luôn hiện | Thêm dòng điều kiện. Nút "nhóm lồng nhau" hiện chỉ là placeholder giao diện, logic nhóm điều kiện lồng nhau chưa triển khai. |
| Trường hợp loại trừ (Exclusion) | AND/OR | - | Toggle | AND / OR | Luôn hiện | Đồng nhất với IF: cách kết hợp nhiều dòng điều kiện loại trừ. |
| Trường hợp loại trừ (Exclusion) | Bật/tắt loại trừ | - | Switch | - | Luôn hiện | Tắt thì toàn bộ bảng điều kiện loại trừ không áp dụng. |
| Trường hợp loại trừ (Exclusion) | Tiêu chí / Toán tử / Giá trị | Có | Select/Select/Text | - | Chỉ hiện khi Bật/tắt = Bật | Cấu trúc bảng giống hệt IF (trước đây có cột Phạm vi riêng - đã bỏ để đồng nhất). |
| Kết quả áp dụng (THEN) | Loại chi trả | - | Text (readonly) | Cash / Non-cash – Có chịu thuế / Non-cash – Không chịu thuế | Luôn hiện | Đọc từ Benefit Master theo Benefit đã chọn, không sửa tại đây. |
| Kết quả áp dụng (THEN) | Thuộc tính kết quả / Cách xác định / Giá trị | Có (ít nhất 1 dòng) | Select/Select/Text | - | Luôn hiện | Bảng tùy biến, thêm/xoá được dòng - thay cho 1 dropdown cố định trước đây. Dùng chung cho cả Cash và Non-cash, mỗi loại benefit tự chọn thuộc tính phù hợp (VD Cash dùng "Giá trị chi trả", Non-cash chịu thuế dùng thêm "Giá trị quy đổi tính thuế" + "Kỳ ghi nhận thu nhập chịu thuế"). |
| Kết quả áp dụng (THEN) | Thông tin chi trả (Payment type) | Có nếu Cash | Card chọn 1 + Select | Trả cùng lương (On-cycle) / Trả ngoài lương (Off-cycle) | CHỈ hiện khi Loại chi trả = Cash | Non-cash không có khoản tiền chi trả qua Payroll nên không cần mục này. |
| Lịch trình đồng bộ | Lịch hiện tại | - | Text (readonly) | - | Luôn hiện | Tóm tắt lịch đang áp dụng, chi tiết chỉnh sửa trong popup. |
| Lịch trình đồng bộ | Chỉnh sửa lịch trình | - | Button | - | Luôn hiện | Mở popup Thiết lập lịch đồng bộ. |
| Lịch trình đồng bộ | Khi trùng Rule khác đang chạy | Không | Select | Xếp hàng chờ / Bỏ qua lần này | Luôn hiện | Cách xử lý khi 2 lịch cùng đụng 1 Rule tại cùng thời điểm. Cơ chế PHÁT HIỆN trùng luôn bật, không tắt được - field này chỉ chọn cách xử lý. |
| Lịch trình đồng bộ | Chạy thử — xem trước 1 NV | - | Button | - | Luôn hiện, kể cả khi rule đang Nháp | Chạy ở chế độ xem trước (không ghi ERN thật), cho phép test logic trước khi Kích hoạt. |
| Lịch trình đồng bộ | Xem lịch sử đồng bộ | - | Link | - | Luôn hiện | Mở popup xem lịch sử các lần chạy gần đây. |
| Popup Lịch đồng bộ | Xảy ra (Occurs) | Có | Toggle | Once / Recurring / Manual | Luôn hiện | Once = chạy đúng 1 lần tại First Occurrence. Recurring = chạy lặp lại theo Recurring Pattern. Manual = không có lịch tự động, tương đương với việc chỉ bấm nút Đồng bộ ngay. |
| Popup Lịch đồng bộ | Định kỳ (Recurring Pattern) | Có nếu Recurring | Select | Daily / Weekly / Monthly / Yearly | Chỉ hiện khi Occurs = Recurring | Weekly chạy theo đúng thứ + giờ của First Occurrence. Monthly chạy theo đúng ngày + giờ của First Occurrence. Không có field chọn thứ/ngày riêng. |
| Popup Lịch đồng bộ | Last of period | Không | Checkbox | - | Chỉ hiện khi Recurring Pattern = Weekly hoặc Monthly | Nếu tích: Weekly chạy vào Chủ Nhật cuối tuần, Monthly chạy vào ngày cuối tháng - bất kể ngày của First Occurrence. |
| Popup Lịch đồng bộ | Lần chạy đầu tiên (First Occurrence) | Có | Datetime | - | Ẩn khi Occurs = Manual | Không cho chọn thời điểm quá khứ. |
| Popup Lịch đồng bộ | Kết thúc vào (Ending On) | Có nếu Recurring | Date | - | Chỉ hiện khi Occurs = Recurring | Phải sau First Occurrence. |

## mô tả Popup Lịch sử chạy
| Popup: Lịch sử chạy (mở từ link "Xem lịch sử đồng bộ" ở card Lịch trình đồng bộ) | Unnamed: 1 | Unnamed: 2 |
| --- | --- | --- |
| NaN | NaN | NaN |
| Mục đích | NaN | NaN |
| Hiển thị lịch sử các lần chạy Sync của rule đang xem, phục vụ tra cứu nhanh các số liệu nghiệp vụ (Gán mới/Bỏ qua/Loại trừ/Xung đột) mà Scheduled Job Manager dùng chung KHÔNG có, vì đây là số liệu riêng của C&B. | NaN | NaN |
| Popup này KHÔNG thay thế Scheduled Job Manager. Nếu Trạng thái = Thất bại và cần xem lý do lỗi kỹ thuật chi tiết (timeout, mất kết nối...), phải sang Scheduled Job Manager > Job Monitor để xem, vì đây là thông tin hạ tầng dùng chung, không lưu riêng ở đây. | NaN | NaN |
| NaN | NaN | NaN |
| Mô tả từng cột | NaN | NaN |
| Cột | Kiểu / Ví dụ | Business rule - khi nào xuất hiện giá trị đó |
| Thời điểm | dd/mm hh:mm, hoặc "Vừa xong" cho dòng mới nhất trong phiên | Ngày giờ hệ thống THỰC SỰ thực thi lần quét/gán này. Lưu ý: đây KHÔNG PHẢI Ngày hiệu lực của từng bản ghi đãi ngộ (ERN) được gán cho nhân viên - 2 khái niệm này có thể lệch nhau (xem Business Rules mục 6). |
| Nguồn | Once / Recurring / Manual — {tên người} | Xác định theo đúng 3 lựa chọn Occurs đã cấu hình ở popup Lịch trình: "Once" — lần chạy đúng 1 lần tại First Occurrence; "Recurring" — tới hạn theo Recurring Pattern (Daily/Weekly/Monthly/Yearly) thì hệ thống tự chạy; "Manual — {tên người bấm}" — có người chủ động bấm nút Đồng bộ ngay, không phụ thuộc Occurs đang cấu hình là gì (nút Đồng bộ ngay luôn dùng được miễn rule đang Active). |
| Gán mới | Số nguyên | Đếm số nhân viên: (1) thỏa điều kiện IF, (2) KHÔNG rơi vào Loại trừ, và (3) CHƯA có bản ghi đãi ngộ (ERN) đang active được sinh từ ĐÚNG Rule này cho ĐÚNG kỳ áp dụng (xem Business Rules mục 2 - không tạo trùng). Đây là số người THỰC SỰ được tạo mới trong lần chạy này. |
| Bỏ qua | Số nguyên | Đếm số nhân viên thỏa IF nhưng ĐÃ có ERN active từ đúng Rule này cho đúng kỳ áp dụng rồi - không tạo trùng. Đây là kết quả BÌNH THƯỜNG của các lần chạy lặp lại (VD Recurring chạy hàng ngày, đa số nhân viên sẽ rơi vào cột này vì đã được gán từ lần chạy trước), không phải lỗi. |
| Loại trừ | Số nguyên | Đếm số nhân viên thỏa IF nhưng bị loại theo đúng bảng điều kiện ở card Trường hợp loại trừ (Exclusion). Khác bản chất với cột Bỏ qua: Loại trừ là do BA chủ động khai báo điều kiện loại; Bỏ qua là do cơ chế chống tạo trùng tự động của hệ thống. |
| Xung đột | Số nguyên | Đếm số nhân viên bị ảnh hưởng bởi việc có 2 Rule active cùng thỏa, cùng gán 1 loại benefit (Business Rules mục 1). Cột này gộp CẢ 2 tình huống: (a) đã phân định được rule thắng vì khác Độ ưu tiên - nhân viên không được RULE ĐANG XEM gán vì đã thua, nhưng hệ thống TỰ xử lý xong, không cần can thiệp; (b) CHƯA phân định được vì 2 rule TRÙNG Độ ưu tiên - cần người phụ trách sửa lại Độ ưu tiên rồi chạy lại. Muốn biết dòng này rơi vào trường hợp (a) hay (b), xem cột Trạng thái. |
| Trạng thái | Thành công / Xung đột — cần xử lý / Thất bại | "Thành công": lần chạy hoàn tất; nếu cột Xung đột > 0 thì tất cả đều thuộc loại (a) - đã tự xử lý xong. "Xung đột — cần xử lý": lần chạy hoàn tất về mặt kỹ thuật nhưng có ít nhất 1 nhân viên rơi vào loại (b) - trùng Độ ưu tiên, đang chờ xử lý tay. "Thất bại": lỗi kỹ thuật khi đang quét (timeout, mất kết nối...), CHƯA hoàn tất việc quét/gán - khi đó 4 cột số liệu (Gán mới/Bỏ qua/Loại trừ/Xung đột) hiển thị dấu "–" vì chưa có dữ liệu, muốn xem lý do lỗi phải sang Scheduled Job Manager. |
| NaN | NaN | NaN |
| Lưu ý đối chiếu số liệu | NaN | NaN |
| Gán mới + Bỏ qua + Loại trừ + Xung đột phải cộng lại bằng đúng tổng số nhân viên được đưa vào đánh giá điều kiện IF trong lần chạy đó (trừ trường hợp Trạng thái = Thất bại, khi đó không có số liệu vì chưa quét xong). Dùng để kiểm tra dữ liệu Run Log có bị thiếu sót hay không. | NaN | NaN |
| Khi Nguồn = Manual, số nhân viên được quét có thể là toàn bộ population (nếu là lần Đồng bộ ngay bình thường) - bảng dữ liệu hiện tại chưa phân biệt trường hợp này với "Chạy thử" (xem trước 1 NV), vì "Chạy thử" hiện không ghi vào bảng lịch sử này (xem sheet Việc còn mở, mục 4 - còn đang chờ chốt phạm vi). | NaN | NaN |

## Business Rules
| STT | Rule | Nội dung xử lý |
| --- | --- | --- |
| 1 | Xung đột ưu tiên giữa 2 rule | Chỉ tính là xung đột khi 2 rule active cùng thỏa 1 NV VÀ cùng gán 1 loại benefit với kết quả khác nhau. Rule có Độ ưu tiên nhỏ hơn thắng. Rule thua bị bỏ qua cho NV đó và được ghi log (không âm thầm mất). Nếu 2 rule trùng độ ưu tiên và xung đột thì hệ thống không tự chọn, đánh dấu "Xung đột - cần xử lý thủ công", tạm không gán benefit. |
| 2 | Không tạo trùng (Idempotency) | Trước khi tạo ERN mới, kiểm tra NV đã có ERN active sinh từ đúng Rule này, cho đúng kỳ áp dụng chưa. Nếu có thì bỏ qua, ghi log riêng "Đã tồn tại - bỏ qua" (khác với "Loại trừ"). ERN phải lưu Rule ID nguồn gốc để trace được. |
| 3 | Khoá khi 2 Job trùng Rule đang chạy | Cơ chế phát hiện trùng lặp là logic lõi, luôn bật, không cho tắt (so giao tập Rule ID đang chạy tại thời điểm thực). Chỉ cấu hình được cách xử lý khi phát hiện trùng: Xếp hàng chờ (mặc định hợp lý cho lịch Recurring) hoặc Từ chối ngay (mặc định hợp lý cho thao tác thủ công). |
| 4 | Lưu trữ lịch sử chạy (Retention) | 4 loại chính sách (giữ vĩnh viễn / xoá cứng / tiered / export rồi xoá) code cứng thành 4 luồng xử lý khác nhau ở tầng hệ thống dùng chung, không xây policy engine tổng quát cho C&B. Các ngưỡng bên trong (số tháng giữ chi tiết, có export trước khi xoá không...) nên để dạng Parameter, có Scope Global/Theo Pháp nhân, đọc runtime - đổi số tháng không cần release code. |
| 5 | Cash / Non-cash | Thuộc tính Cash hay Non-cash được gắn tại Benefit Master (không phải tại Rule). Rule chỉ đọc thuộc tính này để quyết định có hiện mục "Thông tin chi trả" (Payment type) hay không. Cash mới cần chọn Payment type + Kỳ lương; Non-cash bỏ qua hoàn toàn mục này. |
| 6 | Ngày hiệu lực của ERN (bản ghi gán cho từng nhân viên) | Nguyên tắc chung: ưu tiên lấy theo ngày sự kiện/effective date của điều kiện IF trong hồ sơ HR, không lấy theo ngày Sync Job chạy (vì job có thể chạy trễ do backstop, do trùng lock, do lỗi kỹ thuật...). Nếu kỳ lương tương ứng đã khoá sổ tại thời điểm job chạy thì không hồi tố, tự động chuyển sang áp dụng từ kỳ mở gần nhất. Cách xác định cụ thể ngày hiệu lực cho từng loại điều kiện (có Effective Date sẵn / phải suy ra từ dữ liệu tính toán / không suy ra được ngày cụ thể) còn đang được cân nhắc thêm - xem sheet GAP, mục 1. |
| 7 | Occurs = Manual | Rule chỉ chạy khi có người bấm "Đồng bộ ngay", không có lịch tự động. Vì vậy không cần field First Occurrence khi chọn Manual. |
| 8 | Phân biệt nút Kích hoạt và Đồng bộ ngay | Kích hoạt: đổi trạng thái rule từ Nháp sang Active, đồng thời mở khoá nút Đồng bộ ngay. Đồng bộ ngay: thực thi việc quét + gán benefit thật. Nút Đồng bộ ngay bị khoá (disabled) khi rule còn ở trạng thái Nháp. |
| 9 | Chạy thử (Dry-run) | Luôn bấm được kể cả khi rule đang Nháp, vì mục đích là kiểm tra logic trước khi Kích hoạt. Chỉ hiển thị kết quả xem trước cho 1 nhân viên, không ghi EMP ID + ERN thật. |

## Danh sach du lieu mau
| Benefit Master (mau minh hoa) | Unnamed: 1 | Unnamed: 2 |
| --- | --- | --- |
| Ten Benefit | Loai chi tra | Ghi chu |
| Thưởng Tháng 13 | Cash | Trả theo lương cơ bản, gộp vào kỳ lương đã chọn hoặc trả ngoài lương. |
| Voucher quà tặng | Non-cash – Có chịu thuế | Ví dụ giá trị quy đổi 1.000.000đ, cộng vào thu nhập chịu thuế tại kỳ ghi nhận, không chi tiền qua Payroll. |
| FPTcare – Bảo hiểm sức khỏe | Non-cash – Có chịu thuế | Phí bảo hiểm công ty đóng hộ, giá trị quy đổi cộng vào thu nhập chịu thuế. |
| Đồng phục công ty | Non-cash – Không chịu thuế | Hiện vật, không phát sinh giao dịch trên Payroll. |
| Phụ cấp điện thoại | Cash | Phụ cấp cố định hàng tháng. |
| NaN | NaN | NaN |
| Tieu chi dung trong IF / Exclusion (mau minh hoa) | NaN | NaN |
| Nhom | Tieu chi | Nguon |
| Element (PR\_105) | Cấp chức danh (Career Level) | Hồ sơ nhân sự, thời gian thực |
| Element (PR\_105) | Loại hợp đồng (Contract Type) | Hồ sơ nhân sự, thời gian thực |
| Element (PR\_105) | Phòng ban (Department) | Hồ sơ nhân sự, thời gian thực |
| Element (PR\_105) | Đang nghỉ thai sản (Maternity Leave) | Hồ sơ nhân sự, thời gian thực |
| Element (PR\_105) | Đang nghỉ không lương | Hồ sơ nhân sự, thời gian thực |
| Element (PR\_105) | Trạng thái hợp đồng = Đã nghỉ việc | Hồ sơ nhân sự, thời gian thực |
| Element Rule (PR\_039) | Số ngày công thực tế trong năm | Kết quả sau khi chạy công thức lương/chấm công |

## GAP
| STT | Van de | Ghi chu |
| --- | --- | --- |
| 1 | Xác định Ngày hiệu lực như thế nào khi gán cho NV & khi điều kiện không có ngày rõ ràng | Ngoại trừ các case có thể xác định được Ngyaf hiệu lực, VD: Dựa vào ngày OB để khai báo ngày hiệu lực.\nThì các case còn lại (ko có ngày rõ ràng) thì chưa có cách xác định. \nVD: được thưởng Voucher |
| 2 | NaN | NaN |
| 3 | NaN | NaN |
| 4 | NaN | NaN |
| 5 | NaN | NaN |
| 6 | NaN | NaN |