using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SearchWithelasticSearch.Model;

namespace SearchWithelasticSearch.Service
{
    public interface IElasticService
    {
        //make index
        Task CreateIndexOfExistsAsync(string indexName);

        Task<bool> AddOrUpdate(User user);

        //Add or update bulk
        Task<bool> AddOrUpdateBulk(IEnumerable<User> users, string indexName);

        Task<User> GetById(string key);

        Task<List<User>> GetAll();

        Task<bool> Remove(string key);

        Task<long?> RemoveAll();

    }
}