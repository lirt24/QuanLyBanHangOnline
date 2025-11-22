-- =============================================
-- Script: Kiểm tra và sửa vấn đề đăng nhập
-- =============================================

USE dbQUANLYBANHANG;
GO

PRINT '========================================';
PRINT 'KIỂM TRA TÀI KHOẢN HIỆN CÓ';
PRINT '========================================';

-- 1. Kiểm tra bảng PARTY
PRINT '';
PRINT '1. Tài khoản trong bảng PARTY:';
SELECT 
    PARTY_ID,
    USERNAME,
    PASSWORD,
    TYPE_OF_PARTY
FROM PARTY;

-- 2. Kiểm tra bảng tbKHANHHANG
PRINT '';
PRINT '2. Tài khoản trong bảng tbKHANHHANG:';
SELECT 
    MAKHACHHANG,
    TAIKHOAN,
    MATKHAU,
    HOTEN,
    EMAIL
FROM tbKHANHHANG;

-- 3. Kiểm tra stored procedure psGetTableLogin
PRINT '';
PRINT '3. Kiểm tra stored procedure psGetTableLogin:';
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'psGetTableLogin')
BEGIN
    PRINT '✓ Stored procedure psGetTableLogin TỒN TẠI';
    
    -- Xem định nghĩa
    EXEC sp_helptext 'psGetTableLogin';
