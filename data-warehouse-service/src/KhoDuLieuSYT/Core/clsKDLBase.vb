''' <summary>
''' Lớp cơ sở của 29 class dữ liệu. Gán giá trị cho các property rồi gọi <see cref="SEND_DATA()"/>.
''' Trường không có dữ liệu để Nothing: được gửi lên là null (mục 5.1 tài liệu đặc tả).
''' </summary>
Public MustInherit Class clsKDLBase

    ''' <summary>Đường dẫn API của nhóm dữ liệu, ví dụ /api/v1/electronic-health-records.</summary>
    Protected Friend MustOverride ReadOnly Property ENDPOINT As String

    ''' <summary>
    ''' Gửi bản ghi này lên Kho dữ liệu. Tự lấy Access Token (và lấy lại khi hết hạn),
    ''' trả về nguyên kết quả Kho dữ liệu trả về.
    ''' </summary>
    ''' <exception cref="InvalidOperationException">Cấu hình .env sai, thiếu hoặc không đọc được (KDL_BASE_URL / KDL_USERNAME / KDL_PASSWORD).</exception>
    ''' <exception cref="Net.WebException">Không kết nối được tới Kho dữ liệu (mạng, timeout).</exception>
    Public Function SEND_DATA() As clsKetQua
        Return clsAPI.Send(ENDPOINT, New clsKDLBase() {Me})
    End Function

End Class
