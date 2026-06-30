using System.Net.Http.Json; 
using System.Text.Json;
using Api_Blazor.ApiRequest.Model;
using Microsoft.AspNetCore.Components.Forms;

namespace Api_Blazor.ApiRequest;

public class RequestApi
{
    private readonly HttpClient _httpClient;
    private readonly JsonSerializerOptions _options;

    public RequestApi(HttpClient httpClient, JsonSerializerOptions options)
    {
        _httpClient = httpClient;
        _options = options;
    }
    
    public async Task<UserData> GetAllUsersAsync(int currentUserId)
    {
        var url = $"api/User/GetAllUsers?currentUserId={currentUserId}";
        try
        {
            return await _httpClient.GetFromJsonAsync<UserData>(url, _options) ?? new UserData();
        }
        catch (Exception ex) 
        { 
            Console.WriteLine($"Ошибка GetAllUsers: {ex.Message}");
            return new UserData { status = false, message = "Ошибка соединения" };
        }
    }

    public async Task<AuthUserResponse> AuthUserAsync(AuthUser authUser)
    {
        var url = "api/User/authUser";
        try
        {
            var response = await _httpClient.PostAsJsonAsync(url, authUser, _options);
            return await response.Content.ReadFromJsonAsync<AuthUserResponse>(_options) ?? new AuthUserResponse();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка Auth: {ex.Message}");
            return new AuthUserResponse { status = false, message = "Ошибка соединения" };
        }
    }

    public async Task<RegUserResponse> RegUserAsync(RegNewUser regNewUser)
    {
        var url = "api/User/regNewUser";
        try
        {
            var response = await _httpClient.PostAsJsonAsync(url, regNewUser, _options);
            return await response.Content.ReadFromJsonAsync<RegUserResponse>(_options) ?? new RegUserResponse();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка Reg: {ex.Message}");
            return new RegUserResponse { status = false, message = "Ошибка соединения" };
        }
    }

    public async Task<CreateNewUserResponse> CreateNewUserAsync(CreateNewUser createNewUser, int currentUserId)
    {
        var url = $"api/User/createNewUser?currentUserId={currentUserId}";
        try
        {
            var response = await _httpClient.PostAsJsonAsync(url, createNewUser, _options);
            return await response.Content.ReadFromJsonAsync<CreateNewUserResponse>(_options) ?? new CreateNewUserResponse();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка Create: {ex.Message}");
            return new CreateNewUserResponse { status = false, message = "Ошибка соединения" };
        }
    }

    public async Task<UpdateUserResponse> UpdateUserAsync(int userId, UpdateUser updateUser, int currentUserId)
    {
        var url = $"api/User/updateUser/{userId}?currentUserId={currentUserId}";
        try
        {
            var response = await _httpClient.PutAsJsonAsync(url, updateUser, _options);
            return await response.Content.ReadFromJsonAsync<UpdateUserResponse>(_options) ?? new UpdateUserResponse();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка Update: {ex.Message}");
            return new UpdateUserResponse { status = false, message = "Ошибка соединения" };
        }
    }

    public async Task<DeleteUserResponse> DeleteUserAsync(int userId, int currentUserId)
    {
        var url = $"api/User/deleteUser/{userId}?currentUserId={currentUserId}";
        try
        {
            var response = await _httpClient.DeleteAsync(url);
            return await response.Content.ReadFromJsonAsync<DeleteUserResponse>(_options) ?? new DeleteUserResponse();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка Delete: {ex.Message}");
            return new DeleteUserResponse { status = false, message = "Ошибка соединения" };
        }
    }

