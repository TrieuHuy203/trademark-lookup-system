-- Add soft-delete columns to VoucherCodes table
-- Adjust schema name if your table is under a different schema (e.g. change [dbo] accordingly)

ALTER TABLE [dbo].[VoucherCodes]
ADD IsDeleted bit NOT NULL CONSTRAINT DF_VoucherCodes_IsDeleted DEFAULT(0);

ALTER TABLE [dbo].[VoucherCodes]
ADD TimeDeleted datetime NULL;

-- Optionally: create an index if you will filter by IsDeleted frequently
-- CREATE INDEX IX_VoucherCodes_IsDeleted ON [dbo].[VoucherCodes](IsDeleted);
