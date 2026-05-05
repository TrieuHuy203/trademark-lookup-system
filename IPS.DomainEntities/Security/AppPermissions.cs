 // file Ds các trang chức năng 

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;

namespace IPS.DomainEntities.Security
{
    public enum AppPermission
    {
        // Quản lý User 
        [Description("User.View")] User_View,
        [Description("User.Create")] User_Create,
        [Description("User.Edit")] User_Edit,
        [Description("User.Delete")] User_Delete,

        // Quản lý Voucher 
        [Description("Voucher.View")] Voucher_View,
        [Description("Voucher.Create")] Voucher_Create,
        [Description("Voucher.Edit")] Voucher_Edit,
        [Description("Voucher.Delete")] Voucher_Delete,

        // Quản lý bảng giá dịch vụ 
        [Description("PriceConfig.View")] PriceConfig_View,
        [Description("PriceConfig.Create")] PriceConfig_Create,
        [Description("PriceConfig.Edit")] PriceConfig_Edit,
        [Description("PriceConfig.Delete")] PriceConfig_Delete,

        // Quản lý Bookmark 
        [Description("Bookmark.Manage")] Bookmark_Manage,

        // Quản lý log 
        [Description("Log.User.View")] Log_User_View,
        [Description("Log.Voucher.View")] Log_Voucher_View,
        [Description("Log.PriceConfig.View")] Log_PriceConfig_View,
        [Description("Log.Search.View")] Log_Search_View,
        [Description("Log.Permission.View")] Log_Permission_View,

        // Ghi chú về nhãn hiệu
        [Description("NhanHieuUserNote.View")] NhanHieuUserNote_View,
        // [Description("NhanHieuUserNote.Create")] NhanHieuUserNote_Create,
        // [Description("NhanHieuUserNote.Edit")] NhanHieuUserNote_Edit,
        // [Description("NhanHieuUserNote.Delete")] NhanHieuUserNote_Delete,

       // Đăng ký dịch vụ
        [Description("UserSubscription.View")] UserSubscription_View,
        // [Description("UserSubscription.Create")] UserSubscription_Create,
        // [Description("UserSubscription.Edit")] UserSubscription_Edit,
        // [Description("UserSubscription.Delete")] UserSubscription_Delete,

        // Subscription summary
        [Description("UserSubscriptionSummary.View")] UserSubscriptionSummary_View,
        // [Description("UserSubscriptionSummary.Export")] UserSubscriptionSummary_Export,


        // Giao dịch 
        [Description("UserTransaction.View")] UserTransaction_View,
        // [Description("UserTransaction.Export")] UserTransaction_Export,

        // Log tìm kiếm nhãn hiệu
        [Description("TrademarkSearchLog.View")] TrademarkSearchLog_View,

        // Danh sách Bookmark
        [Description("BookmarkList.View")] BookmarkList_View,
        // [Description("BookmarkList.Create")] BookmarkList_Create,
        // [Description("BookmarkList.Edit")] BookmarkList_Edit,
        // [Description("BookmarkList.Delete")] BookmarkList_Delete,

        // Bookmark nhãn hiệu
        [Description("NhanhieuBookmark.View")] NhanhieuBookmark_View,
        // [Description("NhanhieuBookmark.Create")] NhanhieuBookmark_Create,
        // [Description("NhanhieuBookmark.Edit")] NhanhieuBookmark_Edit,
        // [Description("NhanhieuBookmark.Delete")] NhanhieuBookmark_Delete,

        // Logs thay đổi
        // [Description("Log.Activity.View")] Log_Activity_View,


        // Trang chủ & Dashboard 
        [Description("AdminPage.Access")] AdminPage_Access,
        [Description("Dashboard.Access")] Dashboard_Access,

        // giới hạn tìm kiếm
        [Description("PackageSearchQuota.View")] PackageSearchQuota_View,
        [Description("PackageSearchQuota.Create")] PackageSearchQuota_Create,
        [Description("PackageSearchQuota.Edit")] PackageSearchQuota_Edit,
        [Description("PackageSearchQuota.Delete")] PackageSearchQuota_Delete,



    }

    public static class AppPermissionExtensions
    {
        public static string GetName(this AppPermission p)
        {
            var fi = p.GetType().GetField(p.ToString());
            var attr = fi.GetCustomAttribute<DescriptionAttribute>();
            return attr?.Description ?? p.ToString();
        }

        public static IEnumerable<string> GetAllNames()
        {
            return Enum.GetValues(typeof(AppPermission))
                       .Cast<AppPermission>()
                       .Select(x => x.GetName());
        }
    }
}





