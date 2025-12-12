using System;
using System.Collections.Concurrent;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using AntiPlagiarism.FileStorage.Api.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;

namespace AntiPlagiarism.FileStorage.Api.Services
{
    public sealed class LocalFileStorageService : IFileStorageService
    {
        private readonly string _rootPath;
        private readonly ConcurrentDictionary<Guid, StoredFileMetadata> _files = new();

        public LocalFileStorageService(IConfiguration configuration)
        {
            var rootPath = configuration["FileStorage:RootPath"];
            if (string.IsNullOrWhiteSpace(rootPath))
            {
                rootPath = Path.Combine(AppContext.BaseDirectory, "data", "files");
            }

            _rootPath = rootPath;
            Directory.CreateDirectory(_rootPath);
        }

        public async Task<StoredFileMetadata> SaveFileAsync(
            IFormFile file,
            string fileKind,
            CancellationToken cancellationToken = default)
        {
            if (file.Length <= 0)
            {
                throw new InvalidOperationException("File is empty.");
            }

            var id = Guid.NewGuid();

            var extension = Path.GetExtension(file.FileName);
            var storedFileName = id.ToString("N") + extension;
            var relativePath = storedFileName;
            var fullPath = Path.Combine(_rootPath, storedFileName);

            await using (var targetStream = new FileStream(
                           fullPath,
                           FileMode.CreateNew,
                           FileAccess.Write,
                           FileShare.None))
            {
                await file.CopyToAsync(targetStream, cancellationToken);
            }

            var metadata = new StoredFileMetadata(
                id,
                file.FileName,
                relativePath,
                file.Length,
                string.IsNullOrWhiteSpace(file.ContentType)
                    ? "application/octet-stream"
                    : file.ContentType,
                DateTime.UtcNow,
                fileKind);

            _files[id] = metadata;
            return metadata;
        }

        public Task<StoredFileMetadata?> GetFileMetadataAsync(
            Guid id,
            CancellationToken cancellationToken = default)
        {
            _files.TryGetValue(id, out var metadata);
            return Task.FromResult<StoredFileMetadata?>(metadata);
        }

        public Task<(StoredFileMetadata Metadata, Stream Stream)?> OpenFileReadAsync(
            Guid id,
            CancellationToken cancellationToken = default)
        {
            if (!_files.TryGetValue(id, out var metadata))
            {
                return Task.FromResult<(StoredFileMetadata, Stream)?>(null);
            }

            var fullPath = Path.Combine(_rootPath, metadata.RelativePath);
            if (!File.Exists(fullPath))
            {
                return Task.FromResult<(StoredFileMetadata, Stream)?>(null);
            }

            Stream stream = new FileStream(
                fullPath,
                FileMode.Open,
                FileAccess.Read,
                FileShare.Read);

            return Task.FromResult<(StoredFileMetadata, Stream)?>(new(metadata, stream));
        }
    }
}
