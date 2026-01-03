using Npgsql;
using Pgvector;

namespace RAGAIApp.Services;

public class VectorStoreService
{
    private readonly NpgsqlDataSource _dataSource;

    public VectorStoreService(NpgsqlDataSource dataSource)
    {
        _dataSource = dataSource;
    }

    public async Task InsertDocumentAsync(string content, float[] embedding)
    {
        
        await using var conn = await _dataSource.OpenConnectionAsync();

        await using var cmd = new NpgsqlCommand(@"
            INSERT INTO documents (content, embedding)
            VALUES (@content, @embedding)
        ", conn);

        cmd.Parameters.AddWithValue("content", content);
        cmd.Parameters.AddWithValue("embedding", new Vector(embedding));

        await cmd.ExecuteNonQueryAsync();
    }

    public async Task<List<(string content, double distance)>> SearchAsync(float[] queryEmbedding, int limit = 5)
    {
        var results = new List<(string, double)>();
        await using var conn = await _dataSource.OpenConnectionAsync();

        await using var cmd = new NpgsqlCommand(@"
            SELECT content, embedding <-> @embedding AS distance
            FROM documents
            ORDER BY embedding <-> @embedding
            LIMIT @limit
        ", conn);

        cmd.Parameters.AddWithValue("embedding", new Vector(queryEmbedding));
        cmd.Parameters.AddWithValue("limit", limit);

        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            var content = reader.GetString(0);
            var distance = reader.GetDouble(1);
            results.Add((content, distance));
        }

        return results;
    }
}