using Amazon.Runtime;
using Amazon.SimpleNotificationService;
using Amazon.SQS;
using SunShop.Grpc.Orders.Data;
using SunShop.Grpc.Orders.Models;

namespace SunShop.Grpc.Orders.MessageBrokerIngress;

public class OrderProcessingQueue : Microsoft.Extensions.Hosting.BackgroundService
{
    private readonly ILogger<OrderProcessingQueue> _logger;    
    private readonly IServiceScopeFactory _scopeFactory;

    public OrderProcessingQueue(ILogger<OrderProcessingQueue> logger, IServiceScopeFactory scopeFactory)
    {
        _logger = logger;
        _scopeFactory = scopeFactory;
    }

    // Configuración de LocalStack
    private const string LocalStackUrl = "http://sunshop-localstack-aws:4566";
    private const string Region = "us-east-1";
      

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                // URLs de recursos
                const string OrderQueueUrl = "http://sunshop-localstack-aws:4566/000000000000/order-processing-queue";
                string queueName = "order-processing-queue";
                // Configurar clientes AWS para LocalStack
                var sqsClient = CreateSqsClient();
                var snsClient = CreateSnsClient();

                Console.WriteLine();
                Console.WriteLine("─────────────────────────────────────────");
                Console.WriteLine($"📥 RECIBIR MENSAJES DE COLA A: {queueName}");
                Console.WriteLine("─────────────────────────────────────────");
                
                var request = new Amazon.SQS.Model.ReceiveMessageRequest
                {
                    QueueUrl = OrderQueueUrl,
                    MaxNumberOfMessages = 5,
                    WaitTimeSeconds = 5,
                    MessageAttributeNames = new List<string> { "All" },
                    MessageSystemAttributeNames = new List<string> { "All" }
                };

                var response = await sqsClient.ReceiveMessageAsync(request, stoppingToken);

                if (response.Messages.Count == 0)
                {
                    Console.WriteLine("⚠️  No hay mensajes en la cola");
                    await Task.Delay(1000, stoppingToken);
                    continue;
                }

                Console.WriteLine($"✓ Se recibieron {response.Messages.Count} mensaje(s):");
                Console.WriteLine();

                foreach (var message in response.Messages)
                {
                    Console.WriteLine($"─── Mensaje ID: {message.MessageId} ───");
                    Console.WriteLine($"Body: {message.Body}");

                    if (message.MessageAttributes.Any())
                    {
                        Console.WriteLine("Atributos:");
                        foreach (var attr in message.MessageAttributes)
                        {
                            Console.WriteLine($"  • {attr.Key}: {attr.Value.StringValue}");
                        }
                    }

                    Console.WriteLine("✓ Procesando mensaje...");
                    await Task.Delay(500, stoppingToken);

                    //var pedido = JsonSerializer.Deserialize<OrderCreatedEvent>(message.Body)!;

                    await ProcesarMensajeAsync(message.MessageId, stoppingToken);

                    await sqsClient.DeleteMessageAsync(new Amazon.SQS.Model.DeleteMessageRequest
                    {
                        QueueUrl = OrderQueueUrl,
                        ReceiptHandle = message.ReceiptHandle
                    }, stoppingToken);

                    Console.WriteLine("✓ Mensaje eliminado de la cola");
                    Console.WriteLine();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error: {ex.Message}");
                await Task.Delay(1000, stoppingToken);
            }
        }
    }

    private Task ProcesarMensajeAsync(string MessageId, CancellationToken ct )
    {
        using var scope = _scopeFactory.CreateScope();

        var db = scope.ServiceProvider.GetRequiredService<OrderDbContext>();
                

        bool ExisteElMensaje = db.ProcessedMessages.Any(pm => pm.MessageId == MessageId);

        if (ExisteElMensaje)
        {
            Console.WriteLine($"Mensaje Existente con Id: {MessageId} ya está procesado.");
        }
        else
        {
            Console.WriteLine($"Procesando Mensaje Nuevo con ID: {MessageId}");

            db.ProcessedMessages.Add(new ProcessedMessages { MessageId = MessageId });

            db.SaveChanges();

            Console.WriteLine($"Mensaje con ID: {MessageId} fue procesado exitosamente.");
        }

        return Task.CompletedTask;
    }

    #region Métodos de Configuración de Clientes AWS para LocalStack
    private static AmazonSQSClient CreateSqsClient()
    {
        var config = new AmazonSQSConfig
        {
            ServiceURL = LocalStackUrl,
            AuthenticationRegion = Region
        };

        var credentials = new BasicAWSCredentials("test", "test");
        return new AmazonSQSClient(credentials, config);
    }

    private static AmazonSimpleNotificationServiceClient CreateSnsClient()
    {
        var config = new Amazon.SimpleNotificationService.AmazonSimpleNotificationServiceConfig
        {
            ServiceURL = LocalStackUrl,
            AuthenticationRegion = Region
        };

        var credentials = new BasicAWSCredentials("test", "test");
        return new AmazonSimpleNotificationServiceClient(credentials, config);
    }

   
    #endregion

}
