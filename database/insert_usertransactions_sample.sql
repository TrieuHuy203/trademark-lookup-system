-- Script tạo dữ liệu mẫu cho bảng UserTransactions
-- Tạo khoảng 500-1000 giao dịch trong 12 tháng gần đây

DECLARE @StartDate DATETIME = DATEADD(MONTH, -12, GETDATE())
DECLARE @EndDate DATETIME = GETDATE()
DECLARE @CurrentDate DATETIME = @StartDate
DECLARE @Counter BIGINT = (SELECT ISNULL(MAX(ID), 0) + 1 FROM UserTransactions)
DECLARE @StartCounter BIGINT = @Counter
DECLARE @UserIDs TABLE (UserID INT)
DECLARE @TransactionTypes TABLE (Type TINYINT, Description VARCHAR(50))

-- Danh sách UserID mẫu (giả sử có 50 user)
INSERT INTO @UserIDs 
SELECT TOP 50 Id FROM UserIPSs ORDER BY Id

-- Các loại giao dịch
INSERT INTO @TransactionTypes VALUES 
(1, 'Nap tien'),
(2, 'Thanh toan goi dich vu'),
(3, 'Hoan tien'),
(4, 'Thuong')

-- Tạo dữ liệu cho mỗi tháng
WHILE @CurrentDate <= @EndDate
BEGIN
    -- Số giao dịch mỗi tháng từ 40-80
    DECLARE @MonthlyTransactionCount INT = CAST((RAND() * 40 + 40) AS INT)
    DECLARE @i INT = 0
    
    WHILE @i < @MonthlyTransactionCount
    BEGIN
        DECLARE @RandomDay INT = CAST((RAND() * 28 + 1) AS INT) -- 1-28 để tránh lỗi tháng 2
        DECLARE @RandomHour INT = CAST((RAND() * 24) AS INT)
        DECLARE @RandomMinute INT = CAST((RAND() * 60) AS INT)
        DECLARE @TransactionTime DATETIME = DATEADD(MINUTE, @RandomMinute, DATEADD(HOUR, @RandomHour, DATEADD(DAY, @RandomDay - 1, @CurrentDate)))
        
        -- Chọn UserID ngẫu nhiên
        DECLARE @SelectedUserID INT = (SELECT TOP 1 UserID FROM @UserIDs ORDER BY NEWID())
        
        -- Chọn loại giao dịch ngẫu nhiên
        DECLARE @TransactionType TINYINT = (SELECT TOP 1 Type FROM @TransactionTypes ORDER BY NEWID())
        
        -- Tạo số tiền giao dịch ngẫu nhiên (từ 50,000 đến 5,000,000 VNĐ)
        DECLARE @Amount DECIMAL(18, 2) = CAST((RAND() * 4950000 + 50000) AS DECIMAL(18, 2))
        
        -- Nếu là hoàn tiền hoặc thanh toán, số tiền âm
        IF @TransactionType IN (2, 3)
        BEGIN
            SET @Amount = @Amount * -1
        END
        
        -- Tạo số dư trước và sau (giả lập)
        DECLARE @AmountBefore DECIMAL(18, 2) = CAST((RAND() * 10000000 + 1000000) AS DECIMAL(18, 2))
        DECLARE @AmountAfter DECIMAL(18, 2) = @AmountBefore + @Amount
        
        INSERT INTO UserTransactions (
            ID,
            UserID,
            TimeCreated,
            Amount,
            AmountBefore,
            AmountAfter,
            Type,
            RefID,
            ExtraData
        )
        VALUES (
            @Counter,
            @SelectedUserID,
            @TransactionTime,
            @Amount,
            @AmountBefore,
            @AmountAfter,
            @TransactionType,
            CAST((RAND() * 100000 + 1) AS BIGINT), -- RefID ngẫu nhiên
            NULL
        )
        
        SET @Counter = @Counter + 1
        SET @i = @i + 1
    END
    
    SET @CurrentDate = DATEADD(MONTH, 1, @CurrentDate)
END

DECLARE @TotalRecords INT = @Counter - @StartCounter
PRINT 'Đã tạo ' + CAST(@TotalRecords AS VARCHAR(10)) + ' bản ghi mẫu cho UserTransactions'
GO
