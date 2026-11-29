using System.Text.Json;
using BuildingControl.Web.Models;
using Microsoft.Extensions.Options;
using MQTTnet;

namespace BuildingControl.Web.Services
{
    public sealed class MqttListener : BackgroundService
    {
        private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

        private readonly LiveValuesCache _cache;
        private readonly MqttSettings _settings;
        private readonly ILogger<MqttListener> _logger;

        public MqttListener(LiveValuesCache cache, IOptions<MqttSettings> settings, ILogger<MqttListener> logger)
        {
            _cache = cache;
            _settings = settings.Value;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            var factory = new MqttClientFactory();
            using IMqttClient client = factory.CreateMqttClient();
            client.ApplicationMessageReceivedAsync += OnMessageReceivedAsync;

            MqttClientOptions options = new MqttClientOptionsBuilder()
                .WithTcpServer(_settings.Host, _settings.Port)
                .Build();

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    if (!client.IsConnected)
                    {
                        await client.ConnectAsync(options, stoppingToken);
                        await client.SubscribeAsync(factory.CreateSubscribeOptionsBuilder()
                            .WithTopicFilter(_settings.TopicFilter)
                            .Build(), stoppingToken);
                        _logger.LogInformation("Підключено до MQTT {Host}:{Port}, підписка на {Filter}",
                            _settings.Host, _settings.Port, _settings.TopicFilter);
                    }
                    await Task.Delay(5000, stoppingToken);
                }
                catch (OperationCanceledException)
                {
                    break;
                }
                catch (Exception ex)
                {
                    _logger.LogWarning("MQTT-брокер недоступний: {Message}. Повтор через 5 с", ex.Message);
                    await Task.Delay(5000, stoppingToken);
                }
            }
        }

        private Task OnMessageReceivedAsync(MqttApplicationMessageReceivedEventArgs e)
        {
            string json = e.ApplicationMessage.ConvertPayloadToString();
            try
            {
                MqttPayload? p = JsonSerializer.Deserialize<MqttPayload>(json, JsonOptions);
                if (p is not null)
                {
                    _cache.Update(new SensorReading
                    {
                        Topic = e.ApplicationMessage.Topic,
                        Value = p.Value.Clone(),
                        Unit = p.Unit,
                        MeasuredAtUtc = p.MeasuredAtUtc
                    });
                }
            }
            catch (JsonException ex)
            {
                _logger.LogWarning("Некоректне повідомлення у {Topic}: {Message}", e.ApplicationMessage.Topic, ex.Message);
            }
            return Task.CompletedTask;
        }
    }
}
