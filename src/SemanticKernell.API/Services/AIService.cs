using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.Connectors.OpenAI;

public class AiService
{
    private readonly Kernel _kernel;

    public AiService(IConfiguration config)
    {
        _kernel = Kernel.CreateBuilder()
            .AddOpenAIChatCompletion(
                modelId: config["OpenAI:Model"],   // ex: "gpt-4o-mini"
                apiKey: config["OpenAI:ApiKey"])
            .Build();
    }

    public async Task<string> ResumirRelatorioAsync(IEnumerable<dynamic> dados)
    {
        // Serializa os dados em JSON
        var json = System.Text.Json.JsonSerializer.Serialize(dados);

        // Prompt semântico
        var prompt = $@"
Você é um analista de dados. Resuma os seguintes registros em linguagem natural,
destacando pontos importantes, tendências e possíveis anomalias.

Dados:
{json}";

        var chat = _kernel.GetRequiredService<IChatCompletionService>();
        var resposta = await chat.GetChatMessageContentAsync(prompt);

        return resposta.Content ?? string.Empty;
    }
}
