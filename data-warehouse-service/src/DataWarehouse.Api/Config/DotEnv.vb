Imports System.Collections.Generic
Imports System.IO

Namespace Config

    ''' <summary>
    ''' Minimal .env reader for LOCAL development. Supports KEY=VALUE, blank lines,
    ''' # comments, an optional "export " prefix and single/double quoted values.
    ''' Errors never quote the offending line: it can hold a secret.
    ''' </summary>
    Public Module DotEnv

        ''' <summary>
        ''' Parses .env content. Throws ConfigurationException("invalid .env") on a
        ''' malformed line, without the line content.
        ''' </summary>
        Public Function Parse(content As String) As IReadOnlyDictionary(Of String, String)
            Dim result As New Dictionary(Of String, String)(StringComparer.Ordinal)
            Dim lines = content.Replace(vbCrLf, vbLf).Split(ChrW(10))
            For Each rawLine In lines
                Dim line = rawLine.Trim()
                If line.Length = 0 OrElse line.StartsWith("#"c) Then Continue For
                If line.StartsWith("export ", StringComparison.Ordinal) Then
                    line = line.Substring("export ".Length).TrimStart()
                End If

                Dim eq = line.IndexOf("="c)
                If eq <= 0 Then Throw New ConfigurationException("invalid .env")
                Dim key = line.Substring(0, eq).Trim()
                If Not IsValidKey(key) Then Throw New ConfigurationException("invalid .env")

                result(key) = ParseValue(line.Substring(eq + 1).Trim())
            Next
            Return result
        End Function

        ''' <summary>
        ''' Loads path into the process environment when the file exists. Variables
        ''' already set in the environment win, as with godotenv. A missing file
        ''' returns False; an unreadable or malformed one throws.
        ''' </summary>
        Public Function Load(path As String) As Boolean
            If Not File.Exists(path) Then Return False

            Dim content As String
            Try
                content = File.ReadAllText(path)
            Catch ex As IOException
                Throw New ConfigurationException("invalid .env")
            Catch ex As UnauthorizedAccessException
                Throw New ConfigurationException("invalid .env")
            End Try

            For Each pair In Parse(content)
                If Environment.GetEnvironmentVariable(pair.Key) Is Nothing Then
                    Environment.SetEnvironmentVariable(pair.Key, pair.Value)
                End If
            Next
            Return True
        End Function

        Private Function ParseValue(value As String) As String
            If value.Length > 0 AndAlso (value(0) = """"c OrElse value(0) = "'"c) Then
                ' Quoted value: everything up to the matching quote; after it only
                ' whitespace or a # comment may follow.
                Dim closing = value.IndexOf(value(0), 1)
                If closing < 0 Then Throw New ConfigurationException("invalid .env")
                Dim rest = value.Substring(closing + 1).TrimStart()
                If rest.Length > 0 AndAlso rest(0) <> "#"c Then Throw New ConfigurationException("invalid .env")
                Return value.Substring(1, closing - 1)
            End If

            ' Unquoted value. The caller already trimmed it, so a leading '#' is the
            ' comment of an empty value ("KEY= # note"); otherwise " #" starts one.
            ' A value that must begin with '#' has to be quoted.
            If value.StartsWith("#"c) Then Return ""
            Dim hash = value.IndexOf(" #", StringComparison.Ordinal)
            If hash >= 0 Then value = value.Substring(0, hash).TrimEnd()
            Return value
        End Function

        Private Function IsValidKey(key As String) As Boolean
            If key.Length = 0 OrElse Char.IsDigit(key(0)) Then Return False
            For Each c In key
                If Not (c = "_"c OrElse (c >= "A"c AndAlso c <= "Z"c) OrElse
                        (c >= "a"c AndAlso c <= "z"c) OrElse (c >= "0"c AndAlso c <= "9"c)) Then
                    Return False
                End If
            Next
            Return True
        End Function

    End Module

End Namespace
