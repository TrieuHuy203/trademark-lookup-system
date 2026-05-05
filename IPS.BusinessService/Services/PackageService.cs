using IPS.DAL;
using IPS.DomainEntities;
using IPS.DomainEntities.SHTT;
using IPS.BusinessService.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

namespace IPS.BusinessService.Services
{
    public class PackageService : IPackageService
    {
        private readonly ShttContext _context;
        private readonly IAdminActivityLogService _adminActivityLogService;

        public PackageService(ShttContext context, IAdminActivityLogService adminActivityLogService)
        {
            _context = context;
            _adminActivityLogService = adminActivityLogService;
        }

        public async Task<Package> GetByIdAsync(int id)
        {
            return await _context.Packages.FindAsync(id);
        }

        public async Task<Package> CreateAsync(Package package)
        {
            if (package == null) throw new ArgumentNullException(nameof(package));

            try
            {
                _context.Packages.Add(package);
                await _context.SaveChangesAsync();

                // Log the creation - only log key fields to avoid circular reference
                if (_adminActivityLogService != null)
                {
                    var newValues = new
                    {
                        package.ID,
                        package.Name,
                        package.Price,
                        package.DurationDays,
                        package.Status,
                        package.Priority,
                        package.Type
                    };

                    await _adminActivityLogService.LogAsync<dynamic>(
                        null,
                        "Create",
                        null,
                        newValues,
                        $"Created package: {package.Name}"
                    );
                }

                return package;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error creating package: {ex.Message}", ex);
            }
        }

        public async Task<Package> UpdateAsync(int id, Package updatedPackage)
        {
            if (updatedPackage == null) throw new ArgumentNullException(nameof(updatedPackage));

            try
            {
                var existingPackage = await _context.Packages.FindAsync(id);
                if (existingPackage == null)
                    throw new Exception($"Package with id {id} not found");

                // Capture old values before updating
                var oldValues = new
                {
                    existingPackage.ID,
                    existingPackage.Name,
                    existingPackage.Price,
                    existingPackage.DurationDays,
                    existingPackage.Status,
                    existingPackage.Priority,
                    existingPackage.Type
                };

                // Update properties
                existingPackage.Name = updatedPackage.Name;
                existingPackage.Price = updatedPackage.Price;
                existingPackage.DurationDays = updatedPackage.DurationDays;
                existingPackage.Status = updatedPackage.Status;
                existingPackage.Priority = updatedPackage.Priority;
                existingPackage.Type = updatedPackage.Type;
                existingPackage.DescriptionJson = updatedPackage.DescriptionJson;
                existingPackage.ConfigsJson = updatedPackage.ConfigsJson;
                existingPackage.HistoryLogs = updatedPackage.HistoryLogs;
                existingPackage.StartDate = updatedPackage.StartDate;
                existingPackage.EndDate = updatedPackage.EndDate;

                await _context.SaveChangesAsync();

                // Log the update - only log key fields to avoid circular reference
                if (_adminActivityLogService != null)
                {
                    var newValues = new
                    {
                        existingPackage.ID,
                        existingPackage.Name,
                        existingPackage.Price,
                        existingPackage.DurationDays,
                        existingPackage.Status,
                        existingPackage.Priority,
                        existingPackage.Type
                    };

                    await _adminActivityLogService.LogAsync<dynamic>(
                        null,
                        "Update",
                        oldValues,
                        newValues,
                        $"Updated package: {existingPackage.Name}"
                    );
                }

                return existingPackage;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error updating package: {ex.Message}", ex);
            }
        }

        public async Task DeleteAsync(int id)
        {
            try
            {
                var package = await _context.Packages.FindAsync(id);
                if (package == null)
                    throw new Exception($"Package with id {id} not found");

                // Capture values before deletion - only log key fields
                var deletedValues = new
                {
                    package.ID,
                    package.Name,
                    package.Price,
                    package.DurationDays,
                    package.Status,
                    package.Priority,
                    package.Type
                };

                _context.Packages.Remove(package);
                await _context.SaveChangesAsync();

                // Log the deletion
                if (_adminActivityLogService != null)
                {
                    await _adminActivityLogService.LogAsync<dynamic>(
                        null,
                        "Delete",
                        deletedValues,
                        null,
                        $"Deleted package: {package.Name}"
                    );
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error deleting package: {ex.Message}", ex);
            }
        }
    }
}
