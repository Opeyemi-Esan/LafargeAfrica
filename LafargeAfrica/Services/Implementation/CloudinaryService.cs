using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using LafargeAfrica.Dtos;
using LafargeAfrica.Services.Interface;
using System.Net;

namespace LafargeAfrica.Services.Implementation
{
    public class CloudinaryService : ICloudinaryService
    {
        // Implementation of ICloudinaryService methods would go here
        
        private readonly Cloudinary _cloudinary;
        public CloudinaryService(IConfiguration config) 
        {
            var acc = new Account(
                config["CloudinarySettings:CloudName"],
                config["CloudinarySettings:ApiKey"],
                config["CloudinarySettings:ApiSecret"]
            );

            _cloudinary = new Cloudinary(acc);
        }
        public async Task<string> UploadImageAsync(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                return ("Insert a photo");
            }

            // Validate file size (max 5MB)
            if (file.Length > 5 * 1024 * 1024) 
            {
                return ("File size exceeds the 5MB limit.");
            }

            // Validate file Extension
            //var permittedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };
            //var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            //if(!permittedExtensions.Contains(extension))
            //{
            //    return ("Invalid file type. Only JPG, JPEG, PNG, and GIF are allowed.");
            //}

            var uploadParams = new ImageUploadParams
            {
                File = new FileDescription(file.FileName, file.OpenReadStream()),
                Transformation = new Transformation().Width(500).Height(500).Crop("fill").Gravity("face") // Crop to square focusing on face
            };
            var result = await _cloudinary.UploadAsync(uploadParams);
            if(result.StatusCode == HttpStatusCode.BadRequest || result.StatusCode== HttpStatusCode.InternalServerError)
            {
                return ("Image upload failed, please try again.");
            }

            return result.SecureUrl.ToString();
        }

    }
}
