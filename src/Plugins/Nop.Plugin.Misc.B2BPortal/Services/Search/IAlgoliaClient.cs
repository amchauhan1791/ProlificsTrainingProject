namespace Nop.Plugin.Misc.B2BPortal.Services.Search;
public interface IAlgoliaClient
{
    bool IsConfigured { get; }

    Task<long> SetSettingsAsync(string indexName);

    Task<long> SaveObjectsAsync(string indexName, IList<AlgoliaProductRecord> records);

    Task<long> DeleteObjectsAsync(string indexName, IList<string> objectIds);

    Task<long> MoveIndexAsync(string sourceIndex, string destinationIndex);

    Task WaitTaskAsync(string indexName, long taskId);

    Task<AlgoliaSearchResponse> SearchAsync(string indexName, string query, string filters, int hitsPerPage, IList<string> restrictSearchableAttributes = null);
}

