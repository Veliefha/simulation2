using System.Runtime.CompilerServices;
using cctv.Models;
using cctv.Utilities.enums;

namespace cctv.Utilities.Extensions
{
    public static class Myvalidator
    {
        public static bool ValidateType(this IFormFile formFile, string type)
            {
            if (formFile.ContentType.Contains(type)) return true;
            return false;

        }
        public static bool ValidateSize(this IFormFile formFile, filesize filesize, int size)
        {
            switch (filesize)
            {
                case filesize.Kb:
                    return formFile.Length <= size * 1024;
                case filesize.Mb:
                    return formFile.Length <= size * 1024 * 1024;
                case filesize.Gb:
                    return formFile.Length <= size * 1024 * 1024 * 1024;

            }
            return false;


        }
        public async static Task<string> CreateFile(this IFormFile formFile, params string[] roots)
        {
            string fileName = string.Concat(Guid.NewGuid().ToString(), formFile.FileName);

            string path = Path.Combine(roots);
            string Fullpath = Path.Combine(path, fileName);
            using (FileStream fileStream = new(Fullpath, FileMode.Create))
            {
                await formFile.CopyToAsync(fileStream);
            }
            return fileName;
        }

    }
}
