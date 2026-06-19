using CloudinaryDotNet;
using CloudinaryDotNet.Actions;

public class CloudinaryService
{
    private readonly Cloudinary _cloudinary;
    public CloudinaryService(IConfiguration config)
    {
        // Đọc trực tiếp từ section
        var cloudinarySettings = config.GetSection("CloudinarySettings");

        var acc = new Account(
            cloudinarySettings["CloudName"],
            cloudinarySettings["ApiKey"],
            cloudinarySettings["ApiSecret"]);

        _cloudinary = new Cloudinary(acc);
    }
    public async Task<(string Url, string PublicId)> UploadFileAsync(IFormFile file, string resourceType)
    {
        if (resourceType.ToLower() == "image")
        {
            var paramsImg = new ImageUploadParams
            {
                File = new FileDescription(file.FileName, file.OpenReadStream())
            };
            var result = await _cloudinary.UploadAsync(paramsImg);
            return (result.SecureUrl.ToString(), result.PublicId);
        }
        else // Trường hợp là video
        {
            var paramsVid = new VideoUploadParams
            {
                File = new FileDescription(file.FileName, file.OpenReadStream())
                // XÓA DÒNG ResourceType = ResourceType.Video ở đây đi
            };
            var result = await _cloudinary.UploadAsync(paramsVid);
            return (result.SecureUrl.ToString(), result.PublicId);
        }
    }

    public async Task DeleteFileAsync(string publicId, string resourceType = "image")
    {
        var deletionParams = new DeletionParams(publicId)
        {
            // Chuyển đổi string sang Enum ResourceType
            ResourceType = resourceType.ToLower() == "video" ? ResourceType.Video : ResourceType.Image
        };
        await _cloudinary.DestroyAsync(deletionParams);
    }
}