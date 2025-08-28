using LafargeAfrica.Dtos;

namespace LafargeAfrica.Services.Interface
{
    public interface ICloudinaryService
    {
        Task<string> UploadImageAsync(IFormFile file);
    }
}
