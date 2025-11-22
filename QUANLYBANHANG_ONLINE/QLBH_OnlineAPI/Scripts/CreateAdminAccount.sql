-- Script tạo tài khoản admin
USE dbQUANLYBANHANG;

-- Tạo tài khoản admin trong bảng PARTY (nếu bảng tồn tại)
IF EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'PARTY')
BEGIN
    -- Kiểm tra và tạo admin nếu chưa có
    IF NOT EXISTS (SELECT * FROM PARTY WHERE Username = 'admin')
    BEGIN
        INSERT INTO PARTY (Username, Password, PartyTypeId, StatusId, CreatedDate)
        VALUES ('admin', '123456', 1, 1, GETDATE());
        
        PRINT 'Đã tạo tài khoản admin trong bảng PARTY';
    END
    ELSE
    BEGIN
        PRINT 'Tài khoản admin đã tồn tại trong bảng PARTY';
    END
END

-- Tạo tài khoản admin trong bảng tbKHANHHANG
IF EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'tbKHANHHANG')
BEGIN
    -- Kiểm tra và tạo admin nếu chưa có
    IF NOT EXISTS (SELECT * FROM tbKHANHHANG WHERE Taikhoan = 'admin')
    BEGIN
        INSERT INTO tbKHANHHANG (Taikhoan, Matkhau, Hoten, Email, Gioitinh, Diachi)
        VALUES ('admin', '123456', 'Administrator', 'admin@example.com', 'Nam', 'Admin Address');
        
        PRINT 'Đã tạo tài khoản admin trong bảng tbKHANHHANG';
    END
    ELSE
    BEGIN
        PRINT 'Tài khoản admin đã tồn tại trong bảng tbKHANHHANG';
    END
END

-- Hiển thị thông tin tài khoản
SELECT 'PARTY' as TableName, Username, Password FROM PARTY WHERE Username = 'admin'
UNION ALL
SELECT 'tbKHANHHANG' as TableName, Taikhoan as Username, Matkhau as Password FROM tbKHANHHANG WHERE Taikhoan = 'admin';