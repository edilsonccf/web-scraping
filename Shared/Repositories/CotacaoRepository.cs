using Microsoft.Data.Sqlite;
using Shared.Models;

namespace Shared.Repositories;

public class CotacaoRepository : ICotacaoRepository
{
    private readonly string _connectionString;

    public CotacaoRepository(string dbPath)
    {
        _connectionString = $"Data Source={dbPath}";
        Initialize();
    }

    private void Initialize()
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();

        var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            CREATE TABLE IF NOT EXISTS Cotacoes (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                DataColeta TEXT NOT NULL,
                ValorUsdBrl REAL NOT NULL
            );
        ";
        cmd.ExecuteNonQuery();
    }

    public async Task SaveAsync(Cotacao cotacao)
    {
        using var conn = new SqliteConnection(_connectionString);
        await conn.OpenAsync();

        var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            INSERT INTO Cotacoes (DataColeta, ValorUsdBrl)
            VALUES ($data, $valor);
        ";
        cmd.Parameters.AddWithValue("$data", cotacao.DataColeta.ToString("yyyy-MM-dd HH:mm:ss"));
        cmd.Parameters.AddWithValue("$valor", cotacao.ValorUsdBrl);

        await cmd.ExecuteNonQueryAsync();
    }

    public async Task<Cotacao?> GetLatestAsync()
    {
        using var conn = new SqliteConnection(_connectionString);
        await conn.OpenAsync();

        var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            SELECT Id, DataColeta, ValorUsdBrl
            FROM Cotacoes
            ORDER BY DataColeta DESC
            LIMIT 1;
        ";

        using var reader = await cmd.ExecuteReaderAsync();
        if (!reader.Read()) return null;

        return new Cotacao
        {
            Id = reader.GetInt32(0),
            DataColeta = DateTime.Parse(reader.GetString(1)),
            ValorUsdBrl = reader.GetDecimal(2)
        };
    }

    public async Task<Cotacao?> GetByDateAsync(DateTime date)
    {
        using var conn = new SqliteConnection(_connectionString);
        await conn.OpenAsync();

        var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            SELECT Id, DataColeta, ValorUsdBrl
            FROM Cotacoes
            WHERE DATE(DataColeta) = DATE($data)
            ORDER BY DataColeta DESC
            LIMIT 1;
        ";
        cmd.Parameters.AddWithValue("$data", date.ToString("yyyy-MM-dd"));

        using var reader = await cmd.ExecuteReaderAsync();
        if (!reader.Read()) return null;

        return new Cotacao
        {
            Id = reader.GetInt32(0),
            DataColeta = DateTime.Parse(reader.GetString(1)),
            ValorUsdBrl = reader.GetDecimal(2)
        };
    }
}
