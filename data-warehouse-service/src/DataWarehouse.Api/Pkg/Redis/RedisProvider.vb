Imports System.Threading.Tasks
Imports StackExchange.Redis
Imports DataWarehouse.Api.Config

Namespace Pkg.Redis

    ''' <summary>Redis connection, only dialled when HOST_REDIS is set.</summary>
    Public Module RedisProvider

        Public Function BuildOptions(cfg As AppConfiguration) As ConfigurationOptions
            Dim opts As New ConfigurationOptions With {
                .Password = If(cfg.PasswordRedis.Length = 0, Nothing, cfg.PasswordRedis),
                .DefaultDatabase = cfg.DbRedis,
                .AbortOnConnectFail = True,
                .ConnectRetry = 3,
                .ClientName = AppConfiguration.ServiceName
            }
            opts.EndPoints.Add(cfg.HostRedis, cfg.PortRedis)
            Return opts
        End Function

        ''' <summary>Connects and pings so an unreachable Redis stops startup.</summary>
        Public Async Function ConnectAsync(cfg As AppConfiguration) As Task(Of IConnectionMultiplexer)
            Dim mux = Await ConnectionMultiplexer.ConnectAsync(BuildOptions(cfg))
            Dim failure As Exception = Nothing
            Try
                Await mux.GetDatabase().PingAsync()
            Catch ex As Exception
                failure = ex
            End Try
            If failure IsNot Nothing Then
                mux.Dispose()
                Throw New InvalidOperationException("connect Redis: " & failure.Message, failure)
            End If
            Return mux
        End Function

    End Module

End Namespace
