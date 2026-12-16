Imports Npgsql
Imports Xunit
Imports DataWarehouse.Api.Config
Imports DataWarehouse.Api.Pkg.Db

Namespace Pkg

    Public Class PostgresProviderTests

        <Fact>
        Public Sub ConnectionString_QuotesCredentials()
            Dim cfg As New AppConfiguration With {
                .HostPostgres = "localhost",
                .PortPostgres = 5432,
                .UserPostgres = "app",
                .PasswordPostgres = "p;w'd=Host=evil",
                .DbNamePostgres = "data_warehouse",
                .SslModePostgres = SslMode.Disable
            }

            Dim parsed As New NpgsqlConnectionStringBuilder(PostgresProvider.BuildConnectionString(cfg))

            Assert.Equal("localhost", parsed.Host)
            Assert.Equal("p;w'd=Host=evil", parsed.Password)
            Assert.Equal(SslMode.Disable, parsed.SslMode)
            Assert.Equal("UTC", parsed.Timezone)
            Assert.Equal(AppConfiguration.ServiceName, parsed.ApplicationName)
        End Sub

    End Class

End Namespace
