Imports System.IO
Imports System.Text

' Đọc cấu hình KEY=VALUE từ file .env (không bắt buộc có file). Biến môi trường cùng tên luôn được ưu tiên.
' Hỗ trợ: dòng trống, dòng "# ...", tiền tố "export ", giá trị bọc "..." hoặc '...', chú thích " # ..." sau giá trị.
' Thông báo lỗi chỉ nêu số dòng / tên biến, không bao giờ in giá trị (có thể là mật khẩu).
Friend NotInheritable Class DotEnv

    Private ReadOnly _duongDan As String
    Private ReadOnly _giaTri As New Dictionary(Of String, String)(StringComparer.Ordinal)

    Private Sub New(duongDan As String)
        _duongDan = duongDan
    End Sub

    Friend Shared Function Doc(duongDan As String) As DotEnv
        Dim env As New DotEnv(duongDan)
        If Not File.Exists(duongDan) Then Return env

        Dim lines As String()
        Try
            lines = File.ReadAllLines(duongDan, Encoding.UTF8)
        Catch ex As Exception When TypeOf ex Is IOException OrElse TypeOf ex Is UnauthorizedAccessException
            Throw New InvalidOperationException("Không đọc được file " & duongDan & ".", ex)
        End Try
        For soDong = 1 To lines.Length
            Dim s = lines(soDong - 1).Trim()
            If s.Length = 0 OrElse s.StartsWith("#", StringComparison.Ordinal) Then Continue For
            If s.StartsWith("export ", StringComparison.Ordinal) Then s = s.Substring(7).TrimStart()
            Dim i = s.IndexOf("="c)
            If i <= 0 Then Throw LoiDong(duongDan, soDong)
            env._giaTri(s.Substring(0, i).Trim()) = ParseValue(s.Substring(i + 1).Trim(), duongDan, soDong)
        Next
        Return env
    End Function

    ' Giá trị bắt buộc: biến môi trường trước, rồi tới file .env; thiếu hoặc rỗng thì báo tên biến.
    Friend Function LayBatBuoc(key As String) As String
        Dim value = Lay(key)
        If String.IsNullOrWhiteSpace(value) Then
            Throw New InvalidOperationException("Thiếu " & key & " (file " & _duongDan & " hoặc biến môi trường).")
        End If
        Return value
    End Function

    ' Giá trị không bắt buộc: Nothing khi không có.
    Friend Function Lay(key As String) As String
        Dim value = Environment.GetEnvironmentVariable(key)
        If Not String.IsNullOrEmpty(value) Then Return value
        Return If(_giaTri.TryGetValue(key, value), value, Nothing)
    End Function

    Private Shared Function ParseValue(value As String, duongDan As String, soDong As Integer) As String
        If value.Length > 0 AndAlso (value(0) = """"c OrElse value(0) = "'"c) Then
            Dim dongNgoac = value.IndexOf(value(0), 1)
            If dongNgoac < 0 Then Throw LoiDong(duongDan, soDong)
            Dim conLai = value.Substring(dongNgoac + 1).Trim()
            If conLai.Length > 0 AndAlso Not conLai.StartsWith("#", StringComparison.Ordinal) Then Throw LoiDong(duongDan, soDong)
            Return value.Substring(1, dongNgoac - 1)
        End If

        If value.StartsWith("#", StringComparison.Ordinal) Then Return ""
        For i = 1 To value.Length - 1
            If value(i) = "#"c AndAlso Char.IsWhiteSpace(value(i - 1)) Then Return value.Substring(0, i).TrimEnd()
        Next
        Return value
    End Function

    Private Shared Function LoiDong(duongDan As String, soDong As Integer) As InvalidOperationException
        Return New InvalidOperationException("Dòng " & soDong & " không hợp lệ trong file " & duongDan & ".")
    End Function

End Class
