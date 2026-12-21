
namespace Application.Interfaces
{
        public interface IImageStorageService {
            Task<string> SaveAsync(Stream image, string filename, string contentType, CancellationToken ct);
                }
    }
