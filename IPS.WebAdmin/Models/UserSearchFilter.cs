using IPS.DomainEntities.Common;

namespace IPS.WebAdmin.Models
{
  public class UserSearchFilter : SearchFilter
  {
    // General keyword search (binds to input name="q" in the view)
    public string? Q { get; set; }
    public string Email { get; set; }
    public string LastName { get; set; }
    public string? FirstName { get; set; }
    public bool? IsVerifiedEmail { get; set; }
    public DateTime? DateFrom { get; set; }
    public DateTime? DateTo { get; set; }
    public int? ID { get; set; }
    // New filters
    public int? RoleId { get; set; }
    public DateTime? LastLoginFrom { get; set; }
    public DateTime? LastLoginTo { get; set; }
    public decimal? BalanceMin { get; set; }
    public decimal? BalanceMax { get; set; }
  }
}