/*
code sql chèn các permission vào bảng Permissions quyền cmt ở trên
BEGIN TRAN;

IF NOT EXISTS (SELECT 1 FROM dbo.Permissions WHERE Name = 'NhanHieuUserNote.View')
BEGIN
  INSERT INTO dbo.Permissions (Name, DisplayName, Description, IsActive, CreatedAt)
  VALUES ('NhanHieuUserNote.View', N'Xem ghi chú về nhãn hiệu', N'Cho phép xem ghi chú về nhãn hiệu', 1, SYSUTCDATETIME());
END

IF NOT EXISTS (SELECT 1 FROM dbo.Permissions WHERE Name = 'NhanHieuUserNote.Create')
BEGIN
  INSERT INTO dbo.Permissions (Name, DisplayName, Description, IsActive, CreatedAt)
  VALUES ('NhanHieuUserNote.Create', N'Tạo ghi chú nhãn hiệu', N'Cho phép tạo ghi chú về nhãn hiệu', 1, SYSUTCDATETIME());
END

IF NOT EXISTS (SELECT 1 FROM dbo.Permissions WHERE Name = 'NhanHieuUserNote.Edit')
BEGIN
  INSERT INTO dbo.Permissions (Name, DisplayName, Description, IsActive, CreatedAt)
  VALUES ('NhanHieuUserNote.Edit', N'Sửa ghi chú nhãn hiệu', N'Cho phép chỉnh sửa ghi chú về nhãn hiệu', 1, SYSUTCDATETIME());
END

IF NOT EXISTS (SELECT 1 FROM dbo.Permissions WHERE Name = 'NhanHieuUserNote.Delete')
BEGIN
  INSERT INTO dbo.Permissions (Name, DisplayName, Description, IsActive, CreatedAt)
  VALUES ('NhanHieuUserNote.Delete', N'Xóa ghi chú nhãn hiệu', N'Cho phép xóa ghi chú về nhãn hiệu', 1, SYSUTCDATETIME());
END

IF NOT EXISTS (SELECT 1 FROM dbo.Permissions WHERE Name = 'UserSubscription.View')
BEGIN
  INSERT INTO dbo.Permissions (Name, DisplayName, Description, IsActive, CreatedAt)
  VALUES ('UserSubscription.View', N'Xem đăng ký dịch vụ', N'Cho phép xem danh sách đăng ký dịch vụ', 1, SYSUTCDATETIME());
END

IF NOT EXISTS (SELECT 1 FROM dbo.Permissions WHERE Name = 'UserSubscription.Create')
BEGIN
  INSERT INTO dbo.Permissions (Name, DisplayName, Description, IsActive, CreatedAt)
  VALUES ('UserSubscription.Create', N'Tạo đăng ký dịch vụ', N'Cho phép tạo đăng ký dịch vụ', 1, SYSUTCDATETIME());
END

IF NOT EXISTS (SELECT 1 FROM dbo.Permissions WHERE Name = 'UserSubscription.Edit')
BEGIN
  INSERT INTO dbo.Permissions (Name, DisplayName, Description, IsActive, CreatedAt)
  VALUES ('UserSubscription.Edit', N'Sửa đăng ký dịch vụ', N'Cho phép sửa đăng ký dịch vụ', 1, SYSUTCDATETIME());
END

IF NOT EXISTS (SELECT 1 FROM dbo.Permissions WHERE Name = 'UserSubscription.Delete')
BEGIN
  INSERT INTO dbo.Permissions (Name, DisplayName, Description, IsActive, CreatedAt)
  VALUES ('UserSubscription.Delete', N'Xóa đăng ký dịch vụ', N'Cho phép xóa đăng ký dịch vụ', 1, SYSUTCDATETIME());
END

IF NOT EXISTS (SELECT 1 FROM dbo.Permissions WHERE Name = 'UserSubscriptionSummary.View')
BEGIN
  INSERT INTO dbo.Permissions (Name, DisplayName, Description, IsActive, CreatedAt)
  VALUES ('UserSubscriptionSummary.View', N'Xem subscription summary', N'Cho phép xem báo cáo/tóm tắt subscription', 1, SYSUTCDATETIME());
END

IF NOT EXISTS (SELECT 1 FROM dbo.Permissions WHERE Name = 'UserSubscriptionSummary.Export')
BEGIN
  INSERT INTO dbo.Permissions (Name, DisplayName, Description, IsActive, CreatedAt)
  VALUES ('UserSubscriptionSummary.Export', N'Xuất subscription summary', N'Cho phép xuất dữ liệu subscription summary', 1, SYSUTCDATETIME());
END

IF NOT EXISTS (SELECT 1 FROM dbo.Permissions WHERE Name = 'UserTransaction.View')
BEGIN
  INSERT INTO dbo.Permissions (Name, DisplayName, Description, IsActive, CreatedAt)
  VALUES ('UserTransaction.View', N'Xem giao dịch', N'Cho phép xem lịch sử giao dịch người dùng', 1, SYSUTCDATETIME());
END

IF NOT EXISTS (SELECT 1 FROM dbo.Permissions WHERE Name = 'UserTransaction.Export')
BEGIN
  INSERT INTO dbo.Permissions (Name, DisplayName, Description, IsActive, CreatedAt)
  VALUES ('UserTransaction.Export', N'Xuất giao dịch', N'Cho phép xuất dữ liệu giao dịch', 1, SYSUTCDATETIME());
END

IF NOT EXISTS (SELECT 1 FROM dbo.Permissions WHERE Name = 'TrademarkSearchLog.View')
BEGIN
  INSERT INTO dbo.Permissions (Name, DisplayName, Description, IsActive, CreatedAt)
  VALUES ('TrademarkSearchLog.View', N'Xem log tìm kiếm nhãn hiệu', N'Cho phép xem log các lần tìm kiếm nhãn hiệu', 1, SYSUTCDATETIME());
END

IF NOT EXISTS (SELECT 1 FROM dbo.Permissions WHERE Name = 'BookmarkList.View')
BEGIN
  INSERT INTO dbo.Permissions (Name, DisplayName, Description, IsActive, CreatedAt)
  VALUES ('BookmarkList.View', N'Xem danh sách bookmark', N'Cho phép xem danh sách bookmark', 1, SYSUTCDATETIME());
END

IF NOT EXISTS (SELECT 1 FROM dbo.Permissions WHERE Name = 'BookmarkList.Create')
BEGIN
  INSERT INTO dbo.Permissions (Name, DisplayName, Description, IsActive, CreatedAt)
  VALUES ('BookmarkList.Create', N'Tạo bookmark', N'Cho phép tạo bookmark', 1, SYSUTCDATETIME());
END

IF NOT EXISTS (SELECT 1 FROM dbo.Permissions WHERE Name = 'BookmarkList.Edit')
BEGIN
  INSERT INTO dbo.Permissions (Name, DisplayName, Description, IsActive, CreatedAt)
  VALUES ('BookmarkList.Edit', N'Sửa bookmark', N'Cho phép sửa bookmark', 1, SYSUTCDATETIME());
END

IF NOT EXISTS (SELECT 1 FROM dbo.Permissions WHERE Name = 'BookmarkList.Delete')
BEGIN
  INSERT INTO dbo.Permissions (Name, DisplayName, Description, IsActive, CreatedAt)
  VALUES ('BookmarkList.Delete', N'Xóa bookmark', N'Cho phép xóa bookmark', 1, SYSUTCDATETIME());
END

IF NOT EXISTS (SELECT 1 FROM dbo.Permissions WHERE Name = 'NhanhieuBookmark.View')
BEGIN
  INSERT INTO dbo.Permissions (Name, DisplayName, Description, IsActive, CreatedAt)
  VALUES ('NhanhieuBookmark.View', N'Xem bookmark nhãn hiệu', N'Cho phép xem bookmark cho nhãn hiệu', 1, SYSUTCDATETIME());
END

IF NOT EXISTS (SELECT 1 FROM dbo.Permissions WHERE Name = 'NhanhieuBookmark.Create')
BEGIN
  INSERT INTO dbo.Permissions (Name, DisplayName, Description, IsActive, CreatedAt)
  VALUES ('NhanhieuBookmark.Create', N'Tạo bookmark nhãn hiệu', N'Cho phép tạo bookmark cho nhãn hiệu', 1, SYSUTCDATETIME());
END

IF NOT EXISTS (SELECT 1 FROM dbo.Permissions WHERE Name = 'NhanhieuBookmark.Edit')
BEGIN
  INSERT INTO dbo.Permissions (Name, DisplayName, Description, IsActive, CreatedAt)
  VALUES ('NhanhieuBookmark.Edit', N'Sửa bookmark nhãn hiệu', N'Cho phép sửa bookmark cho nhãn hiệu', 1, SYSUTCDATETIME());
END

IF NOT EXISTS (SELECT 1 FROM dbo.Permissions WHERE Name = 'NhanhieuBookmark.Delete')
BEGIN
  INSERT INTO dbo.Permissions (Name, DisplayName, Description, IsActive, CreatedAt)
  VALUES ('NhanhieuBookmark.Delete', N'Xóa bookmark nhãn hiệu', N'Cho phép xóa bookmark cho nhãn hiệu', 1, SYSUTCDATETIME());
END

IF NOT EXISTS (SELECT 1 FROM dbo.Permissions WHERE Name = 'Log.Activity.View')
BEGIN
  INSERT INTO dbo.Permissions (Name, DisplayName, Description, IsActive, CreatedAt)
  VALUES ('Log.Activity.View', N'Xem logs thay đổi', N'Cho phép xem lịch sử thay đổi/hoạt động', 1, SYSUTCDATETIME());
END

COMMIT TRAN;

-- Kiểm tra các permission vừa chèn
SELECT Name, DisplayName, Description, IsActive, CreatedAt
FROM dbo.Permissions
WHERE Name IN (
  'NhanHieuUserNote.View','NhanHieuUserNote.Create','NhanHieuUserNote.Edit','NhanHieuUserNote.Delete',
  'UserSubscription.View','UserSubscription.Create','UserSubscription.Edit','UserSubscription.Delete',
  'UserSubscriptionSummary.View','UserSubscriptionSummary.Export',
  'UserTransaction.View','UserTransaction.Export',
  'TrademarkSearchLog.View',
  'BookmarkList.View','BookmarkList.Create','BookmarkList.Edit','BookmarkList.Delete',
  'NhanhieuBookmark.View','NhanhieuBookmark.Create','NhanhieuBookmark.Edit','NhanhieuBookmark.Delete',
  'Log.Activity.View'
);

*/