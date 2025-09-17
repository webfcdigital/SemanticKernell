using Dapper;
using System.Data.SqlClient;

public class RelatorioRepository
{
    private readonly string _connectionString;

    public RelatorioRepository(IConfiguration config)
    {
        _connectionString = config.GetConnectionString("DefaultConnection");
    }

    public async Task<IEnumerable<dynamic>> ExecutarProcedureAsync(string procedure, object parametros)
    {
        using var conn = new SqlConnection(_connectionString);
        return await conn.QueryAsync(procedure, parametros, commandType: System.Data.CommandType.StoredProcedure);
    }
}
