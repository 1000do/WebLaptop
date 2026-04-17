using Application.Common.DTOs;

namespace LTShop232.Razor.Services.AdminArea
{
    public class StaffClient
    {
        private readonly ApiClient _apiClient;

        public StaffClient(ApiClient apiClient)
        {
            _apiClient = apiClient;
        }

        public async Task<List<StaffDto>> GetAllAsync()
        {
            return await _apiClient.GetAsync<List<StaffDto>>("api/admin/users");
        }

        public async Task CreateAsync(StaffDto dto, IFormFile file)
        {
            var content = new MultipartFormDataContent();

            content.Add(new StringContent(dto.Username ?? ""), "Username");
            content.Add(new StringContent(dto.Password ?? ""), "Password");
            content.Add(new StringContent(dto.Name ?? ""), "Name");
            content.Add(new StringContent(dto.Email ?? ""), "Email");
            content.Add(new StringContent(dto.PhoneNumber ?? ""), "PhoneNumber");
            content.Add(new StringContent(dto.Status.ToString()), "Status");

            if (file != null)
            {
                var streamContent = new StreamContent(file.OpenReadStream());
                streamContent.Headers.ContentType =
                    new System.Net.Http.Headers.MediaTypeHeaderValue(file.ContentType);

                content.Add(streamContent, "AvatarFile", file.FileName);
            }

            var response = await _apiClient.Http.PostAsync("api/admin/users", content);
            response.EnsureSuccessStatusCode();
        }

        public async Task UpdateAsync(int id, StaffDto dto)
        {
            var content = new MultipartFormDataContent();

            content.Add(new StringContent(dto.UserId.ToString()), "UserId");
            content.Add(new StringContent(dto.Username ?? ""), "Username");
            content.Add(new StringContent(dto.Name ?? ""), "Name");
            content.Add(new StringContent(dto.Email ?? ""), "Email");
            content.Add(new StringContent(dto.PhoneNumber ?? ""), "PhoneNumber");
            content.Add(new StringContent(dto.Status.ToString()), "Status");

            if (dto.AvatarFile != null)
            {
                var streamContent = new StreamContent(dto.AvatarFile.OpenReadStream());
                streamContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(dto.AvatarFile.ContentType);

                content.Add(streamContent, "AvatarFile", dto.AvatarFile.FileName);
            }

            var response = await _apiClient.Http.PostAsync($"api/admin/users/update/{id}", content);

            response.EnsureSuccessStatusCode();
        }

        public async Task DeleteAsync(int id)
        {
            await _apiClient.DeleteAsync($"api/admin/users/{id}");
        }
        public async Task<StaffDto> GetByIdAsync(int id)
        {
            var response = await _apiClient.Http.GetFromJsonAsync<StaffDto>($"api/admin/users/{id}");
            return response!;
        }
    }
}