using System.Collections.Generic;

namespace Api_Blazor.ApiRequest.Model;
using System.Text.Json.Serialization;
public class UserDataShort
{
    [JsonPropertyName("id_user")]
    public int id_User { get; set; }

    [JsonPropertyName("name")] 
    public string Name { get; set; }

    [JsonPropertyName("description")]
    public string Description { get; set; }
    
    [JsonPropertyName("email")]
    public string Email { get; set; }
    [JsonPropertyName("id_role")]
    public int id_Role { get; set; }
}
public class UserSession
{
    public int UserId { get; set; }
    public int RoleId { get; set; }
}


public class ChatMessage
{
    [JsonPropertyName("id_Message")]
    public int id_Message { get; set; }
    [JsonPropertyName("content")]
    public string? Content { get; set; }
    [JsonPropertyName("imageUrl")]
    public string? ImageUrl { get; set; }
    [JsonPropertyName("id_Sender")]
    public int id_Sender { get; set; }
    [JsonPropertyName("id_Film")]
    public int? id_Film { get; set; }
    [JsonPropertyName("filmName")]
    public string? FilmName { get; set; }
    [JsonPropertyName("recipientName")]
    public string? recipientName { get; set; }
    [JsonPropertyName("senderName")]
    public string SenderName { get; set; }
    [JsonPropertyName("id_Recipient")]
    public int? id_Recipient { get; set; }
    [JsonPropertyName("timestamp")]
    public DateTime Timestamp { get; set; }
}

public class CreateEditFilm
{
    [JsonPropertyName("name")]
    public string Name { get; set; }

    [JsonPropertyName("description")]
    public string Description { get; set; }

    [JsonPropertyName("id_genre")]
    public int id_Genre { get; set; }

    [JsonPropertyName("releasedate")]
    public DateTime ReleaseDate { get; set; }

    [JsonPropertyName("rating")]
    public double Rating { get; set; }

    [JsonPropertyName("imageurl")]
    public string imageUrl { get; set; }
}



public class AuthUser
{
    [JsonPropertyName("email")]
    public string Email { get; set; }
    [JsonPropertyName("password")]
    public string Password { get; set; }
}

public class RegNewUser
{
    [JsonPropertyName("name")]
    public string Name { get; set; }
    [JsonPropertyName("email")]
    public string Email { get; set; }
    [JsonPropertyName("password")]
    public string Password { get; set; }
    [JsonPropertyName("description")]
    public string Description { get; set; }
}

public class CreateNewUser
{
    [JsonPropertyName("name")]
    public string Name { get; set; }
    [JsonPropertyName("email")]
    public string Email { get; set; }
    [JsonPropertyName("password")]
    public string Password { get; set; }
    [JsonPropertyName("description")]
    public string Description { get; set; }
    [JsonPropertyName("selectedroleid")]
    public int SelectedRoleId { get; set; }
}

public class UpdateUser
{
    [JsonPropertyName("name")]
    public string Name { get; set; }
    [JsonPropertyName("email")]
    public string Email { get; set; }
    [JsonPropertyName("password")]
    public string? Password { get; set; }
    [JsonPropertyName("description")]
    public string Description { get; set; }
    [JsonPropertyName("id_role")]
    public int id_Role { get; set; }
}


public class UserData
{
    public UserDataContainer data { get; set; }
    public bool status { get; set; }
    public string message { get; set; }
}

public class UserDataContainer
{
    public List<UserDataShort> users { get; set; }
}

public class AuthUserResponse
{
    public bool status { get; set; }
    public AuthUserContainer data { get; set; }
    public string message { get; set; }
}

public class AuthUserContainer
{
    public int userId { get; set; }
    public int roleId { get; set; }
}

public class RegUserResponse
{
    public bool status { get; set; }
    public string message { get; set; }
    public AuthUserContainer data { get; set; }
}

public class CreateNewUserResponse
{
    public bool status { get; set; }
    public CreateNewUserContainer data { get; set; }
    public string message { get; set; }
}

public class CreateNewUserContainer
{
    public UserDataShort user { get; set; }
}

public class UpdateUserResponse
{
    public bool status { get; set; }
    public UpdateUserContainer data { get; set; }
    public string message { get; set; }
}

public class UpdateUserContainer
{
    public UserDataShort user { get; set; }
}

public class DeleteUserResponse
{
    public bool status { get; set; }
    public string message { get; set; }
}

public class GetMyProfileResponse
{
    public bool status { get; set; }
    public string message { get; set; }
    public GetMyProfileContainer data { get; set; }
}

public class GetMyProfileContainer
{
    public string name { get; set; }
    public string description { get; set; }
    public string email { get; set; }
    public int roleId { get; set; }
}

public class GetAllFilmsResponse
{
    public bool status { get; set; }
    public List<GetAllFilmsContainer> data { get; set; }
}

public class GetAllFilmsContainer
{
    public int id_Film { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public string GenreName  { get; set; }
    public DateTime ReleaseDate  { get; set; }
    public float Rating { get; set; }
    public string ImageUrl { get; set; }
}

public class GetFilmByIdResponse
{
   public bool status { get; set; } 
   public string message { get; set; }
   public GetFilmByIdContainer data { get; set; }
}

public class GetFilmByIdContainer
{
    public int id_Film { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public string GenreName  { get; set; }
    public int id_Genre { get; set; }
    public DateTime ReleaseDate  { get; set; }
    public float Rating { get; set; }
    public string ImageUrl { get; set; }
}

public class DeleteFilmResponse
{
    public bool status { get; set; }
    public string message { get; set; }
}

public class CreateFilmResponse
{
    public bool status { get; set; }
    public CreateFilmContainer data { get; set; }
}

public class CreateFilmContainer
{
    public string Name { get; set; }
    public string Description { get; set; }
    public int id_Genre  { get; set; }
    public string ReleaseDate  { get; set; }
    public float Rating { get; set; }
    public string ImageUrl { get; set; }
}

public class UpdateFilmResponse
{
    public bool status { get; set; }
    public string message { get; set; }
    public UpdateFilmContainer data { get; set; }
}

public class UpdateFilmContainer
{
    public string Name { get; set; }
    public string Description { get; set; }
    public int id_Genre  { get; set; }
    public string ReleaseDate  { get; set; }
    public float Rating { get; set; }
    public string ImageUrl { get; set; }
}

public class GetMessagesResponse
{
    public bool status { get; set; }
    public List<ChatMessage> data { get; set; }
}

public class AdminGetAllMessagesResponse
{
    public bool status { get; set; }
    public List<AdminMessageContainer> data { get; set; }
}

public class AdminMessageContainer
{
    public int id_Message { get; set; }
    public string? Content { get; set; }
    public string? ImageUrl { get; set; }
    public DateTime Timestamp { get; set; }
    public string SenderName { get; set; }
    public string? recipientName { get; set; }
    public string? FilmName { get; set; }
    public string ChatType { get; set; } 
    public int? id_Film { get; set; }
    public int? id_Recipient { get; set; }
    public int id_Sender { get; set; }

}
public class MessageActionContainer
{
    public bool status { get; set; }
    public string? message { get; set; }
    public ChatMessage? data { get; set; }
}