END
ELSE
BEGIN
    PRINT '✗ Stored procedure psGetTableLogin KHÔNG TỒN TẠI - CẦN TẠO!';
    
    -- Tạo stored procedure
    EXEC('
    CREATE PROCEDURE psGetTableLogin
        @USERNAME NVARCHAR(50),
        @PASSWORD NVARCHAR(50)
    AS
    BEGIN
        SELECT 
            PARTY_ID,
            TYPE_OF_PARTY,
            USERNAME,
            PASSWORD
        FROM PARTY
        WHERE USERNAME = @USERNAME 
          AND PASSWORD = @PASSWORD;
    END
    ');
    
    PRINT '✓ Đã tạo stored procedure psGetTableLogin';
END

PRINT '';
PRINT '========================================';
PRINT 'TẠO TÀI KHOẢN MẪU';
PRINT '========================================';

-- 4. Tạo tài khoản admin trong PARTY nếu chưa có
IF NOT EXISTS (SELECT * FROM PARTY WHERE USERNAME = 'admin')
BEGIN
    -- Tạo PERSON trước
    DECLARE @PersonId DECIMAL(18,0);
    
    INSERT INTO PERSON (CURRENT_FIRST_NAME, CURRENT_LAST_NAME, CURRENT_EMAIL)
    VALUES (N'Admin', N'System', 'admin@example.com');
    
    SET @PersonId = SCOPE_IDENTITY();
    
    -- Tạo PARTY
    INSERT INTO PARTY (PARTY_ID, TYPE_OF_PARTY, USERNAME, PASSWORD)
    VALUES (@PersonId, 'PERSON', 'admin', '123456');
    
    -- Tạo hoặc lấy GROUP_USER với tên Admin
    DECLARE @AdminGroupId DECIMAL(18,0);
    
    IF NOT EXISTS (SELECT * FROM GROUP_USER WHERE GROUP_NAME = 'Admin')
    BEGIN
        INSERT INTO GROUP_USER (GROUP_NAME, DESCRIPTION)
        VALUES ('Admin', 'Administrator Group');
        SET @AdminGroupId = SCOPE_IDENTITY();
    END
    ELSE
    BEGIN
        SELECT @AdminGroupId = GROUP_ID FROM GROUP_USER WHERE GROUP_NAME = 'Admin';
    END
    
    -- Gán user vào group Admin
    IF NOT EXISTS (SELECT * FROM GROUP_USER_RELATIONSHIP WHERE ID_USER = @PersonId)
    BEGIN
        INSERT INTO GROUP_USER_RELATIONSHIP (ID_USER, ID_GROUP)
        VALUES (@PersonId, @AdminGroupId);
    END
    
    PRINT '✓ Đã tạo tài khoản admin trong bảng PARTY';
    PRINT '  Username: admin';
    PRINT '  Password: 123456';
    PRINT '  Role: Admin';
END
ELSE
BEGIN
    PRINT '✓ Tài khoản admin đã tồn tại trong PARTY';
    SELECT USERNAME, PASSWORD FROM PARTY WHERE USERNAME = 'admin';
    
    -- Kiểm tra và cập nhật role nếu cần
    DECLARE @ExistingPersonId DECIMAL(18,0);
    DECLARE @ExistingAdminGroupId DECIMAL(18,0);
    
    SELECT @ExistingPersonId = PARTY_ID FROM PARTY WHERE USERNAME = 'admin';
    
    IF NOT EXISTS (SELECT * FROM GROUP_USER WHERE GROUP_NAME = 'Admin')
    BEGIN
        INSERT INTO GROUP_USER (GROUP_NAME, DESCRIPTION)
        VALUES ('Admin', 'Administrator Group');
        SET @ExistingAdminGroupId = SCOPE_IDENTITY();
    END
    ELSE
    BEGIN
        SELECT @ExistingAdminGroupId = GROUP_ID FROM GROUP_USER WHERE GROUP_NAME = 'Admin';
    END
    
    IF NOT EXISTS (SELECT * FROM GROUP_USER_RELATIONSHIP WHERE ID_USER = @ExistingPersonId AND ID_GROUP = @ExistingAdminGroupId)
    BEGIN
        INSERT INTO GROUP_USER_RELATIONSHIP (ID_USER, ID_GROUP)
        VALUES (@ExistingPersonId, @ExistingAdminGroupId);
        PRINT '✓ Đã cập nhật role Admin cho tài khoản';
    END
END

-- 5. Tạo tài khoản admin trong tbKHANHHANG nếu chưa có
IF NOT EXISTS (SELECT * FROM tbKHANHHANG WHERE TAIKHOAN = 'admin')
BEGIN
    INSERT INTO tbKHANHHANG (TAIKHOAN, MATKHAU, HOTEN, EMAIL, GIOITINH, DIACHI)
    VALUES ('admin', '123456', N'Administrator', 'admin@example.com', N'Nam', N'Admin Address');
    
    PRINT '';
    PRINT '✓ Đã tạo tài khoản admin trong bảng tbKHANHHANG';
    PRINT '  Username: admin';
    PRINT '  Password: 123456';
END
ELSE
BEGIN
    PRINT '';
    PRINT '✓ Tài khoản admin đã tồn tại trong tbKHANHHANG';
    SELECT TAIKHOAN, MATKHAU FROM tbKHANHHANG WHERE TAIKHOAN = 'admin';
END

-- 6. Tạo thêm tài khoản test
IF NOT EXISTS (SELECT * FROM tbKHANHHANG WHERE TAIKHOAN = 'user1')
BEGIN
    INSERT INTO tbKHANHHANG (TAIKHOAN, MATKHAU, HOTEN, EMAIL, GIOITINH, DIACHI)
    VALUES ('user1', '123456', N'Nguyễn Văn A', 'user1@example.com', N'Nam', N'Hà Nội');
    
    PRINT '';
    PRINT '✓ Đã tạo tài khoản user1';
    PRINT '  Username: user1';
    PRINT '  Password: 123456';
END

PRINT '';
PRINT '========================================';
PRINT 'KIỂM TRA KẾT QUẢ';
PRINT '========================================';

-- Test stored procedure
PRINT '';
PRINT 'Test đăng nhập với admin/123456:';
EXEC psGetTableLogin @USERNAME = 'admin', @PASSWORD = '123456';

PRINT '';
PRINT '========================================';
PRINT 'HOÀN TẤT!';
PRINT '========================================';
PRINT '';
PRINT 'Bây giờ bạn có thể đăng nhập với:';
PRINT '  - Username: admin';
PRINT '  - Password: 123456';
PRINT '';
PRINT 'Áp dụng cho:';
PRINT '  ✓ API (QLBH_OnlineAPI)';
PRINT '  ✓ WebForm (QUANLYBANHANG_ONLINE)';
PRINT '  ✓ MVC (QUANLYBANHANG_ONLINE_MVC)';
