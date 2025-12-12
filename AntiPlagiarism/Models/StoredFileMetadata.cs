using System;

namespace AntiPlagiarism.FileStorage.Api.Models
{
    public sealed class StoredFileMetadata
    {
        public Guid Id { get; init; }

        public string FileName { get; init; }

        public string RelativePath { get; init; }

        public long SizeBytes { get; init; }

        public string ContentType { get; init; }

        public DateTime UploadedAtUtc { get; init; }

        public string FileKind { get; init; }

        public StoredFileMetadata(
            Guid id,
            string fileName,
            string relativePath,
            long sizeBytes,
            string contentType,
            DateTime uploadedAtUtc,
            string fileKind)
        {
            Id = id;
            FileName = fileName;
            RelativePath = relativePath;
            SizeBytes = sizeBytes;
            ContentType = contentType;
            UploadedAtUtc = uploadedAtUtc;
            FileKind = fileKind;
        }
    }
}
