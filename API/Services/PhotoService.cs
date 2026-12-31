using System;
using API.Helpers;
using API.Interfaces;
using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using Microsoft.Extensions.Options;

namespace API.Services;

public class PhotoService(IOptions<CloudinarySettings> config) : IPhotoService
{
    // Other user endpoints also resolve this service. Only photo operations need credentials.
    private async Task<T> WithClient<T>(Func<Cloudinary, Task<T>> request)
    {
        var settings = config.Value;
        if (string.IsNullOrWhiteSpace(settings.CloudName) || string.IsNullOrWhiteSpace(settings.ApiKey)
            || string.IsNullOrWhiteSpace(settings.ApiSecret))
            throw new InvalidOperationException("Photo operations require CloudinarySettings configuration.");

        try
        {
            var account = new Account(settings.CloudName, settings.ApiKey, settings.ApiSecret);
            return await request(new Cloudinary(account));
        }
        catch (Exception)
        {
            // Provider diagnostics can include credential material.
            throw new InvalidOperationException("Photo service request failed.");
        }
    }

    public async Task<ImageUploadResult> AddPhotoAsync(IFormFile file)
    {
        var uploadResult = new ImageUploadResult();

        if (file.Length > 0)
        {
            using var stream = file.OpenReadStream();
            var uploadParams = new ImageUploadParams
            {
                File = new FileDescription(file.FileName, stream),
                Transformation = new Transformation()
                    .Height(500).Width(500).Crop("fill").Gravity("face"),
                Folder = "da-net8"
            };

            uploadResult = await WithClient(client => client.UploadAsync(uploadParams));
        }

         return uploadResult;
    }

    public async Task<DeletionResult> DeletePhotoAsync(string publicId)
    {
        var deleteParams = new DeletionParams(publicId);

        return await WithClient(client => client.DestroyAsync(deleteParams));
    }
}