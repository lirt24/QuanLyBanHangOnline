-- =============================================
-- Script: Tạo tài khoản test để phân quyền
-- =============================================

USE dbQUANLYBANHANG;
GO

PRINT '========================================';
PRINT 'TẠO TÀI KHOẢN TEST';
PRINT '========================================';

-- 1. Tạo tài khoản ADMIN trong PARTY
IF NOT EXISTS (SELECT * FROM PARTY WHERE USERNAME = 'admin')
BEGIN
    DECLARE @AdminPersonId DECIMAL(18,0);
    
    INSERT INTO PERSON (CURRENT_FIRST_NAME, CURRENT_LAST_NAME, CURRENT_EMAIL)
    VALUES (N'Admin', N'System', 'admin@example.com');
    
    SET @AdminPersonId = SCOPE_IDENTITY();
    
    INSERT INTO PARTY (PARTY_ID, TYPE_OF_PARTY, USERNAME, PASSWORD)
    VALUES (@AdminPersonId, 'PERSON', 'admin', '123456');
    
    -- Tạo group Admin nếu chưa có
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
    
    -- Gán admin vào group Admin
    INSERT INTO GROUP_USER_RELATIONSHIP (ID_USER, ID_GROUP)
    VALUES (@AdminPersonId, @AdminGroupId);
    
    PRINT '✓ Đã tạo tài khoản ADMIN';
    PRINT '  Username: admin';
    PRINT '  Password: 123456';
    PRINT '  Role: Admin';
END
ELSE
BEGIN
    PRINT '✓ Tài khoản admin đã tồn tại';
END

PRINT '';

-- 2. Tạo tài khoản USER trong tbKHANHHANG
IF NOT EXISTS (SELECT * FROM tbKHANHHANG WHERE TAIKHOAN = 'user1')
BEGIN
    INSERT INTO tbKHANHHANG (TAIKHOAN, MATKHAU, HOTEN, EMAIL, GIOITINH, DIACHI)
    VALUES ('user1', '123456', N'Nguyễn Văn A', 'user1@example.com', N'Nam', N'Hà Nội');
    
    PRINT '✓ Đã tạo tài khoản USER1';
    PRINT '  Username: user1';
    PRINT '  Password: 123456';
    PRINT '  Role: Customer';
END
ELSE
BEGIN
    PRINT '✓ Tài khoản user1 đã tồn tại';
END

PRINT '';

IF NOT EXISTS (SELECT * FROM tbKHANHHANG WHERE TAIKHOAN = 'user2')
BEGIN
    INSERT INTO tbKHANHHANG (TAIKHOAN, MATKHAU, HOTEN, EMAIL, GIOITINH, DIACHI)
    VALUES ('user2', '123456', N'Trần Thị B', 'user2@example.com', N'Nữ', N'Hồ Chí Minh');
    
    PRINT '✓ Đã tạo tài khoản USER2';
    PRINT '  Username: user2';
    PRINT '  Password: 123456';
    PRINT '  Role: Customer';
END
ELSE
BEGIN
    PRINT '✓ Tài khoản user2 đã tồn tại';
END

PRINT '';
PRINT '========================================';
PRINT 'KIỂM TRA KẾT QUẢ';
PRINT '========================================';

PRINT '';
PRINT '1. Tài khoản ADMIN:';
SELECT 
    p.USERNAME,
    p.PASSWORD,
    g.GROUP_NAME as ROLE
FROM PARTY p
LEFT JOIN GROUP_USER_RELATIONSHIP r ON p.PARTY_ID = r.ID_USER
LEFT JOIN GROUP_USER g ON r.ID_GROUP = g.GROUP_ID
WHERE p.USERNAME = 'admin';

PRINT '';
PRINT '2. Tài khoản CUSTOMER:';
SELECT 
    TAIKHOAN as USERNAME,
    MATKHAU as PASSWORD,
    HOTEN as FULLNAME,
    'Customer' as ROLE
FROM tbKHANHHANG
WHERE TAIKHOAN IN ('user1', 'user2');

PRINT '';
PRINT '========================================';
PRINT 'HƯỚNG DẪN SỬ DỤNG';
PRINT '========================================';
PRINT '';
PRINT 'ADMIN (Vào Admin Dashboard):';
PRINT '  URL: https://localhost:7007/admin/';
PRINT '  Username: admin';
PRINT '  Password: 123456';
PRINT '';
PRINT 'USER (Vào WebForm mua hàng):';
PRINT '  URL: WebForm (pageLOGIN.aspx)';
PRINT '  Username: user1 hoặc user2';
PRINT '  Password: 123456';
PRINT '';
PRINT 'PHÂN QUYỀN:';
PRINT '  ✓ Admin → Admin Dashboard (Quản trị)';
PRINT '  ✓ User → WebForm (Mua hàng)';
PRINT '  ✗ User KHÔNG được vào Admin Dashboard';
