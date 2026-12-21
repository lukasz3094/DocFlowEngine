using DocFlow.Application.Documents;

namespace DocFlow.Api.Endpoints;

public static class DocumentEndpoints
{
    public static void MapDocumentEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/documents").WithTags("Documents");

        group.MapPost("/", async (
            CreateDocumentRequest request,
            DocumentService documentService,
            HttpContext httpContext,
            CancellationToken ct) =>
        {
            if (string.IsNullOrWhiteSpace(request.FileName) || string.IsNullOrWhiteSpace(request.Content))
                return Results.BadRequest(new { Message = "FileName and Content are required." });

            string correlationId = httpContext.Request.Headers["X-Correlation-Id"].FirstOrDefault()
                ?? httpContext.TraceIdentifier;

            var (isDuplicate, documentId) = await documentService.CreateAsync(request, correlationId, ct);

            if (isDuplicate)
            {
                return Results.Conflict(new
                {
                    Message = "Document with identical content already exists.",
                    DocumentId = documentId
                });
            }

            return Results.Accepted(
                uri: $"/api/documents/{documentId}",
                value: new CreateDocumentResponse(documentId, "Pending"));
        });
    }
}
