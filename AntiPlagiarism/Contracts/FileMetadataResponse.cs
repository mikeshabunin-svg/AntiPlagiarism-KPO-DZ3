using System;

namespace AntiPlagiarism.FileStorage.Api.Contracts
{
    public sealed class FileMetadataResponse
    {
        public Guid FileId { get; init; }

        public string FileName { get; init; }

        public string RelativePath { get; init; }

        public long SizeBytes { get; init; }

        public string ContentType { get; init; }

        public DateTime UploadedAtUtc { get; init; }

        public string FileKind { get; init; }

        public FileMetadataResponse(
            Guid fileId,
            string fileName,
            string relativePath,
            long sizeBytes,
            string contentType,
            DateTime uploadedAtUtc,
            string fileKind)
        {
            FileId = fileId;
            FileName = fileName;
            RelativePath = relativePath;
            SizeBytes = sizeBytes;
            ContentType = contentType;
            UploadedAtUtc = uploadedAtUtc;
            FileKind = fileKind;
        }
    }
}
