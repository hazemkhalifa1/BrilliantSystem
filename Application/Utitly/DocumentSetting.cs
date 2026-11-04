using Microsoft.AspNetCore.Http;

namespace BrilliantSystem.Application.Utitly
{
    public class DocumentSetting
    {
        public static string UploadFile(IFormFile file, string folderName)
        {
            string folderPath = Path.Combine(Directory.GetCurrentDirectory(), @"uploads", folderName);
            if (!Directory.Exists(folderName))
            {
                Directory.CreateDirectory(folderPath);
            }
            string FileName = $"{Guid.NewGuid()}-{file.FileName}";
            string FilePath = Path.Combine(folderPath, FileName);
            using (var fileStream = new FileStream(FilePath, FileMode.Create))
            {
                file.CopyTo(fileStream);
            }
            return FilePath;
        }
        public static void DeleteFile(string filePath)
        {
            if (File.Exists(filePath))
                File.Delete(filePath);
        }
    }
}
