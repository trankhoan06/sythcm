Imports System.Collections.Generic
Imports System.Globalization
Imports Npgsql

Namespace Config

    ''' <summary>
    ''' Raised for invalid configuration. The message names the variable, never
    ''' its value, so it is safe to log.
    ''' </summary>
    Public NotInheritable Class ConfigurationException
        Inherits Exception

        Public Sub New(message As String)
            MyBase.New(message)
        End Sub
    End Class

    ''' <summary>
    ''' Service runtime settings from the environment, with an optional .env file
    ''' for LOCAL. PASSWORD_POSTGRES has no default: a missing secret must stop
    ''' startup, not fall back to a known value. SSLMODE_POSTGRES defaults to
    ''' require; only LOCAL sets it to disable.
    ''' </summary>
    Public NotInheritable Class AppConfiguration

        ''' <summary>Reported by /health, logs and as the DB/Redis client name.</summary>
        Public Const ServiceName As String = "data-warehouse-service"

        Public Property PortApp As Integer

        Public Property HostPostgres As String
        Public Property PortPostgres As Integer
        Public Property UserPostgres As String
        Public Property PasswordPostgres As String
        Public Property DbNamePostgres As String
        Public Property SslModePostgres As SslMode

        ''' <summary>Empty HOST_REDIS disables Redis.</summary>
        Public Property HostRedis As String
        Public Property PortRedis As Integer
        Public Property PasswordRedis As String
        Public Property DbRedis As Integer

        ''' <summary>libpq sslmode names accepted in SSLMODE_POSTGRES.</summary>
        Public Shared ReadOnly SslModes As IReadOnlyDictionary(Of String, SslMode) =
            New Dictionary(Of String, SslMode) From {
                {"disable", SslMode.Disable},
                {"allow", SslMode.Allow},
                {"prefer", SslMode.Prefer},
                {"require", SslMode.Require},
                {"verify-ca", SslMode.VerifyCA},
                {"verify-full", SslMode.VerifyFull}
            }

        Public ReadOnly Property RedisEnabled As Boolean
            Get
                Return Not String.IsNullOrEmpty(HostRedis)
            End Get
        End Property

        ''' <summary>
        ''' Reads envFile when present, then the process environment.
        ''' </summary>
        Public Shared Function Load(Optional envFile As String = ".env") As AppConfiguration
            If Not DotEnv.Load(envFile) Then
                Console.WriteLine("No .env file found, using system environment variables and defaults")
            End If
            Return FromEnvironment(Function(name) Environment.GetEnvironmentVariable(name))
        End Function

        ''' <summary>Builds and validates the configuration from a variable lookup.</summary>
        Public Shared Function FromEnvironment(getVar As Func(Of String, String)) As AppConfiguration
            Dim value = Function(name As String, fallback As String) As String
                            Dim v = getVar(name)
                            Return If(String.IsNullOrEmpty(v), fallback, v)
                        End Function

            Dim password = value("PASSWORD_POSTGRES", "")
            If password.Length = 0 Then
                Throw New ConfigurationException("PASSWORD_POSTGRES is required")
            End If

            Dim sslMode As SslMode
            If Not SslModes.TryGetValue(value("SSLMODE_POSTGRES", "require"), sslMode) Then
                Throw New ConfigurationException(
                    "SSLMODE_POSTGRES must be one of " & String.Join(", ", SslModes.Keys))
            End If

            Return New AppConfiguration With {
                .PortApp = ParsePort("PORT_APP", value("PORT_APP", "8080")),
                .HostPostgres = value("HOST_POSTGRES", "localhost"),
                .PortPostgres = ParsePort("PORT_POSTGRES", value("PORT_POSTGRES", "5432")),
                .UserPostgres = value("USER_POSTGRES", "postgres"),
                .PasswordPostgres = password,
                .DbNamePostgres = value("DB_POSTGRES", "data_warehouse"),
                .SslModePostgres = sslMode,
                .HostRedis = value("HOST_REDIS", ""),
                .PortRedis = ParsePort("PORT_REDIS", value("PORT_REDIS", "6379")),
                .PasswordRedis = value("PASSWORD_REDIS", ""),
                .DbRedis = ParseNonNegative("DB_REDIS", value("DB_REDIS", "0"))
            }
        End Function

        ''' <summary>A port in 1..65535; 0 would bind a random port.</summary>
        Private Shared Function ParsePort(name As String, raw As String) As Integer
            Dim port As Integer
            If Not TryParseDigits(raw, port) OrElse port < 1 OrElse port > 65535 Then
                Throw New ConfigurationException($"{name} must be a port number between 1 and 65535")
            End If
            Return port
        End Function

        Private Shared Function ParseNonNegative(name As String, raw As String) As Integer
            Dim n As Integer
            If Not TryParseDigits(raw, n) Then
                Throw New ConfigurationException($"{name} must be a non-negative integer")
            End If
            Return n
        End Function

        ''' <summary>NumberStyles.None: plain ASCII digits only, no sign or whitespace.</summary>
        Private Shared Function TryParseDigits(raw As String, ByRef result As Integer) As Boolean
            Return Integer.TryParse(raw, NumberStyles.None, CultureInfo.InvariantCulture, result)
        End Function

    End Class

End Namespace
