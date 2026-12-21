using Application.Common.Exceptions;
using Application.Interfaces;
using Microsoft.AspNetCore.Hosting;
namespace Infrastructure.Services
{
    public class ImageStorageService: IImageStorageService
    {
        private readonly IWebHostEnvironment _environment;
        public ImageStorageService(IWebHostEnvironment environment) {
            _environment= environment;
        }
        public async Task<string> SaveAsync(Stream image, string filename, string contentType, CancellationToken ct)
        {
            try
            {
                var extension = Path.GetExtension(filename);
                var newFileName = $"{Guid.NewGuid()}{extension}";
                var webRootPath = _environment.WebRootPath
                ?? Path.Combine(_environment.ContentRootPath, "wwwroot");
                var folder = Path.Combine(webRootPath, "uploads", "subastas");
                Directory.CreateDirectory(folder);

                var path = Path.Combine(folder, newFileName);
                await using var fileStream = new FileStream(path, FileMode.Create);

                await image.CopyToAsync(fileStream, ct);

                return $"/uploads/subastas/{newFileName}";
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch(Exception ex) when (ex is IOException|| ex is UnauthorizedAccessException || ex is ArgumentException || ex is NotSupportedException)
            {
                throw new ImageStorageException("No se pudo realizar la carga de la imagen de la subasta", ex);
            }
            
        }
    }

}

