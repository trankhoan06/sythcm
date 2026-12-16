Imports System.IO
Imports Xunit
Imports DataWarehouse.Api.Config

Namespace Config

    Public Class DotEnvTests

        <Fact>
        Public Sub Parse_ReadsCommentsQuotesAndExport()
            Dim content = String.Join(vbLf,
                "# comment",
                "",
                "PORT_APP=9090",
                "export HOST_POSTGRES=db",
                "PASSWORD_POSTGRES=""p a#ss""",
                "USER_POSTGRES='app'",
                "DB_POSTGRES=dw # inline comment",
                "HOST_REDIS=",
                "PASSWORD_REDIS=""r p"" # local only",
                "DB_REDIS='3'   ",
                "HOST_REDIS_EMPTY= # leave empty to disable")

            Dim vars = DotEnv.Parse(content)

            Assert.Equal("9090", vars("PORT_APP"))
            Assert.Equal("db", vars("HOST_POSTGRES"))
            Assert.Equal("p a#ss", vars("PASSWORD_POSTGRES"))
            Assert.Equal("app", vars("USER_POSTGRES"))
            Assert.Equal("dw", vars("DB_POSTGRES"))
            Assert.Equal("", vars("HOST_REDIS"))
            Assert.Equal("r p", vars("PASSWORD_REDIS"))
            Assert.Equal("3", vars("DB_REDIS"))
            Assert.Equal("", vars("HOST_REDIS_EMPTY"))
        End Sub

        <Theory>
        <InlineData("NO_EQUALS_SIGN")>
        <InlineData("=value")>
        <InlineData("BAD-KEY=x")>
        <InlineData("PASSWORD_POSTGRES=""unterminated")>
        <InlineData("PASSWORD_POSTGRES=""a""b")>
        Public Sub Parse_MalformedLine_FailsWithoutEchoingIt(line As String)
            Dim ex = Assert.Throws(Of ConfigurationException)(Sub() DotEnv.Parse(line))
            Assert.Equal("invalid .env", ex.Message)
        End Sub

        <Fact>
        Public Sub Load_MissingFile_ReturnsFalse()
            Assert.False(DotEnv.Load(Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N") & ".env")))
        End Sub

        <Fact>
        Public Sub Load_DoesNotOverrideProcessEnvironment()
            Dim key = "DW_TEST_" & Guid.NewGuid().ToString("N").ToUpperInvariant()
            Dim file = Path.GetTempFileName()
            Try
                IO.File.WriteAllText(file, key & "=from_file")
                Environment.SetEnvironmentVariable(key, "from_env")

                Assert.True(DotEnv.Load(file))
                Assert.Equal("from_env", Environment.GetEnvironmentVariable(key))
            Finally
                Environment.SetEnvironmentVariable(key, Nothing)
                IO.File.Delete(file)
            End Try
        End Sub

    End Class

End Namespace
