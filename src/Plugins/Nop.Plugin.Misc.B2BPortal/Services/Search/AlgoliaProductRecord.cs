using System.Text.Json.Serialization;

namespace Nop.Plugin.Misc.B2BPortal.Services.Search;
public class AlgoliaProductRecord
{
    [JsonPropertyName("objectID")]
    public string ObjectId { get; set; }
    public string Name { get; set; }
    public List<string> LocalizedName { get; set; } = new();
    public string Sku { get; set; }
    public string ManufacturerPartNumber { get; set; }
    public string ShortDescription { get; set; }
    public List<string> Categories { get; set; }
    public List<string> Manufacturers { get; set; }
    public List<int> StoreIds { get; set; }
    public List<int> RoleIds { get; set; }
    public bool MarkAsNew { get; set; }
    public int DisplayOrder { get; set; }
}

public class AlgoliaHit 
{
    [JsonPropertyName("objectID")]
    public string ObjectId { get; set; }
}
public class AlgoliaSearchResponse 
{
    public List<AlgoliaHit> Hits { get; set; } = new();
    public int NbHits { get; set; }
    public int ProcessingTimeMS { get; set; }
}

public class AlgoliaTaskResponse 
{
    [JsonPropertyName("taskID")]
    public long TaskId { get; set; }
}

public class AlgoliaTaskStatus 
{
    public string Status { get; set; }
}

public class AlgoliaException : Exception 
{
    public AlgoliaException(string message, int? statusCode = null, Exception innerException = null) : base(message, innerException) 
    {
        StatusCode = statusCode;
    }

    public int? StatusCode { get; set; }
}

