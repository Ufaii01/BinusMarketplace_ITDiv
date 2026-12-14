using System.ComponentModel.DataAnnotations;

namespace BinusMarketplace.Api.DTOs;

public class ProductQuery
{
    public string? Search { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Halaman minimal 1")]
    public int Page { get; set; } = 1;

    [Range(1, 30, ErrorMessage = "Jumlah data per halaman 1 sampai 30")]
    public int PageSize { get; set; } = 4;
}
