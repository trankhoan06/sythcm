Imports System.Threading
Imports System.Threading.Tasks
Imports Microsoft.AspNetCore.Builder
Imports Microsoft.AspNetCore.Hosting
Imports Microsoft.Extensions.DependencyInjection
Imports Microsoft.Extensions.Hosting
Imports Npgsql
Imports StackExchange.Redis
Imports DataWarehouse.Api.Config
Imports DataWarehouse.Api.Pkg.Db
Imports DataWarehouse.Api.Pkg.Redis
Imports DataWarehouse.Api.Router

''' <summary>
''' Composition root: read config, open PostgreSQL/Redis, run the HTTP server.
''' Main is the only place that sets the exit code; every resource is opened and
''' closed inside RunAsync.
''' </summary>
Public Module Program

    ' Bounded server timeouts: the API has no streaming endpoints, so stuck
    ' clients must not pin connections.
    Private ReadOnly RequestHeadersTimeout As TimeSpan = TimeSpan.FromSeconds(5)
    Private ReadOnly KeepAliveTimeout As TimeSpan = TimeSpan.FromSeconds(90)
    Private ReadOnly ShutdownTimeout As TimeSpan = TimeSpan.FromSeconds(5)

    Public Function Main(args As String()) As Integer
        Try
            RunAsync(args).GetAwaiter().GetResult()
            Console.WriteLine($"{AppConfiguration.ServiceName} stopped")
            Return 0
        Catch ex As ConfigurationException
            ' Configuration errors name the variable, never its value.
            Console.Error.WriteLine($"load configuration: {ex.Message}")
            Return 1
        Catch ex As Exception
            Console.Error.WriteLine($"{AppConfiguration.ServiceName}: {ex.Message}")
            Return 1
        End Try
    End Function

    Private Async Function RunAsync(args As String()) As Task
        Dim cfg = AppConfiguration.Load()

        Dim dataSource As NpgsqlDataSource = Await PostgresProvider.ConnectAsync(cfg, CancellationToken.None)
        Dim redisMux As IConnectionMultiplexer = Nothing
        Try
            ' Redis is optional until a module needs the cache.
            If cfg.RedisEnabled Then
                redisMux = Await RedisProvider.ConnectAsync(cfg)
            Else
                Console.WriteLine("HOST_REDIS not set: Redis disabled")
            End If

            Dim builder = WebApplication.CreateBuilder(New WebApplicationOptions With {.Args = args})
            builder.WebHost.ConfigureKestrel(
                Sub(o)
                    o.AddServerHeader = False
                    o.Limits.RequestHeadersTimeout = RequestHeadersTimeout
                    o.Limits.KeepAliveTimeout = KeepAliveTimeout
                    o.ListenAnyIP(cfg.PortApp)
                End Sub)
            builder.Services.Configure(Of HostOptions)(Sub(o) o.ShutdownTimeout = ShutdownTimeout)

            builder.Services.AddSingleton(cfg)
            builder.Services.AddSingleton(dataSource)
            If redisMux IsNot Nothing Then builder.Services.AddSingleton(redisMux)
            AppRouter.AddServices(builder.Services)

            Dim app = builder.Build()
            AppRouter.Configure(app)

            Console.WriteLine($"{AppConfiguration.ServiceName} starting on port {cfg.PortApp}")
            ' RunAsync stops gracefully on SIGINT/SIGTERM; a busy port throws here.
            Await app.RunAsync()
        Finally
            ' Instances handed to AddSingleton are not disposed by the container.
            redisMux?.Dispose()
            dataSource.Dispose()
        End Try
    End Function

End Module
