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
