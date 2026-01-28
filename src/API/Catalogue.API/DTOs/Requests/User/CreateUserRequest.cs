using System.Text.Json.Serialization;

namespace Catalogue.API.DTOs.Requests.User;

public class CreateUserRequest
{
    [JsonConstructor]
    protected CreateUserRequest(){}

    public string Username { get; set; } 
    public string Email { get; set; }
    public string Password { get; set; }
}