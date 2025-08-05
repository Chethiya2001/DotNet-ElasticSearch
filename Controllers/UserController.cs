using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using SearchWithelasticSearch.Model;
using SearchWithelasticSearch.Service;

namespace SearchWithelasticSearch.Controllers
{
    [ApiController]
    [Route("user")]
    public class UserController(IElasticService service) : ControllerBase
    {
        private readonly IElasticService _service = service;

        [HttpPost("create-index")]
        public async Task<IActionResult> CreateIndex(string indexname)
        {
            await _service.CreateIndexOfExistsAsync(indexname);
            return Ok($"Index {indexname} created or already exists");
        }
        [HttpPost("add-users")]
        public async Task<IActionResult> AddUsers([FromBody] User users)
        {
            var result = await _service.AddOrUpdate(users);
            return result ? Ok("User Adding Successfully.") : StatusCode(500, "Error Adding user.");
        }
        [HttpPost("update-users")]
        public async Task<IActionResult> UpdateUsers([FromBody] User users)
        {
            var result = await _service.AddOrUpdate(users);
            return result ? Ok("User Updating Successfully.") : StatusCode(500, "Error Updating user.");
        }
        [HttpGet("get-user/{key}")]
        public async Task<IActionResult> GetUserByKey(string key)
        {
            var user = await _service.GetById(key);
            return user != null ? Ok(user) : NotFound("User not found");
        }
        [HttpGet("get-all-users")]
        public async Task<IActionResult> GetAll()
        {
            var users = await _service.GetAll();
            return users != null ? Ok(users) : StatusCode(500, "Error getting all users");
        }
        [HttpGet("delete-user/{key}")]
        public async Task<IActionResult> DeleteByKey(string key)
        {
            var user = await _service.Remove(key);
            return user ? Ok("Delete User Success") : NotFound("User not found");
        }
         [HttpGet("delete-all-uses")]
        public async Task<IActionResult> DeleteAllUsers()
        {
            var user = await _service.RemoveAll();
            return user != null ? Ok("Delete All User Success") : NotFound("User not found");
        }
    }
}