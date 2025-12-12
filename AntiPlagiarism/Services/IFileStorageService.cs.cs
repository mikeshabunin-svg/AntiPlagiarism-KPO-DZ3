using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using AntiPlagiarism.FileStorage.Api.Models;
using Microsoft.AspNetCore.Http;

namespace AntiPlagiarism.FileStorage.Api.Services
{
    public interface IFileStorageService
    {
        Task<StoredFileMetadata> SaveFileAsync(
            IFormFile file,
            string fileKind,
            CancellationToken cancellationToken = default);

        Task<StoredFileMetadata?> GetFileMetadataAsync(
            Guid id,
            CancellationToken cancellationToken = default);

        Task<(StoredFileMetadata Metadata, Stream Stream)?> OpenFileReadAsync(
            Guid id,
            CancellationToken cancellationToken = default);
    }
}
