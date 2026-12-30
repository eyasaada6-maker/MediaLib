using MediaLib.Shared.DTOs.Livres;

namespace MediaLib.Web.Services;

public class LivreListResponse
{
    public int Total { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public List<LivreDto> Livres { get; set; } = new();
}