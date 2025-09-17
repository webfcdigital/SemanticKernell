public class RelatorioService
{
    private readonly RelatorioRepository _repo;
    private readonly AiService _ai;

    public RelatorioService(RelatorioRepository repo, AiService ai)
    {
        _repo = repo;
        _ai = ai;
    }

    public async Task<string> GerarResumoAsync(object parametros)
    {
        var dados = await _repo.ExecutarProcedureAsync("sp_MeuRelatorio", parametros);

        if (!dados.Any())
            return "Nenhum registro encontrado.";

        return await _ai.ResumirRelatorioAsync(dados);
    }
}
