-- ============================================
-- CHECK LOGIN LOGS DATA
-- ============================================

-- 1. Kiểm tra số lượng LoginLogs
SELECT COUNT(*) AS TotalLoginLogs FROM LoginLogs;

-- 2. Xem 20 bản ghi đăng nhập gần nhất
SELECT TOP 20
    ID,
    UserIpid,
    TimeCreated,
    Ip,
    Source,
    UserAgent,
    DeviceType,
    BrowserUniqueId,
    Ipcountry
FROM LoginLogs
ORDER BY TimeCreated DESC;

-- 3. Thống kê đăng nhập theo user
SELECT 
    UserIpid,
    COUNT(*) AS LoginCount,
    MAX(TimeCreated) AS LastLogin,
    MIN(TimeCreated) AS FirstLogin
FROM LoginLogs
GROUP BY UserIpid
ORDER BY LoginCount DESC;

-- 4. Thống kê đăng nhập theo IP
SELECT 
    Ip,
    COUNT(*) AS LoginCount,
    MAX(TimeCreated) AS LastLogin,
    MIN(TimeCreated) AS FirstLogin
FROM LoginLogs
GROUP BY Ip
ORDER BY LoginCount DESC;

-- 5. Kiểm tra đăng nhập hôm nay
SELECT TOP 20
    ID,
    UserIpid,
    TimeCreated,
    Ip,
    UserAgent
FROM LoginLogs
WHERE CAST(TimeCreated AS DATE) = CAST(GETUTCDATE() AS DATE)
ORDER BY TimeCreated DESC;

-- 6. Kiểm tra đăng nhập của user cụ thể (thay 1 bằng user ID)
SELECT TOP 10
    ID,
    TimeCreated,
    Ip,
    UserAgent,
    DeviceType,
    BrowserUniqueId
FROM LoginLogs
WHERE UserIpid = 1
ORDER BY TimeCreated DESC;

-- 7. Kiểm tra lỗi - xem có NULL values không
SELECT 
    'ID' AS Column_Name, COUNT(CASE WHEN ID IS NULL THEN 1 END) AS NULL_Count FROM LoginLogs
UNION ALL
SELECT 'UserIpid', COUNT(CASE WHEN UserIpid IS NULL THEN 1 END) FROM LoginLogs
UNION ALL
SELECT 'TimeCreated', COUNT(CASE WHEN TimeCreated IS NULL THEN 1 END) FROM LoginLogs
UNION ALL
SELECT 'Ip', COUNT(CASE WHEN Ip IS NULL THEN 1 END) FROM LoginLogs
UNION ALL
SELECT 'UserAgent', COUNT(CASE WHEN UserAgent IS NULL THEN 1 END) FROM LoginLogs;