    public async Task<GetMyProfileResponse> GetMyProfileAsync(int currentUserId)
    {
        var url = $"api/User/getMyProfile/{currentUserId}";
        try
        {
            return await _httpClient.GetFromJsonAsync<GetMyProfileResponse>(url, _options) ?? new GetMyProfileResponse();
        } 
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка GetMyProfile: {ex.Message}");
            return new GetMyProfileResponse { status = false, message = "Ошибка соединения" };
        }
    }

    public async Task<GetAllFilmsResponse> GetAllFilmsAsync()
    {
        var url = $"api/User/getAllFilms";
        try
        {
            return await _httpClient.GetFromJsonAsync<GetAllFilmsResponse>(url, _options)
                ?? new GetAllFilmsResponse { status = false };
        }
        catch (Exception e)
        {
            Console.WriteLine($"Ошибка  GetAllFilms: {e.Message}");
            return new GetAllFilmsResponse { status = false };
        }
    }
    
    public async Task<GetFilmByIdResponse> GetFilmByIdAsync(int filmId)
    {
        var url = $"api/User/getFilmById/{filmId}";
        try
        {
            return await _httpClient.GetFromJsonAsync<GetFilmByIdResponse>(url, _options)
                   ?? new GetFilmByIdResponse() { status = false };
        }
        catch (Exception e)
        {
            Console.WriteLine($"Ошибка  GetAllFilms: {e.Message}");
            return new GetFilmByIdResponse() { status = false };
        }
    }

    public async Task<CreateFilmResponse> CreateFilmAsync(CreateEditFilm createEditFilm, int currentUserId)
    {
        var url = $"api/User/createFilm?currentUserId={currentUserId}";
        try
        {
            var response = await _httpClient.PostAsJsonAsync(url, createEditFilm, _options);
            return await response.Content.ReadFromJsonAsync<CreateFilmResponse>(_options) ?? new CreateFilmResponse();
        }
        catch (Exception e)
        {
            Console.WriteLine($"Ошибка CreateFilm: {e.Message}");
            return new CreateFilmResponse() { status = false };
        }
    }

    public async Task<UpdateFilmResponse> UpdateFilmAsync(CreateEditFilm createEditFilm, int filmId, int currentUserId)
    {
        var url = $"api/User/updateFilm/{filmId}?currentUserId={currentUserId}";
        try
        {
            var response = await _httpClient.PutAsJsonAsync(url, createEditFilm, _options);
            return await response.Content.ReadFromJsonAsync<UpdateFilmResponse>(_options) ?? new UpdateFilmResponse();
        }
        catch (Exception e)
        {
            Console.WriteLine($"Ошибка  UpdateFilm: {e.Message}");
            return new UpdateFilmResponse { status = false };
        }
    }

    public async Task<DeleteFilmResponse> DeleteFilmAsync(int filmId, int currentUserId)
    {
        var url = $"api/User/deleteFilm/{filmId}?currentUserId={currentUserId}";
        try
        {
            var response = await _httpClient.DeleteAsync(url);
            return await response.Content.ReadFromJsonAsync<DeleteFilmResponse>(_options) ?? new DeleteFilmResponse();
        }
        catch (Exception e)
        {
            Console.WriteLine($"Ошб  DeleteFilm: {e.Message}");
            return new DeleteFilmResponse { status = false };
        }
    }

    public async Task<GetMessagesResponse> GetMessagesAsync(int? filmId, int? recipientId, int currentUserId)
    {
        var url = $"api/User/getMessage?currentUserId={currentUserId}";
        if (filmId.HasValue) url += $"&filmId={filmId}";
        if (recipientId.HasValue) url += $"&recipientId={recipientId}";
        try
        {
            return await _httpClient.GetFromJsonAsync<GetMessagesResponse>(url, _options)
                   ?? new GetMessagesResponse { status = false };
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка GetMessages: {ex.Message}");
            return new GetMessagesResponse { status = false };
        }
    }

    public async Task<MessageActionContainer> SendMessageAsync(string? content, IBrowserFile? image, int? filmId,
        int? recipientId, int currentUserId)
    {
        var url = $"api/User/sendMessage?currentUserId={currentUserId}";
        using var fromData = new MultipartFormDataContent();
        if(!string.IsNullOrWhiteSpace(content))
            fromData.Add(new StringContent(content), "Content");
        
        if(filmId.HasValue) fromData.Add(new StringContent(filmId.Value.ToString()), "id_Film");
        if(recipientId.HasValue) fromData.Add(new StringContent(recipientId.Value.ToString()), "id_Recipient");
        
        if (image != null)
        {
            var fileStream = image.OpenReadStream(1024 * 1024 * 10);
            var streamContent = new StreamContent(fileStream);
            streamContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(image.ContentType);
            fromData.Add(streamContent, "Image", image.Name);
        }

        try
        {
            var response = await _httpClient.PostAsync(url, fromData);
            return await response.Content.ReadFromJsonAsync<MessageActionContainer>(_options) ?? new ();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка  SendMessageAsync: {ex.Message}");
            return new MessageActionContainer { status = false };
        }
    }

    public async Task<MessageActionContainer> DeleteMessageAsync(int messageId, int currentUserId)
    {
        var url = $"api/User/deleteMessage/{messageId}?currentUserId={currentUserId}";
        try
        {
            var response = await _httpClient.DeleteAsync(url);
            return await response.Content.ReadFromJsonAsync<MessageActionContainer>(_options) ?? new ();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка  DeleteMessageAsync: {ex.Message}");
            return new MessageActionContainer { status = false };
        }
    }
    
    public async Task<MessageActionContainer> UpdateMessageAsync(int messageId, string? content, IBrowserFile? image, int currentUserId)
    {
        var url = $"api/User/updateMessage?currentUserId={currentUserId}";

        using var formData = new MultipartFormDataContent();
        formData.Add(new StringContent(messageId.ToString()), "id_Message");
        formData.Add(new StringContent(content ?? ""), "Content");

        if (image != null)
        {
            var fileStream = image.OpenReadStream(1024 * 1024 * 10);
            var streamContent = new StreamContent(fileStream);
            streamContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(image.ContentType);
            formData.Add(streamContent, "Image", image.Name);
        }

        try
        {
            var response = await _httpClient.PutAsync(url, formData);
            return await response.Content.ReadFromJsonAsync<MessageActionContainer>(_options) ?? new();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка UpdateMessageAsync: {ex.Message}");
            return new MessageActionContainer { status = false };
        }
    }

    
    public async Task<AdminGetAllMessagesResponse> AdminGetAllMessagesAsync(int currentUserId)
    {
        var url = $"api/User/getAllMessages?currentUserId={currentUserId}";
        try
        {
            return await _httpClient.GetFromJsonAsync<AdminGetAllMessagesResponse>(url, _options)
                   ?? new AdminGetAllMessagesResponse { status = false };
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка AdminGetAllMessages: {ex.Message}");
            return new AdminGetAllMessagesResponse { status = false };
        }
    }
}
