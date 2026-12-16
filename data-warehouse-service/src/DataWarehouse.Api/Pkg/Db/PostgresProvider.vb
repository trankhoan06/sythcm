Imports System.Threading
Imports System.Threading.Tasks
Imports Npgsql
Imports DataWarehouse.Api.Config

Namespace Pkg.Db

    ''' <summary>PostgreSQL connection pool (NpgsqlDataSource) for the service.</summary>
    Public Module PostgresProvider

        ''' <summary>
        ''' Builds the connection string with NpgsqlConnectionStringBuilder, which
        ''' quotes every value, so credentials with ';', '=' or quotes cannot inject
        ''' other keys. Sessions run in UTC.
        ''' </summary>
        Public Function BuildConnectionString(cfg As AppConfiguration) As String
            Dim b As New NpgsqlConnectionStringBuilder With {
                .Host = cfg.HostPostgres,
                .Port = cfg.PortPostgres,
                .Username = cfg.UserPostgres,
                .Password = cfg.PasswordPostgres,
                .Database = cfg.DbNamePostgres,
                .SslMode = cfg.SslModePostgres,
                .Timezone = "UTC",
                .ApplicationName = AppConfiguration.ServiceName
            }
            Return b.ConnectionString
        End Function

        ''' <summary>Creates the pool and opens one connection so a bad DB stops startup.</summary>
        Public Async Function ConnectAsync(cfg As AppConfiguration, ct As CancellationToken) As Task(Of NpgsqlDataSource)
            Dim dataSource = NpgsqlDataSource.Create(BuildConnectionString(cfg))
            Dim failure As Exception = Nothing
            Try
                Dim conn = Await dataSource.OpenConnectionAsync(ct)
                conn.Dispose()
            Catch ex As Exception
                failure = ex
            End Try

            If failure IsNot Nothing Then
                dataSource.Dispose()
                Throw New InvalidOperationException("connect PostgreSQL: " & failure.Message, failure)
            End If
            Return dataSource
        End Function

    End Module

End Namespace
