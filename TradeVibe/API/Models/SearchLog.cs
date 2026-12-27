namespace TradeVibe.API.Models;

public partial class SearchLog : BaseModel
{
    public long SearchId { get; set; }

    public string? UserId { get; set; }

    public string? SearchTerm { get; set; }

    public int? ResultsCount { get; set; }

}
