using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using E_Commerce_Web_API.Settings;
using Microsoft.Extensions.Options;

namespace E_Commerce_Web_API.Service
{
   
        public class CloudinaryService : ICloudinaryService
        {
            private readonly Cloudinary _cloudinary;

            public CloudinaryService(IOptions<CloudinarySettings> config)
            {
                var settings = config.Value;

                var account = new Account(
                    settings.CloudName,
                    settings.ApiKey,
                    settings.ApiSecret
                );

                _cloudinary = new Cloudinary(account);
            }
        private string GetPublicIdFromUrl(string imageUrl)
        {
            var uri = new Uri(imageUrl);

            var path = uri.AbsolutePath;

            // /image/upload/v1786796365/ecommerce/products/adcyey7tcfrlr07t8myz.jpg

            var parts = path.Split('/');

            var uploadIndex = Array.IndexOf(parts, "upload");

            var publicIdParts = parts
                .Skip(uploadIndex + 2)
                .ToArray();

            var publicId = string.Join("/", publicIdParts);

            return Path.ChangeExtension(publicId, null);
        }
        public async Task DeleteImageAsync(string imageUrl)
        {
            if (string.IsNullOrEmpty(imageUrl))
                return;

            var publicId = GetPublicIdFromUrl(imageUrl);

            var deleteParams = new DeletionParams(publicId);

            await _cloudinary.DestroyAsync(deleteParams);
        }
        public async Task<string> UploadImageAsync(IFormFile file)
            {
                if (file == null || file.Length == 0)
                {
                    throw new ArgumentException("Image is required");
                }

                await using var stream = file.OpenReadStream();

                var uploadParams = new ImageUploadParams
                {
                    File = new FileDescription(file.FileName, stream),
                    Folder = "ecommerce/products"
                };

                var result = await _cloudinary.UploadAsync(uploadParams);

                if (result.Error != null)
                {
                    throw new Exception(result.Error.Message);
                }

                return result.SecureUrl.ToString();
            }
        }
    }

