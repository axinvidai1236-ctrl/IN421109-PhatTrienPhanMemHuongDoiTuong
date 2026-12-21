# User Stories — EduHub

## Sinh viên

### US-01 · Tham gia câu lạc bộ
Là sinh viên, tôi muốn gửi thông tin cá nhân để tham gia một câu lạc bộ, để giao lưu và học hỏi cùng các thành viên khác.
- Tiêu chí 1: Given sinh viên có họ tên, email hợp lệ và mã số sinh viên chưa có trong CLB, When tham gia CLB, Then sinh viên được thêm vào danh sách thành viên.
- Tiêu chí 2: Given sinh viên đã có trong danh sách CLB, When thêm lại lần nữa, Then hệ thống từ chối và không tạo bản ghi trùng lặp.

### US-02 · Đăng ký tham dự sự kiện
Là sinh viên, tôi muốn đăng ký tham dự một sự kiện của CLB, để giữ chỗ trước khi sự kiện diễn ra.
- Tiêu chí 1: Given sự kiện vẫn còn sức chứa, When sinh viên đăng ký, Then hệ thống tạo phiếu đăng ký ở trạng thái `Pending`.
- Tiêu chí 2: Given số lượng đăng ký đã đạt sức chứa tối đa (`Capacity`), When sinh viên đăng ký, Then hệ thống không nhận thêm và thông báo hết chỗ.

### US-03 · Điểm danh tại sự kiện
Là sinh viên, tôi muốn check-in khi có mặt tại sự kiện, để được ghi nhận đã tham dự.
- Tiêu chí 1: Given phiếu đăng ký đang ở trạng thái `Confirmed`, When sinh viên check-in bằng `Manual` hoặc `QrCode`, Then hệ thống tạo bản ghi `CheckIn`.
- Tiêu chí 2: Given phiếu đăng ký ở trạng thái `Pending` hoặc `Cancelled`, When thực hiện check-in, Then hệ thống từ chối thao tác.

## Ban CLB

### US-04 · Tạo sự kiện mới
Là Ban CLB, tôi muốn tạo sự kiện gắn với câu lạc bộ của mình, để tổ chức hoạt động cho thành viên.
- Tiêu chí 1: Given `ClubId` hợp lệ, tiêu đề không trống và `Capacity > 0`, When tạo sự kiện, Then sự kiện được khởi tạo với đúng thông tin và liên kết đến CLB.
- Tiêu chí 2: Given tiêu đề bị để trống hoặc `Capacity <= 0`, When tạo sự kiện, Then hệ thống báo lỗi dữ liệu không hợp lệ.

### US-05 · Xem báo cáo tham dự sự kiện
Là Ban CLB, tôi muốn xem báo cáo tham dự của sự kiện, để nắm số lượng người đăng ký và có mặt thực tế.
- Tiêu chí 1: Given sự kiện đã có dữ liệu đăng ký và check-in, When xem báo cáo, Then hiển thị tổng số đăng ký trên sức chứa và tổng số lượt check-in.
- Tiêu chí 2: Given danh sách người đăng ký, When xuất báo cáo, Then thể hiện rõ tên từng thành viên và trạng thái đã hoặc chưa check-in.

## Admin

### US-06 · Quản lý trạng thái hoạt động thành viên
Là Admin, tôi muốn tạm ngừng hoạt động một thành viên khi cần, để đảm bảo danh sách hoạt động luôn chính xác mà không làm mất lịch sử.
- Tiêu chí 1: Given thành viên đang hoạt động, When Admin ngừng hoạt động thành viên đó, Then `IsActive()` trả về `false`.
- Tiêu chí 2: Given thành viên đã ngừng hoạt động, When tra cứu dữ liệu sự kiện cũ, Then các phiếu đăng ký trước đó vẫn được giữ nguyên.
