Imports System.Collections.Generic
Imports Npgsql
Imports Xunit
Imports DataWarehouse.Api.Config

Namespace Config

    Public Class AppConfigurationTests

        Private Shared Function Build(vars As Dictionary(Of String, String)) As AppConfiguration
            Return AppConfiguration.FromEnvironment(
                Function(name) vars.GetValueOrDefault(name))
        End Function

        Private Shared Function WithPassword() As Dictionary(Of String, String)
            Return New Dictionary(Of String, String) From {{"PASSWORD_POSTGRES", "s3cret"}}
        End Function

        <Fact>
        Public Sub Defaults_AreApplied()
            Dim cfg = Build(WithPassword())

            Assert.Equal(8080, cfg.PortApp)
            Assert.Equal("localhost", cfg.HostPostgres)
            Assert.Equal(5432, cfg.PortPostgres)
            Assert.Equal("postgres", cfg.UserPostgres)
            Assert.Equal("data_warehouse", cfg.DbNamePostgres)
            Assert.Equal(SslMode.Require, cfg.SslModePostgres)
            Assert.Equal(6379, cfg.PortRedis)
            Assert.Equal(0, cfg.DbRedis)
            Assert.False(cfg.RedisEnabled)
        End Sub

        <Fact>
        Public Sub MissingPassword_Fails()
            Dim ex = Assert.Throws(Of ConfigurationException)(Sub() Build(New Dictionary(Of String, String)()))
            Assert.Equal("PASSWORD_POSTGRES is required", ex.Message)
        End Sub

        <Theory>
        <InlineData("0")>
        <InlineData("65536")>
        <InlineData("+80")>
        <InlineData("80a")>
        <InlineData(" 80")>
        <InlineData("99999999999")>
        Public Sub InvalidPort_FailsWithoutEchoingValue(raw As String)
            Dim vars = WithPassword()
            vars("PORT_APP") = raw

            Dim ex = Assert.Throws(Of ConfigurationException)(Sub() Build(vars))
            Assert.Equal("PORT_APP must be a port number between 1 and 65535", ex.Message)
        End Sub

        <Theory>
        <InlineData("disable", SslMode.Disable)>
        <InlineData("allow", SslMode.Allow)>
        <InlineData("prefer", SslMode.Prefer)>
        <InlineData("require", SslMode.Require)>
        <InlineData("verify-ca", SslMode.VerifyCA)>
        <InlineData("verify-full", SslMode.VerifyFull)>
        Public Sub SslMode_MapsLibpqNames(value As String, expected As SslMode)
            Dim vars = WithPassword()
            vars("SSLMODE_POSTGRES") = value

            Assert.Equal(expected, Build(vars).SslModePostgres)
        End Sub

        <Fact>
        Public Sub UnknownSslMode_Fails()
            Dim vars = WithPassword()
            vars("SSLMODE_POSTGRES") = "off"

            Dim ex = Assert.Throws(Of ConfigurationException)(Sub() Build(vars))
            Assert.Equal("SSLMODE_POSTGRES must be one of disable, allow, prefer, require, verify-ca, verify-full", ex.Message)
        End Sub

        <Fact>
        Public Sub NegativeRedisDb_Fails()
            Dim vars = WithPassword()
            vars("DB_REDIS") = "-1"

            Dim ex = Assert.Throws(Of ConfigurationException)(Sub() Build(vars))
            Assert.Equal("DB_REDIS must be a non-negative integer", ex.Message)
        End Sub

        <Fact>
        Public Sub HostRedis_EnablesRedis()
            Dim vars = WithPassword()
            vars("HOST_REDIS") = "redis"

            Assert.True(Build(vars).RedisEnabled)
        End Sub

    End Class

End Namespace
