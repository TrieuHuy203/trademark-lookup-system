-- Script tạo dữ liệu mẫu cho bảng TrademarkSearchLogs
-- Tạo khoảng 3000-5000 bản ghi trong 60 ngày gần đây

DECLARE @StartDate DATETIME = DATEADD(DAY, -60, GETDATE())
DECLARE @EndDate DATETIME = GETDATE()
DECLARE @CurrentDate DATETIME = @StartDate
DECLARE @Counter BIGINT = (SELECT ISNULL(MAX(ID), 0) + 1 FROM TrademarkSearchLogs)
DECLARE @StartCounter BIGINT = @Counter
DECLARE @SearchQueries TABLE (Query NVARCHAR(200))
DECLARE @IPs TABLE (IP VARCHAR(50))
DECLARE @UserAgents TABLE (Agent NVARCHAR(500))

-- Danh sách từ khóa tìm kiếm mẫu
INSERT INTO @SearchQueries VALUES 
(N'Coca Cola'), (N'Vinamilk'), (N'Pepsi'), (N'Nike'), (N'Adidas'),
(N'Samsung'), (N'Apple'), (N'Trung Nguyen'), (N'Highlands Coffee'), (N'Vinfast'),
(N'Biti''s'), (N'Kinh Do'), (N'Acecook'), (N'Milo'), (N'Omo'),
(N'P&G'), (N'Unilever'), (N'Nestlé'), (N'Grab'), (N'Shopee'),
(N'Lazada'), (N'Tiki'), (N'Viettel'), (N'Mobifone'), (N'Vinaphone'),
(N'VPBank'), (N'Vietcombank'), (N'Techcombank'), (N'MB Bank'), (N'ACB')

-- Danh sách IP mẫu
INSERT INTO @IPs VALUES 
('14.231.168.12'), ('171.224.180.45'), ('113.161.92.78'), ('14.177.234.56'), ('118.69.134.89'),
('171.244.55.123'), ('14.232.171.90'), ('113.185.44.67'), ('171.253.98.34'), ('14.169.78.123'),
('42.112.33.45'), ('125.235.10.88'), ('171.240.167.234'), ('14.186.45.90'), ('113.172.199.12')

-- Danh sách User Agent mẫu
INSERT INTO @UserAgents VALUES 
(N'Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Safari/537.36'),
(N'Mozilla/5.0 (Macintosh; Intel Mac OS X 10_15_7) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Safari/537.36'),
(N'Mozilla/5.0 (Windows NT 10.0; Win64; x64; rv:121.0) Gecko/20100101 Firefox/121.0'),
(N'Mozilla/5.0 (iPhone; CPU iPhone OS 17_1 like Mac OS X) AppleWebKit/605.1.15 (KHTML, like Gecko) Version/17.1 Mobile/15E148 Safari/604.1'),
(N'Mozilla/5.0 (Linux; Android 13; SM-S918B) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Mobile Safari/537.36'),
(N'Mozilla/5.0 (iPad; CPU OS 17_1 like Mac OS X) AppleWebKit/605.1.15 (KHTML, like Gecko) Version/17.1 Mobile/15E148 Safari/604.1'),
(N'Mozilla/5.0 (X11; Linux x86_64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Safari/537.36')

-- Tạo dữ liệu cho mỗi ngày
WHILE @CurrentDate <= @EndDate
BEGIN
    DECLARE @DailySearchCount INT = CAST((RAND() * 70 + 30) AS INT) -- Từ 30-100 tìm kiếm/ngày
    DECLARE @i INT = 0
    
    WHILE @i < @DailySearchCount
    BEGIN
        DECLARE @RandomHour INT = CAST((RAND() * 24) AS INT)
        DECLARE @RandomMinute INT = CAST((RAND() * 60) AS INT)
        DECLARE @RandomSecond INT = CAST((RAND() * 60) AS INT)
        DECLARE @SearchTime DATETIME = DATEADD(SECOND, @RandomSecond, DATEADD(MINUTE, @RandomMinute, DATEADD(HOUR, @RandomHour, @CurrentDate)))
        
        INSERT INTO TrademarkSearchLogs (
            ID, 
            SearchQuery, 
            IP, 
            UserAgent, 
            TimeCreated, 
            MillisecondsResult, 
            SearchResultCount, 
            LuceneDuration, 
            UserIPSID, 
            BrowserUniqueID, 
            LuceneResultCount, 
            IPCountry
        )
        SELECT 
            @Counter,
            (SELECT TOP 1 Query FROM @SearchQueries ORDER BY NEWID()),
            (SELECT TOP 1 IP FROM @IPs ORDER BY NEWID()),
            (SELECT TOP 1 Agent FROM @UserAgents ORDER BY NEWID()),
            @SearchTime,
            CAST((RAND() * 500 + 50) AS BIGINT), -- 50-550ms
            CAST((RAND() * 100 + 1) AS INT), -- 1-101 kết quả
            CAST((RAND() * 300 + 20) AS INT), -- 20-320ms
            NULL, -- UserIPSID
            REPLACE(CAST(NEWID() AS VARCHAR(50)), '-', ''), -- BrowserUniqueID
            CAST((RAND() * 100 + 1) AS INT), -- 1-101 kết quả Lucene
            'VN' -- IPCountry
        
        SET @Counter = @Counter + 1
        SET @i = @i + 1
    END
    
    SET @CurrentDate = DATEADD(DAY, 1, @CurrentDate)
END

DECLARE @TotalRecords INT = @Counter - @StartCounter
PRINT 'Đã tạo ' + CAST(@TotalRecords AS VARCHAR(10)) + ' bản ghi mẫu cho TrademarkSearchLogs'
GO
