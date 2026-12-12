using Projects;

var builder = DistributedApplication.CreateBuilder(args);
var mongo = builder.AddMongoDB("smarthome-mongo")
    .WithImage("mongo:7")
    .WithDataBindMount("data/mongo")
    .WithLifetime(ContainerLifetime.Persistent);

var rabbitUser = builder.AddParameter("rabbit-user", value: "guest");
var rabbitPassword = builder.AddParameter("rabbit-password", value: "ZdMVWXxa15bVpxMpNesbyt", secret: true);
var rabbitmq = builder.AddRabbitMQ("smarthome-mqtt", rabbitUser, rabbitPassword)
    .WithDataBindMount("data/rabbitmq")
    .WithBindMount("devops/rabbitmq/enabled_plugins", "/etc/rabbitmq/enabled_plugins")
    .WithManagementPlugin()
    .WithEndpoint(port: 1883, targetPort: 1883, scheme:"mqtt")  // MQTT standard port
    .WithLifetime(ContainerLifetime.Persistent);

var apiKey = builder.AddParameter("apiKey", secret: true, value: "key");
var ambientcollector = builder.AddDotnetProject("ambientcollector", "../../src-docker/Smarthome.AmbientCollector.Api")
    .WaitFor(mongo)
    .WaitFor(rabbitmq)
    .WithReference(mongo)
    .WithEnvironment("ConnectionStrings__smarthome-mqtt", "mqtt://guest:ZdMVWXxa15bVpxMpNesbyt@localhost:1883")
    .WithEnvironment("WeatherApi__EndpointRealtime", "https://api.tomorrow.io/v4/weather/realtime")
    .WithEnvironment("WeatherApi__EndpointForecast", "https://api.tomorrow.io/v4/weather/forecast")
    .WithEnvironment("WeatherApi__ApiKey", apiKey)
    .WithEnvironment("WeatherApi__RefreshIntervalInMinutes", "5");

builder.Build().Run();