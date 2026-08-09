using FileTypeChecker.Abstracts;
using FileTypeChecker;
using System.IO;
using WebFileServer.Modules.FileModule.DTOs;
using WebFileServer.Modules.FileModule.Interfaces;
using WebFileServer.Modules.FileModule.Models;
using WebFileServer.Modules.FileModule.Utils;
using WebFileServer.Repositories.Contexts;
using SixLabors.ImageSharp.Formats.Jpeg;
using SixLabors.ImageSharp.Formats.Png;
using SixLabors.ImageSharp.Formats.Webp;
using SixLabors.ImageSharp.Formats;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Processing;

namespace WebFileServer.Modules.FileModule.Services
{
    public class FileService : IFileService
    {
        private readonly DbContextMariaDb _context;
        private readonly IConfiguration _configuration;

        private readonly string _storagePath;


        public FileService(DbContextMariaDb context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;

            _storagePath = configuration["FileStorage:Path"]; // testar o null e por "??"
        }

        private string clearGuid(string guid)
        {
            string result = string.Empty;

            foreach (char c in guid)
            {
                if (c != '-')
                    result += c;
            }

            return result;
        }

        private string GetNameRandom()
        {
            string newGuid = Guid.NewGuid().ToString();
            string newGuid1 = Guid.NewGuid().ToString();
            string guidLong = newGuid + newGuid1;

            return clearGuid(guidLong);
        }

        private int GetSizeLimit()
        {
            int maxFileSizeInMb = 1;

            var confMaxFileSizeInMb = _configuration["max-file-size-in-mb"];
            if (confMaxFileSizeInMb != null && int.TryParse(confMaxFileSizeInMb, out var parsedSize))
            {
                maxFileSizeInMb = parsedSize;
            }

            return maxFileSizeInMb * 1024 * 1024;
        }

        private string GetContentType(GetFileDto file)
        {
            if (file.Data == null || file.Data.Length == 0)
                return "application/octet-stream";

            using var stream = new MemoryStream(file.Data);

            if (!FileTypeValidator.IsTypeRecognizable(stream))
                return "application/octet-stream";

            IFileType fileType = FileTypeValidator.GetFileType(stream);

            return fileType.MimeType;
        }

        private async Task<bool> SaveInDatabase(
            string projectName,
            string group,
            string name,
            long size,
            bool hasBackup)
        {
            try
            {
                FileDb fileDb = new FileDb
                {
                    ProjectName = projectName,
                    Group = group,
                    Name = name,
                    Size = size,
                    CreatedAt = DateTime.Now,
                    HasBackup = hasBackup,
                };

                _context.FileDb.Add(fileDb);
                int rowsAffected = await _context.SaveChangesAsync();

                if (rowsAffected > 0)
                {
                    return true;
                }
                return false;
            }
            catch
            {
                return false;
            }

        }


        //
        public async Task<FileSaveResultDto> Upload(IFormFile file, string projectName, string group) // for FileSaveResultDto
        {
            if (file == null || file.Length == 0)
                return new FileSaveResultDto().Fail("INVALID_FILE");

            if (file.Length > GetSizeLimit())
                return new FileSaveResultDto().Fail("FILE_LARGER_THAN_ALLOWED");

            if (string.IsNullOrWhiteSpace(projectName))
                return new FileSaveResultDto().Fail("INVALID_PROJECT_NAME");

            if (string.IsNullOrWhiteSpace(group))
                return new FileSaveResultDto().Fail("INVALID_GROUP");

            string name = GetNameRandom();

            // criar metodo para retornar camadas com base em confg.json
            string level1 = name.Substring(0, 2);
            string level2 = name.Substring(2, 2);
            string level3 = name.Substring(4, 2);

            //string level4 = name.Substring(6, 2);

            string directory = Path.Combine(
                _storagePath,
                StringHelper.ToNormalizedKey(projectName),
                StringHelper.ToNormalizedKey(group),
                level1,
                level2,
                level3);

            Directory.CreateDirectory(directory);

            string extension = Path.GetExtension(file.FileName);

            string filePath = Path.Combine(directory, name + extension);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            await SaveInDatabase(projectName, group, name, file.Length, false);

            // retorna bool futuramente por logs
            return new FileSaveResultDto().Ok(name);
        }

        public async Task<GetFileDto?> Get(string projectName, string group, string fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName))
                return null;

            string level1 = fileName.Substring(0, 2);
            string level2 = fileName.Substring(2, 2);
            string level3 = fileName.Substring(4, 2);

            string directory = Path.Combine(
                _storagePath,
                StringHelper.ToNormalizedKey(projectName),
                StringHelper.ToNormalizedKey(group),
                level1,
                level2,
                level3);

            if (!Directory.Exists(directory))
                return null;

