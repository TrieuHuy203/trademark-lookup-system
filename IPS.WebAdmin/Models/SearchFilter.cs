using IPS.DomainEntities.Common;

namespace IPS.WebAdmin.Models
{
  public class SearchFilter
  {
    private int _pageIndex;
    private int _pageSize;

    public int PageIndex
    {
      get => _pageIndex;
      set => _pageIndex = value < 1 ? 1 : value;
    }

    public int PageSize
    {
      get => _pageSize;
      set => _pageSize = value < 1 ? 1 : value;
    }

    public SearchFilter()
    {
      PageIndex = 1;
      PageSize = 10; //TiLuConfig.Instance.BO.PageSize;
    }

    
   
  }

}
