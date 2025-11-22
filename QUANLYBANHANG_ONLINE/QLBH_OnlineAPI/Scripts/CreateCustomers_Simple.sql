-- =============================================
-- Script: Tạo tài khoản Customer đơn giản
-- =============================================

USE dbQUANLYBANHANG;
GO

PRINT '========================================';
PRINT 'TẠO TÀI KHOẢN CUSTOMER';
PRINT '========================================';

-- Xóa nếu đã tồn tại (để test lại)
DELETE FROM tbKHANHHANG WHERE TAIKHOAN IN ('user1', 'user2');

-- Tạo Customer 1
INSERT INTO tbKHANHHANG (TAIKHOAN, MATKHAU, HOTEN, EMAIL, GIOITINH, DIACHI)
VALUES ('user1', '123456', N'Nguyễn Văn A', 'user1@example.com', N'Nam', N'Hà Nội');

PRINT '✓ Đã tạo user1 / 123456';

-- Tạo Customer 2
INSERT INTO tbKHANHHANG (TAIKHOAN, MATKHAU, HOTEN, EMAIL, GIOITINH, DIACHI)
VALUES ('user2', '123456', N'Trần Thị B', 'user2@example.com', N'Nữ', N'Hồ Chí Minh');

PRINT '✓ Đã tạo user2 / 123456';

PRINT '';
PRINT '========================================';
PRINT 'KIỂM TRA KẾT QUẢ';
PRINT '========================================';

SELECT 
    MAKHACHHANG as ID,
    TAIKHOAN as USERNAME,
    MATKHAU as PASSWORD,
    HOTEN as FULLNAME,
    EMAIL,
    'Customer' as ROLE
FROM tbKHANHHANG
WHERE TAIKHOAN IN ('user1', 'user2');

PRINT '';
PRINT 'SẴN SÀNG TEST!';
PRINT 'Login: user1 / 123456';
PRINT 'Login: user2 / 123456';
