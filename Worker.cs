namespace ZettaCloudWorker;

using System.Text.Json;
using Amazon.SQS.Model;
using Amazon.S3.Model;

public class Worker : BackgroundService
{
    private readonly ILogger<Worker> _logger;

    public Worker(ILogger<Worker> logger)
    {
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("🚀 [INICIALIZANDO] Zetta Cloud Worker v2.0 (SQS + S3).");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await Task.Delay(3000, stoppingToken);

                var mensagem = GerarEventoSimuladoAws();

                if (mensagem != null)
                {
                    _logger.LogWarning("⚠️ [NOVO EVENTO SQS] ID recebido: {MessageId}", mensagem.MessageId);

                    bool isFalhaCritica = ProcessarLaudo(mensagem.Body);

                    if (isFalhaCritica)
                    {
                        await UploadParaS3Async(mensagem.MessageId);
                    }

                    _logger.LogInformation("✅ [ACK] Mensagem processada e ciclo finalizado.\n");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ ERRO CRÍTICO no Loop Principal: {Message}", ex.Message);
            }
        }
    }

    private bool ProcessarLaudo(string payloadBase)
    {
        _logger.LogInformation("🛠️ Analisando falha na máquina...");

        if (payloadBase.Contains("Redmi Note 14") && payloadBase.Contains("Tela"))
        {
            _logger.LogCritical("🚨 [ALERTA DE HARDWARE] Tela de Redmi Note 14 identificada na Zetta.");
            return true;
        }
        return false;
    }

    private async Task UploadParaS3Async(string messageId)
    {
        _logger.LogInformation("☁️ [AWS S3] Iniciando comunicação com o Bucket de Storage...");
        
        string nomeArquivo = $"laudos/laudo_tecnico_{messageId}.txt";

        // Aqui está o segredo: simular o delay ANTES de montar objetos pesados
        await Task.Delay(1500);

        _logger.LogInformation("📦 [AWS S3 SUCESSO] Upload finalizado: '{NomeArquivo}'. Laudo seguro.", nomeArquivo);
    }

    private Message GerarEventoSimuladoAws()
    {
        var payloadJson = JsonSerializer.Serialize(new
        {
            Aparelho = "Redmi Note 14",
            Categoria = "Display/Hardware",
            Falha = "Tela apagando intermitentemente e touch inoperante",
            Origem = "Zetta IA e TI"
        });

        return new Message
        {
            MessageId = Guid.NewGuid().ToString().Substring(0, 8),
            ReceiptHandle = "AQEB" + Guid.NewGuid().ToString(),
            Body = payloadJson
        };
    }
}