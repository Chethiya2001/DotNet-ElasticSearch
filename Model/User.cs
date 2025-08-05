using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace SearchWithelasticSearch.Model;

public class User
{
    
    public int Id { get; set; } 
    public string FirstName { get; set; } 
    public string Email { get; set; }


}
