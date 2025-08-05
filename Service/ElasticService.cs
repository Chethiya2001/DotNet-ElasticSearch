
using Elastic.Clients.Elasticsearch;
using Microsoft.Extensions.Options;
using SearchWithelasticSearch.Configs;
using SearchWithelasticSearch.Model;

namespace SearchWithelasticSearch.Service
{
    public class ElasticService : IElasticService
    {
        private readonly ElasticsearchClient _client;
        private readonly ElasticSettings _elasticSettings;

        public ElasticService(IOptions<ElasticSettings> options)
        {
            _elasticSettings = options.Value;
            var settings = new ElasticsearchClientSettings(new Uri(_elasticSettings.Url))
            .DefaultIndex(_elasticSettings.DefaultIndex);

            _client = new ElasticsearchClient(settings);
        }
        public async Task<bool> AddOrUpdate(User user)
        {
            var res = await _client.IndexAsync(user, id => id.Index(_elasticSettings.DefaultIndex)
            .OpType(OpType.Index));
            return res.IsValidResponse;
        }

        public async Task<bool> AddOrUpdateBulk(IEnumerable<User> users, string indexName)
        {
            var res = await _client.BulkAsync(b => b.Index(_elasticSettings.DefaultIndex).UpdateMany(users,
            (ud, u) => ud.Doc(u).DocAsUpsert(true)
            ));
            return res.IsValidResponse;
        }

        public async Task CreateIndexOfExistsAsync(string indexName)
        {
            if (!_client.Indices.Exists(indexName!).Exists)
            {
                await _client.Indices.CreateAsync(indexName);
            }
        }

        public async Task<List<User>> GetAll()
        {
            var res = await _client.SearchAsync<User>(g =>
         g.Index(_elasticSettings.DefaultIndex));
            return [.. res.Documents];
        }

        public async Task<User> GetById(string key)
        {
            var res = await _client.GetAsync<User>(key, g =>
            g.Index(_elasticSettings.DefaultIndex));
            return res.Source!;
        }

        public async Task<bool> Remove(string key)
        {
            var res = await _client.DeleteAsync<User>(key, g =>
           g.Index(_elasticSettings.DefaultIndex));
            return res.IsValidResponse;
        }

        public async Task<long?> RemoveAll()
        {
            var res = await _client.DeleteByQueryAsync<User>(g =>
            g.Indices(_elasticSettings.DefaultIndex));
            return res.IsValidResponse ? res.Deleted : default;
        }
    }
}