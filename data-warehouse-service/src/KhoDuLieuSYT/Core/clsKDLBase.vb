''' <summary>Lớp cơ sở cho các class dữ liệu. Trường không gán được gửi lên là null.</summary>
Public MustInherit Class clsKDLBase

    Protected Friend MustOverride ReadOnly Property ENDPOINT As String

    ''' <summary>Gửi bản ghi này lên Kho dữ liệu.</summary>
    ''' <exception cref="InvalidOperationException">Thiếu hoặc sai cấu hình .env.</exception>
    ''' <exception cref="Net.WebException">Lỗi mạng hoặc timeout.</exception>
    Public Function SEND_DATA() As clsKetQua
        Return clsAPI.Send(ENDPOINT, New clsKDLBase() {Me})
    End Function

    ''' <summary>Gửi nhiều bản ghi cùng loại trong một request, ví dụ: clsBenhTatTuVong.SEND_DATA(danhSach).</summary>
    ''' <exception cref="ArgumentException">Danh sách rỗng hoặc có Nothing.</exception>
    ''' <exception cref="InvalidOperationException">Thiếu hoặc sai cấu hình .env.</exception>
    ''' <exception cref="Net.WebException">Lỗi mạng hoặc timeout.</exception>
    Public Shared Function SEND_DATA(Of T As {clsKDLBase, New})(records As IEnumerable(Of T)) As clsKetQua
        If records Is Nothing Then Throw New ArgumentNullException(NameOf(records))
        Dim list As New List(Of clsKDLBase)
        For Each record In records
            If record Is Nothing Then Throw New ArgumentException("Danh sách có bản ghi Nothing.", NameOf(records))
            list.Add(record)
        Next
        If list.Count = 0 Then Throw New ArgumentException("Danh sách bản ghi rỗng.", NameOf(records))
        Return clsAPI.Send(New T().ENDPOINT, list)
    End Function

End Class
