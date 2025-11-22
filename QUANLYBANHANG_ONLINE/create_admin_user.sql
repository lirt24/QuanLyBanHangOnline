
-- =============================================
-- CHẠY SCRIPT NÀY NGAY ĐỂ TẠO USER TEST
-- =============================================

USE dbQUANLYBANHANG;
GO

PRINT '========================================';
PRINT 'TẠO TÀI KHOẢN USER1 VÀ USER2';
PRINT '========================================';

-- Xóa nếu đã tồn tại (để test lại)
DELETE FROM tbKHANHHANG WHERE TAIKHOAN IN ('user1', 'user2');
PRINT 'Đã xóa user cũ (nếu có)';

-- Tạo user1
INSERT INTO tbKHANHHANG (TAIKHOAN, MATKHAU, HOTEN, EMAIL, GIOITINH, DIACHI)
VALUES ('user1', '123456', N'Nguyễn Văn A', 'user1@example.com', N'Nam', N'Hà Nội');
PRINT '✓ Đã tạo user1 / 123456';

-- Tạo user2
INSERT INTO tbKHANHHANG (TAIKHOAN, MATKHAU, HOTEN, EMAIL, GIOITINH, DIACHI)
VALUES ('user2', '123456', N'Trần Thị B', 'user2@example.com', N'Nữ', N'Hồ Chí Minh');
PRINT '✓ Đã tạo user2 / 123456';

PRINT '';
PRINT '========================================';
PRINT 'KIỂM TRA KẾT QUẢ';
PRINT '========================================';

SELECT 
    MAKHACHHANG as [ID],
    TAIKHOAN as [Username],
    MATKHAU as [Password],
    HOTEN as [Họ tên],
    EMAIL as [Email],
    GIOITINH as [Giới tính]
FROM tbKHANHHANG
WHERE TAIKHOAN IN ('user1', 'user2');

PRINT '';
PRINT '========================================';
PRINT 'SẴN SÀNG TEST!';
PRINT '========================================';
PRINT 'Login Customer:';
PRINT '  URL: https://localhost:7xxx/login.html';
PRINT '  user1 / 123456';
PRINT '  user2 / 123456';
PRINT '';
PRINT 'Login Admin:';
PRINT '  URL: https://localhost:7xxx/admin/login.html';
PRINT '  admin / 123456';


-- =============================================
-- Script nhanh: Tạo admin trong 1 bước
-- =============================================

USE dbQUANLYBANHANG;
GO

-- Xóa admin cũ nếu có (để tạo lại từ đầu)
DELETE FROM GROUP_USER_RELATIONSHIP_USER WHERE PARTY_ID IN (SELECT PARTY_ID FROM PARTY WHERE USERNAME = 'admin');
DELETE FROM PARTY WHERE USERNAME = 'admin';
DELETE FROM PERSON WHERE CURRENT_EMAIL = 'admin@qlbh.com';
GO

-- Tạo mới admin
DECLARE @AdminId DECIMAL(20,0) = 10000; -- ID cố định cho admin

-- 1. Tạo PERSON
INSERT INTO PERSON (PARTY_ID, CURRENT_FIRST_NAME, CURRENT_LAST_NAME, CURRENT_EMAIL, CURRENT_PHONE_NUMBER)
VALUES (@AdminId, N'Admin', N'System', 'admin@qlbh.com', '0123456789');

-- 2. Tạo PARTY
INSERT INTO PARTY (PARTY_ID, USERNAME, PASSWORD)
VALUES (@AdminId, 'admin', 'admin123');

-- 3. Tạo GROUP_USER nếu chưa có
IF NOT EXISTS (SELECT 1 FROM GROUP_USER WHERE GROUP_NAME = 'Admin')
BEGIN
    INSERT INTO GROUP_USER (ID_GROUP, GROUP_NAME, DESCRIPTION)
    VALUES (1, 'Admin', N'Nhóm quản trị viên');
END

-- 4. Gán vào group Admin
INSERT INTO GROUP_USER_RELATIONSHIP_USER (PARTY_ID, ID_GROUP)
VALUES (@AdminId, 1);

-- Kiểm tra kết quả
SELECT 
    p.USERNAME,
    p.PASSWORD,
    per.CURRENT_FIRST_NAME + ' ' + per.CURRENT_LAST_NAME AS FullName,
    g.GROUP_NAME AS Role
FROM PARTY p
JOIN PERSON per ON p.PARTY_ID = per.PARTY_ID
JOIN GROUP_USER_RELATIONSHIP_USER gur ON p.PARTY_ID = gur.PARTY_ID
JOIN GROUP_USER g ON gur.ID_GROUP = g.ID_GROUP
WHERE p.USERNAME = 'admin';

PRINT N'✅ Tạo admin thành công!';
PRINT N'Username: admin';
PRINT N'Password: admin123';
GO


-- =============================================
-- Script: Tạo tài khoản Admin trong bảng PARTY
-- Mục đích: Tạo tài khoản admin với đầy đủ quyền truy cập Admin API
-- =============================================

