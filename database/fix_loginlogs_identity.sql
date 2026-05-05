-- ============================================
-- Fix LoginLogs ID Column - Add IDENTITY
-- ============================================

USE [SHTT_COPY];  -- Thay bằng tên database của bạn

BEGIN TRANSACTION

BEGIN TRY
    -- Kiểm tra và xóa primary key nếu tồn tại
    IF OBJECT_ID('PK_LoginLogs', 'PK') IS NOT NULL
    BEGIN
        ALTER TABLE [LoginLogs] DROP CONSTRAINT [PK_LoginLogs];
    END

    -- Kiểm tra column ID có tồn tại không
    IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('[LoginLogs]') AND name = 'ID')
    BEGIN
        -- Nếu ID không phải IDENTITY, xóa và tạo lại
        DECLARE @IsIdentity BIT = 0;
        SELECT @IsIdentity = CASE WHEN COLUMNPROPERTY(OBJECT_ID('[LoginLogs]'), 'ID', 'IsIdentity') = 1 THEN 1 ELSE 0 END;
        
        IF @IsIdentity = 0
        BEGIN
            PRINT 'ID column is not IDENTITY. Fixing...';
            
            -- Xóa column ID
            ALTER TABLE [LoginLogs] DROP COLUMN [ID];
            
            -- Tạo lại ID với IDENTITY
            ALTER TABLE [LoginLogs]
            ADD [ID] BIGINT IDENTITY(1,1) NOT NULL;
        END
        ELSE
        BEGIN
            PRINT 'ID column already has IDENTITY. No changes needed.';
        END
    END
    ELSE
    BEGIN
        PRINT 'ID column does not exist. Creating...';
        ALTER TABLE [LoginLogs]
        ADD [ID] BIGINT IDENTITY(1,1) NOT NULL;
    END

    -- Tạo Primary Key
    ALTER TABLE [LoginLogs]
    ADD CONSTRAINT [PK_LoginLogs] PRIMARY KEY ([ID]);

    PRINT '✅ LoginLogs table fixed successfully!';
    COMMIT TRANSACTION;

END TRY
BEGIN CATCH
    PRINT '❌ Error occurred:';
    PRINT ERROR_MESSAGE();
    ROLLBACK TRANSACTION;
END CATCH
