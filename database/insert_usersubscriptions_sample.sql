-- Tham khảo tên bảng liên quan
-- Bảng gói dịch vụ: Packages
-- Bảng giá gói: PackagePrices
-- Bảng voucher: VoucherCodes
-- Bảng đăng ký: UserSubscriptions
-- Bảng user: UserIPSs

-- Bảng tạm lưu giá gói
DECLARE @PackagePrices TABLE (
    PackageID INT,
    Price DECIMAL(19,2)
);

INSERT INTO @PackagePrices (PackageID, Price)
VALUES
    (1, 150000.00), -- Basic
    (2, 350000.00), -- Pro
    (3, 1500000.00), -- VIP
    (12, 232341.00); -- dfsafsdfâsaáaaâswssd

-- Bảng tạm voucher
DECLARE @Voucher TABLE (
    ID INT,
    Code NVARCHAR(50),
    Discount DECIMAL(19,2),
    StartDate DATETIME,
    EndDate DATETIME,
    PackageList NVARCHAR(200)
);

INSERT INTO @Voucher (ID, Code, Discount, StartDate, EndDate, PackageList)
VALUES
    (1, N'TICHLUY', 10.00, '2025-11-01', '2025-12-31', N'["Basic","Premium"]'),
    (3, N'HASUFHN95', 0.01, '2025-11-13', '2025-12-13', NULL),
    (4, N'XINCHAO', 12.00, '2025-11-13', '2025-12-13', NULL),
    (1009, N'DHGJSH', 57.00, '2025-11-26', '2025-12-26', NULL),
    (1010, N'FEFEF', 0.00, '2025-11-26', '2025-12-26', NULL),
    (1011, N'FDFDFDF', 0.00, '2025-11-26', '2025-12-26', NULL),
    (1012, N'KJHLIHLI', 0.01, '2025-11-26', '2025-12-26', NULL),
    (1014, N'FBJHDGFJD', 0.00, '2025-11-26', '2025-12-26', NULL),
    -- Dữ liệu tạm, không insert vào bảng thật
    (1016, N'FDGFHRGEssss', 0.00, '2025-11-26', '2025-12-26', NULL),
    (1017, N'bfghadgadg', 0.00, '2025-11-26', '2025-12-26', NULL),
    (1018, N'FHHHHDHD', 30.00, '2025-11-26', '2025-12-26', NULL),
    (1019, N'FEGRFEDA', 50.00, '2025-12-16', '2026-01-15', NULL);

-- Sinh dữ liệu UserSubscriptions
-- Lấy 10 UserID hợp lệ ngẫu nhiên từ bảng UserIPSs
DECLARE @UserTable TABLE (UserID INT);
INSERT INTO @UserTable (UserID)
SELECT TOP 10 ID FROM dbo.UserIPSs ORDER BY NEWID();

DECLARE @i INT = 1;
DECLARE @UserID INT;
WHILE @i <= 10
BEGIN
    SELECT @UserID = UserID FROM (
        SELECT UserID, ROW_NUMBER() OVER (ORDER BY UserID) AS rn FROM @UserTable
    ) t WHERE t.rn = @i;

    -- Random chọn 1 gói
    DECLARE @PackageID INT = (SELECT TOP 1 PackageID FROM @PackagePrices ORDER BY NEWID());
    DECLARE @Price DECIMAL(19,2) = (SELECT Price FROM @PackagePrices WHERE PackageID = @PackageID);

    -- Chọn voucher hợp lệ (nếu có)
    DECLARE @VoucherID INT = NULL;
    DECLARE @VoucherDiscount DECIMAL(19,2) = 0;
    DECLARE @VoucherCode NVARCHAR(50) = NULL;
    DECLARE @VoucherStart DATETIME = NULL;
    DECLARE @VoucherEnd DATETIME = NULL;

    -- Lấy voucher hợp lệ cho gói (ưu tiên voucher có PackageList chứa tên gói hoặc NULL)
    SELECT TOP 1 
        @VoucherID = ID, 
        @VoucherDiscount = Discount, 
        @VoucherStart = StartDate,
        @VoucherEnd = EndDate
    FROM @Voucher
    WHERE 
        (PackageList IS NULL OR PackageList LIKE '%' + 
            (CASE @PackageID 
                WHEN 1 THEN 'Basic'
                WHEN 2 THEN 'Pro'
                WHEN 3 THEN 'VIP'
                WHEN 12 THEN 'dfsafsdfâsaáaaâswssd'
            END) + '%')
        AND Discount > 0
    ORDER BY NEWID();

    -- Nếu không có voucher hợp lệ thì để NULL
    IF @VoucherID IS NULL
    BEGIN
        SET @VoucherDiscount = 0;
    END

    -- Tính toán các trường
    DECLARE @StartDate DATETIME = DATEADD(DAY, -(@i*2), GETDATE());
    DECLARE @EndDate DATETIME = DATEADD(DAY, 30, @StartDate);
    DECLARE @TimeCreated DATETIME = @StartDate;
    DECLARE @TotalAmountOriginal DECIMAL(19,4) = @Price;
    DECLARE @DiscountAmount DECIMAL(19,4) = @VoucherDiscount;
    DECLARE @TotalAmount DECIMAL(19,4) = @Price - @VoucherDiscount;
    IF @TotalAmount < 0 SET @TotalAmount = 0;

    INSERT INTO [dbo].[UserSubscriptions] (
        [GUID], [UserID], [Type], [PackageID], [StartDate], [EndDate], [TimeCreated], [Status], 
        [DiscountAmount], [TotalAmount], [TotalAmountOriginal], [VoucherCodeID], [VoucherDiscountAmount], [NumberOfSharedUsers]
    )
    VALUES (
        NEWID(), @UserID, 1, @PackageID, @StartDate, @EndDate, @TimeCreated, 1,
        @DiscountAmount, @TotalAmount, @TotalAmountOriginal, @VoucherID, @VoucherDiscount, 1
    );

    SET @i = @i + 1;
END
