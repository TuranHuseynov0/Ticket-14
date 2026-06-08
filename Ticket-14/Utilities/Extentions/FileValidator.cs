using Ticket_14.Utilities.Enums;

namespace Ticket_14.Utilities.Extentions
{
    public static class FileValidator
    {
        public static bool ValidateType(this IFormFile file, string fileType)
        {
            if (file != null && file.ContentType.Contains(fileType)) return true;
            return false;
        }

        public static bool ValidateSize(this IFormFile file, int size, FileSize fileSize)
        {
            switch (fileSize)
            {
                case FileSize.KB:
                    return file.Length <= size * 1024;
                case FileSize.MB:
                    return file.Length <= size * 1024 * 1024;
                case FileSize.GB:
                    return file.Length <= (long)size * 1024 * 1024 * 1024;
            }
            return false;
        }

        public static async Task<string> SaveFile(this IFormFile file, string rootPath, string folder)
        {
            string fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
            string folderPath = Path.Combine(rootPath, "uploads", folder);

            if (!Directory.Exists(folderPath)) Directory.CreateDirectory(folderPath);

            string fullPath = Path.Combine(folderPath, fileName);
            using FileStream stream = new FileStream(fullPath, FileMode.Create);
            await file.CopyToAsync(stream);

            return fileName;
        }

        public static void Delete(string rootPath, string folder, string fileName)
        {
            string filePath = Path.Combine(rootPath, "uploads", folder, fileName);

            if (File.Exists(filePath)) File.Delete(filePath);
        }
    }
}
