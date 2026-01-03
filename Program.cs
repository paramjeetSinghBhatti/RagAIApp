using Npgsql;
using RAGAIApp.Providers.OllamaClientProvider;
using RAGAIApp.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.Configure<OpenAISettings>(
    builder.Configuration.GetSection("OpenAI"));

// VectorStoreService depends on a NpgsqlDataSource with vector support
var connectionString = builder.Configuration.GetConnectionString("Pg");

// Build NpgsqlDataSource with vector support
var dataSourceBuilder = new NpgsqlDataSourceBuilder(connectionString);
dataSourceBuilder.UseVector(); // Enables pgvector support
var dataSource = dataSourceBuilder.Build();

// Register with DI
builder.Services.AddSingleton<NpgsqlDataSource>(dataSource);

builder.Services.AddSingleton<EmbeddingService>();
builder.Services.AddSingleton<VectorStoreService>();
builder.Services.AddSingleton<RagService>();
builder.Services.AddSingleton<IOpenAIClientProvider, OpenAIClientProvider>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapPost("/rag/ingest", async (string text, EmbeddingService emb, VectorStoreService store) =>
{
    var vector = await emb.CreateEmbeddingAsync(text);
    await store.InsertDocumentAsync(text, vector);

    return Results.Ok("Document stored.");
});

app.MapPost("/rag/ask", async (string question, RagService rag) =>
{
    var answer = await rag.AskAsync(question);
    return Results.Ok(answer);
});



app.Run();