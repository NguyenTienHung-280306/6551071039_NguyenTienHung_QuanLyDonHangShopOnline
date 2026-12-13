# Quản lý đơn hàng Shop Online

| Thông tin | Chi tiết |
|---|---|
| **Tên ứng dụng** | Quản lý đơn hàng Shop Online (`QuanLyDonHangShopOnline`) |
| **Họ tên** | Nguyễn Tiến Hưng |
| **MSSV** | 6551071039 |
| **Loại ứng dụng** | Windows Forms (C#, .NET) |

## Mô tả

Ứng dụng desktop hỗ trợ chủ shop online quản lý sản phẩm và đơn hàng. Người dùng có thể quản lý danh sách sản phẩm, tạo đơn hàng cho khách, theo dõi và cập nhật trạng thái đơn hàng, đồng thời xem nhanh số liệu thống kê trên màn hình chính.

Ứng dụng được thiết kế vừa sức cho 3 buổi thực hành, gồm 4 màn hình và 4 chức năng chính.

## Danh sách màn hình

| Form | Mô tả |
|---|---|
| `Form1` | Màn hình chính: menu điều hướng, thống kê nhanh, đơn hàng gần đây |
| `frmSanPham` | Quản lý sản phẩm |
| `frmTaoDon` | Tạo đơn hàng mới |
| `frmDonHang` | Quản lý đơn hàng |

## Danh sách chức năng dự kiến

### 1. Quản lý sản phẩm
- Thêm, sửa, xóa sản phẩm
- Tìm kiếm theo tên hoặc danh mục
- Quản lý đơn giá và số lượng tồn kho

### 2. Tạo đơn hàng
- Nhập thông tin khách hàng (họ tên, số điện thoại, địa chỉ)
- Chọn sản phẩm và số lượng, thêm vào giỏ hàng
- Tự động tính tổng tiền
- Kiểm tra tồn kho, tự trừ tồn kho khi lưu đơn

### 3. Quản lý đơn hàng
- Xem danh sách và chi tiết từng đơn hàng
- Tìm kiếm theo mã đơn, tên khách hoặc số điện thoại
- Lọc theo trạng thái: *Chờ xác nhận, Đang giao, Hoàn thành, Đã hủy*
- Cập nhật trạng thái đơn (hủy đơn sẽ hoàn lại tồn kho)
- Xóa đơn hàng đã hủy

### 4. Thống kê
- Tổng số sản phẩm và tổng số đơn hàng
- Số đơn đang chờ xác nhận
- Doanh thu từ các đơn đã hoàn thành
- Danh sách 5 đơn hàng gần nhất

## Kế hoạch thực hiện

| Buổi | Nội dung |
|---|---|
| Buổi 1 | Xây dựng mô hình dữ liệu, màn hình chính, form quản lý sản phẩm |
| Buổi 2 | Form tạo đơn hàng, form quản lý đơn hàng |
| Buổi 3 | Kết nối cơ sở dữ liệu, kiểm thử, hoàn thiện giao diện |

## Công nghệ sử dụng

- Ngôn ngữ: C#
- Nền tảng: .NET, Windows Forms
- Công cụ: Visual Studio
- Lưu trữ dữ liệu: dữ liệu tạm trong bộ nhớ (giai đoạn đầu), dự kiến chuyển sang cơ sở dữ liệu ở buổi 3

## Cấu trúc mã nguồn

```
QuanLyDonHangShopOnline/
├── Models.cs            # Lớp SanPham, ChiTietDon, DonHang
├── DataStore.cs         # Kho dữ liệu (tạm thời trong bộ nhớ)
├── UI.cs                # Hàm tiện ích định dạng bảng
├── Form1.cs             # Màn hình chính
├── frmSanPham.cs        # Quản lý sản phẩm
├── frmTaoDon.cs         # Tạo đơn hàng
├── frmDonHang.cs        # Quản lý đơn hàng
└── Program.cs
```

## Hướng dẫn chạy

1. Mở file `QuanLyDonHangShopOnline.sln` bằng Visual Studio.
2. Chọn **Build → Rebuild Solution**.
3. Nhấn **F5** để chạy ứng dụng.
