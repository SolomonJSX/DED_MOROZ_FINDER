namespace DedMorozFinder.Services.Implementations;

public class MediaService
{
    public async Task<byte[]?> PickPhotoAsync()
    {
        try
        {
            var status = await Permissions.CheckStatusAsync<Permissions.Photos>();
            if (status != PermissionStatus.Granted)
            {
                status = await Permissions.RequestAsync<Permissions.Photos>();
            }

            var photo = await MediaPicker.Default.PickPhotoAsync(new MediaPickerOptions
            {
                Title = "Выберите изображение с Дедом Морозом"
            });

            return await ReadBytesFromPhotoResult(photo);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Ошибка выбора фото: {ex.Message}");
            return null;
        }
    }

    public async Task<byte[]?> CapturePhotoAsync()
    {
        try
        {
            if (!MediaPicker.Default.IsCaptureSupported)
            {
                System.Diagnostics.Debug.WriteLine("Съемка не поддерживается на этом устройстве.");
                return null;
            }

            var status = await Permissions.CheckStatusAsync<Permissions.Camera>();
            if (status != PermissionStatus.Granted)
            {
                status = await Permissions.RequestAsync<Permissions.Camera>();
            }

            if (status != PermissionStatus.Granted)
            {
                System.Diagnostics.Debug.WriteLine("Разрешение на камеру отклонено.");
                return null;
            }

            var photo = await MediaPicker.Default.CapturePhotoAsync();
            return await ReadBytesFromPhotoResult(photo);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Ошибка съемки: {ex.Message}");
            return null;
        }
    }

    private async Task<byte[]?> ReadBytesFromPhotoResult(FileResult? file)
    {
        if (file == null) return null;

        using var stream = await file.OpenReadAsync();
        using var memoryStream = new MemoryStream();
        await stream.CopyToAsync(memoryStream);
        return memoryStream.ToArray();
    }
}