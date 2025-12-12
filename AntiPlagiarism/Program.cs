using System;
using System.Threading;
using AntiPlagiarism.FileStorage.Api.Contracts;
using AntiPlagiarism.FileStorage.Api.Services;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddSingleton<IFileStorageService, LocalFileStorageService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// POST /files - upload file
app.MapPost("/files", async (
    HttpRequest request,
    IFileStorageService storage,
    CancellationToken cancellationToken) =>
{
    if (!request.HasFormContentType)
    {
        return Results.BadRequest("Content-Type must be multipart/form-data.");
    }

    var form = await request.ReadFormAsync(cancellationToken);
    var file = form.Files.GetFile("file");
    if (file is null)
    {
        return Results.BadRequest("Form file field 'file' is required.");
    }

    var fileKind = form["fileKind"].ToString();
    if (string.IsNullOrWhiteSpace(fileKind))
    {
        fileKind = "Work";
    }

    try
    {
        var metadata = await storage.SaveFileAsync(file, fileKind, cancellationToken);

        var response = new UploadFileResponse(
            metadata.Id,
            metadata.FileName,
            metadata.SizeBytes,
            metadata.ContentType,
            metadata.FileKind,
            metadata.UploadedAtUtc);

        return Results.Ok(response);
    }
    catch (Exception ex)
    {
        return Results.Problem(
            title: "Failed to save file.",
            detail: ex.Message,
            statusCode: StatusCodes.Status500InternalServerError);
    }
})
.WithName("UploadFile")
.Produces<UploadFileResponse>(StatusCodes.Status200OK)
.Produces(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError);

// GET /files/{id}/metadata
app.MapGet("/files/{id:guid}/metadata", async (
    Guid id,
    IFileStorageService storage,
    CancellationToken cancellationToken) =>
{
    var metadata = await storage.GetFileMetadataAsync(id, cancellationToken);
    if (metadata is null)
    {
        return Results.NotFound();
    }

    var response = new FileMetadataResponse(
        metadata.Id,
        metadata.FileName,
        metadata.RelativePath,
        metadata.SizeBytes,
        metadata.ContentType,
        metadata.UploadedAtUtc,
        metadata.FileKind);

    return Results.Ok(response);
})
.WithName("GetFileMetadata")
.Produces<FileMetadataResponse>(StatusCodes.Status200OK)
.Produces(StatusCodes.Status404NotFound);

// GET /files/{id} - download file
app.MapGet("/files/{id:guid}", async (
    Guid id,
    IFileStorageService storage,
    CancellationToken cancellationToken) =>
{
    var result = await storage.OpenFileReadAsync(id, cancellationToken);
    if (result is null)
    {
        return Results.NotFound();
    }

    var (metadata, stream) = result.Value;

    return Results.File(
        stream,
        contentType: metadata.ContentType,
        fileDownloadName: metadata.FileName);
})
.WithName("DownloadFile")
.Produces(StatusCodes.Status200OK)
.Produces(StatusCodes.Status404NotFound);

app.Run();
