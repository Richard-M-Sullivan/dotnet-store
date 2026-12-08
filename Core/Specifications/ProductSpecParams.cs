namespace Core.Specifications;

public class ProductSpecParams
{
    private List<string> _brands = [];
    private List<string> _types = [];
    public const int MaxPageSize = 50;
    public int PageIndex {get; set;} = 1;
    private int _pageSize = 6;
    public int PageSize
    {
        get => _pageSize;
        set
        {
            _pageSize = Math.Clamp(value, 0, MaxPageSize);
        }
    }

    public List<string> Brands {
        get =>_brands;
        set
        {
            _brands = value.SelectMany(x => x?.Split(',', StringSplitOptions.RemoveEmptyEntries) ?? Array.Empty<string>()).ToList();
        }
    }
    public List<string> Types {
        get => _types;
        set
        {
            _types = value.SelectMany(x => x?.Split(",", StringSplitOptions.RemoveEmptyEntries) ?? Array.Empty<string>()).ToList();
        }
    }

    public string? Sort {get; set;}

    private string? _search;
    public string Search {
        get => _search ?? "";
        set
        {
            _search = value.ToLower();
        }
    }

}