            string? filePath = Directory
                .EnumerateFiles(directory, fileName + ".*")
                .FirstOrDefault();

            if (filePath == null)
                return null;

            GetFileDto file = new GetFileDto
            {
                Name = fileName,
                Data = await File.ReadAllBytesAsync(filePath),
                Extension = Path.GetExtension(filePath),
            };

            file.ContentType = GetContentType(file);

            return file;
        }

        public async Task<FileSaveResultDto> UploadCompressedImg(
            GetFileDto file,
            string projectName,
            int quality = 80,
            float scaleReductionLevel = 125)
        {
            if (file == null || file.Data == null || file.Data.Length == 0)
                return new FileSaveResultDto().Fail("INVALID_FILE");

            if (string.IsNullOrWhiteSpace(projectName))
                return new FileSaveResultDto().Fail("INVALID_PROJECT_NAME");

            if (quality < 1 || quality >= 100)
                return new FileSaveResultDto().Fail("INVALID_QUALITY");

            if (scaleReductionLevel < 100)
                return new FileSaveResultDto().Fail("INVALID_SCALE_REDUCTION_LEVEL");

            string level1 = file.Name.Substring(0, 2);
            string level2 = file.Name.Substring(2, 2);
            string level3 = file.Name.Substring(4, 2);

            string directory = Path.Combine(
                _storagePath,
                StringHelper.ToNormalizedKey(projectName),
                "_compressed",
                $"{quality}_{scaleReductionLevel}",
                level1,
                level2,
                level3);

            Directory.CreateDirectory(directory);

            try
            {
                using var stream = new MemoryStream(file.Data);
                using var image = await Image.LoadAsync(stream);

                // Remove metadados
                // Aplica rotação baseada no EXIF Orientation
                image.Mutate(x => x.AutoOrient());

                // Agora pode remover os metadados
                image.Metadata.ExifProfile = null;
                image.Metadata.IptcProfile = null;
                image.Metadata.XmpProfile = null;
                image.Metadata.IccProfile = null;

                // Redimensionamento
                float scaleFactor = 1 / (scaleReductionLevel / 100);
                double scale = Math.Sqrt(quality / 100.0) * scaleFactor;

                int width = Math.Max(1, (int)(image.Width * scale));
                int height = Math.Max(1, (int)(image.Height * scale));

                image.Mutate(x => x.Resize(width, height));

                IImageFormat? format = image.Metadata.DecodedImageFormat;

                string extension;
                string filePath;

                if (format is JpegFormat)
                {
                    extension = ".jpg";
                    filePath = Path.Combine(directory, file.Name + extension);

                    await image.SaveAsJpegAsync(filePath, new JpegEncoder
                    {
                        Quality = quality
                    });
                }
                else if (format is PngFormat)
                {
                    extension = ".png";
                    filePath = Path.Combine(directory, file.Name + extension);

                    await image.SaveAsPngAsync(filePath, new PngEncoder
                    {
                        CompressionLevel = PngCompressionLevel.BestCompression
                    });
                }
                else if (format is WebpFormat)
                {
                    extension = ".webp";
                    filePath = Path.Combine(directory, file.Name + extension);

                    await image.SaveAsWebpAsync(filePath, new WebpEncoder
                    {
                        Quality = quality
                    });
                }
                else
                {
                    extension = file.Extension;
                    filePath = Path.Combine(directory, file.Name + extension);

                    await File.WriteAllBytesAsync(filePath, file.Data);
                }

                return new FileSaveResultDto().Ok(file.Name);
            }
            catch (UnknownImageFormatException)
            {
                return new FileSaveResultDto().Fail("INVALID_IMAGE");
            }
        }

        public async Task<GetFileDto?> GetCompressedImg(
            string projectName,
            string fileName,
            int quality = 80,
            float scaleReductionLevel = 125)
        {
            if (string.IsNullOrWhiteSpace(fileName))
                return null;

            string level1 = fileName.Substring(0, 2);
            string level2 = fileName.Substring(2, 2);
            string level3 = fileName.Substring(4, 2);

            string directory = Path.Combine(
                _storagePath,
                StringHelper.ToNormalizedKey(projectName),
                "_compressed",
                $"{quality}_{scaleReductionLevel}",
                level1,
                level2,
                level3);

            if (!Directory.Exists(directory))
                return null;

            string? filePath = Directory
                .EnumerateFiles(directory, fileName + ".*")
                .FirstOrDefault();

            if (filePath == null)
                return null;

            GetFileDto file = new GetFileDto
            {
                Name = fileName,
                Data = await File.ReadAllBytesAsync(filePath),
                Extension = Path.GetExtension(filePath),
            };

            file.ContentType = GetContentType(file);

            return file;
        }

    }
}
