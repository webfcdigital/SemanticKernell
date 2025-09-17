[ApiController]
[Route("api/[controller]")]
public class RelatorioController : ControllerBase
{
    private readonly RelatorioService _service;

    public RelatorioController(RelatorioService service)
    {
        _service = service;
    }

    [HttpGet("resumo")]
    public async Task<IActionResult> GetResumo([FromQuery] DateTime inicio, [FromQuery] DateTime fim)
    {
        var resumo = await _service.GerarResumoAsync(new { Inicio = inicio, Fim = fim });
        return Ok(new { Resumo = resumo });
    }
}
