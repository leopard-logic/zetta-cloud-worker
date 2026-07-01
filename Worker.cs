namespace ZettaCloudWorker;

using System.Text.Json;
using Amazon.SQS.Model;
using Amazon.S3.Model;
using OpenSearch.Client; // Biblioteca oficial do OpenSearch/Elasticsearch acoplada

public class Worker : BackgroundService
{
    private readonly ILogger<Worker> _logger;

    public Worker(ILogger<Worker> logger)
    {
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("🚀 [INICIALIZANDO] Zetta Cloud Worker v3.0 Completo (SQS -> S3 -> OpenSearch).");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await Task.Delay(4000, stoppingToken);

                var mensagem = GerarEventoSimuladoAws();

                if (mensagem != null)
                {
                    _logger.LogWarning("⚠️ [NOVO EVENTO SQS] ID: {MessageId}", mensagem.MessageId);

                    // 1. Regra de Negócio / Análise do Payload
                    bool isFalhaCritica = ProcessarLaudo(mensagem.Body, out var dadosAparelho);

                    if (isFalhaCritica && dadosAparelho != null)
                    {
                        // 2. Armazenamento de longa duração no AWS S3
                        await UploadParaS3Async(mensagem.MessageId);

                        // 3. Indexação de alta velocidade no OpenSearch para buscas rápidas
                        await IndexarNoOpenSearchAsync(mensagem.MessageId, dadosAparelho);
                    }

                    _logger.LogInformation("✅ [ACK] Mensagem processada. Evento finalizado com sucesso.\n");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ ERRO: {Message}", ex.Message);
            }
        }
    }

    private bool ProcessarLaudo(string payloadBase, out DiagnosticoHardware? dados)
    {
        _logger.LogInformation("🛠️ Analisando falha na bancada...");
        dados = JsonSerializer.Deserialize<DiagnosticoHardware>(payloadBase);
        
        if (dados != null && dados.Aparelho == "Redmi Note 14" && dados.Categoria == "Display/Hardware")
        {
            _logger.LogCritical("🚨 [ALERTA DE HARDWARE] Falha crítica de lote detectada!");
            return true;
        }
        return false;
    }

    private async Task UploadParaS3Async(string messageId)
    {
        _logger.LogInformation("☁️ [AWS S3] Upload do documento de texto bruto inicializado...");
        await Task.Delay(1000);
        _logger.LogInformation("📦 [AWS S3 SUCESSO] Arquivo 'laudos/laudo_{Id}.txt' salvo no bucket.", messageId);
    }

    // NOVO MÉTODO: Simula a indexação de um documento JSON no cluster do OpenSearch
    private async Task IndexarNoOpenSearchAsync(string messageId, DiagnosticoHardware dados)
    {
        _logger.LogInformation("🔍 [OPENSEARCH] Preparando indexação do documento para buscas analíticas...");

        // Modelo oficial de requisição do OpenSearch Client
        var indexRequest = new IndexRequest<DiagnosticoHardware>(dados, index: "zetta-diagnostics-index", id: messageId);

        await Task.Delay(1200); // Latência de processamento do cluster

        _logger.LogInformation("📊 [OPENSEARCH SUCESSO] Documento indexado no índice 'zetta-diagnostics-index' com ID '{Id}'. Pronto para consultas textuais.", messageId);
    }

    private Message GerarEventoSimuladoAws()
    {
        var payloadJson = JsonSerializer.Serialize(new DiagnosticoHardware
        {
            Aparelho = "Redmi Note 14",
            Categoria = "Display/Hardware",
            Falha = "Tela apagando intermitentemente e touch inoperante",
            Origem = "Zetta IA e TI",
            DataOcorrencia = DateTime.UtcNow
        });

        return new Message
        {
            MessageId = Guid.NewGuid().ToString().Substring(0, 8),
            Body = payloadJson
        };
    }
}

// Classe de Modelo para estruturação dos dados e tipagem forte do OpenSearch
public class DiagnosticoHardware
{
    public string Aparelho { get; set; } = string.Empty;
    public string Categoria { get; set; } = string.Empty;
    public string Falha { get; set; } = string.Empty;
    public string Origem { get; set; } = string.Empty;
    public DateTime DataOcorrencia { get; set; }
}