USE dbQUANLYBANHANG;
GO

-- Bước 1: Kiểm tra và tạo PERSON cho admin
DECLARE @PersonId DECIMAL(20,0);

-- Kiểm tra xem đã có person cho admin chưa
SELECT @PersonId = PARTY_ID 
FROM PERSON 
WHERE CURRENT_EMAIL = 'admin@qlbh.com';

IF @PersonId IS NULL
BEGIN
    -- Lấy PARTY_ID tiếp theo
    SELECT @PersonId = ISNULL(MAX(PARTY_ID), 0) + 1 FROM PARTY;
    
    -- Tạo PERSON mới
    INSERT INTO PERSON (PARTY_ID, CURRENT_FIRST_NAME, CURRENT_LAST_NAME, CURRENT_EMAIL, CURRENT_PHONE_NUMBER)
    VALUES (@PersonId, N'Admin', N'System', 'admin@qlbh.com', '0123456789');
    
    PRINT N'✅ Đã tạo PERSON với ID: ' + CAST(@PersonId AS NVARCHAR(20));
END
ELSE
BEGIN
    PRINT N'ℹ️ PERSON đã tồn tại với ID: ' + CAST(@PersonId AS NVARCHAR(20));
END

-- Bước 2: Tạo hoặc cập nhật PARTY cho admin
IF NOT EXISTS (SELECT 1 FROM PARTY WHERE USERNAME = 'admin')
BEGIN
    INSERT INTO PARTY (PARTY_ID, USERNAME, PASSWORD)
    VALUES (@PersonId, 'admin', 'admin123');
    
    PRINT N'✅ Đã tạo PARTY với username: admin, password: admin123';
END
ELSE
BEGIN
    -- Cập nhật password nếu đã tồn tại
    UPDATE PARTY 
    SET PASSWORD = 'admin123'
    WHERE USERNAME = 'admin';
    
    PRINT N'ℹ️ Đã cập nhật password cho tài khoản admin';
END

-- Bước 3: Tạo GROUP_USER nếu chưa có
DECLARE @GroupId INT;

-- Kiểm tra xem đã có group "Admin" chưa
SELECT @GroupId = ID_GROUP 
FROM GROUP_USER 
WHERE GROUP_NAME = 'Admin';

IF @GroupId IS NULL
BEGIN
    -- Lấy ID_GROUP tiếp theo
    SELECT @GroupId = ISNULL(MAX(ID_GROUP), 0) + 1 FROM GROUP_USER;
    
    -- Tạo group Admin
    INSERT INTO GROUP_USER (ID_GROUP, GROUP_NAME, DESCRIPTION)
    VALUES (@GroupId, 'Admin', N'Nhóm quản trị viên hệ thống');
    
    PRINT N'✅ Đã tạo GROUP_USER với ID: ' + CAST(@GroupId AS NVARCHAR(10));
END
ELSE
BEGIN
    PRINT N'ℹ️ GROUP_USER Admin đã tồn tại với ID: ' + CAST(@GroupId AS NVARCHAR(10));
END

-- Bước 4: Gán admin vào group Admin
IF NOT EXISTS (
    SELECT 1 
    FROM GROUP_USER_RELATIONSHIP_USER 
    WHERE PARTY_ID = @PersonId AND ID_GROUP = @GroupId
)
BEGIN
    INSERT INTO GROUP_USER_RELATIONSHIP_USER (PARTY_ID, ID_GROUP)
    VALUES (@PersonId, @GroupId);
    
    PRINT N'✅ Đã gán user admin vào group Admin';
END
ELSE
BEGIN
    PRINT N'ℹ️ User admin đã thuộc group Admin';
END

-- Bước 5: Kiểm tra kết quả
PRINT N'';
PRINT N'========================================';
PRINT N'📋 THÔNG TIN TÀI KHOẢN ADMIN';
PRINT N'========================================';

SELECT 
    p.PARTY_ID,
    p.USERNAME,
    p.PASSWORD,
    per.CURRENT_FIRST_NAME + ' ' + per.CURRENT_LAST_NAME AS FullName,
    per.CURRENT_EMAIL,
    g.GROUP_NAME AS Role
FROM PARTY p
LEFT JOIN PERSON per ON p.PARTY_ID = per.PARTY_ID
LEFT JOIN GROUP_USER_RELATIONSHIP_USER gur ON p.PARTY_ID = gur.PARTY_ID
LEFT JOIN GROUP_USER g ON gur.ID_GROUP = g.ID_GROUP
WHERE p.USERNAME = 'admin';

PRINT N'';
PRINT N'========================================';
PRINT N'✅ HOÀN TẤT!';
PRINT N'========================================';
PRINT N'Username: admin';
PRINT N'Password: admin123';
PRINT N'Role: Admin';
PRINT N'';
PRINT N'Bạn có thể đăng nhập tại:';
PRINT N'http://localhost:5000/admin/test-login.html';
PRINT N'========================================';
GO
