''' <summary>API Giấy báo tử / Giấy chứng tử (mục 14)</summary>
Public Class clsGiayBaoTu
    Inherits clsKDLBase

    Protected Friend Overrides ReadOnly Property ENDPOINT As String
        Get
            Return "/api/v1/death-certificates"
        End Get
    End Property

    ''' <summary>Mã giấy báo tử</summary>
    Public Property MA_GBT As String

    ''' <summary>Mã bệnh nhân</summary>
    Public Property MA_BN As String

    ''' <summary>Mã hồ sơ bệnh án</summary>
    Public Property MA_HSBA As String

    ''' <summary>Họ tên người bệnh</summary>
    Public Property HO_TEN As String

    ''' <summary>Ngày sinh</summary>
    Public Property NGAY_SINH As String

    ''' <summary>Giới tính</summary>
    Public Property GIOI_TINH As Decimal?

    ''' <summary>Mã thẻ BHYT</summary>
    Public Property MA_THE As String

    ''' <summary>Mã dân tộc</summary>
    Public Property MA_DANTOC As String

    ''' <summary>Mã quốc tịch</summary>
    Public Property MA_QUOCTICH As String

    ''' <summary>Địa chỉ thường trú</summary>
    Public Property DCHI_THUONGTRU As String

    ''' <summary>Mã tỉnh thường trú</summary>
    Public Property MATINH_THUONGTRU As String

    ''' <summary>Mã huyện thường trú</summary>
    Public Property MAHUYEN_THUONGTRU As String

    ''' <summary>Mã xã thường trú</summary>
    Public Property MAXA_THUONGTRU As String

    ''' <summary>Địa chỉ hiện tại</summary>
    Public Property DCHI_HIENTAI As String

    ''' <summary>Mã tỉnh hiện tại</summary>
    Public Property MATINH_HIENTAI As String

    ''' <summary>Mã huyện hiện tại</summary>
    Public Property MAHUYEN_HIENTAI As String

    ''' <summary>Mã xã hiện tại</summary>
    Public Property MAXA_HIENTAI As String

    ''' <summary>Loại giấy tờ</summary>
    Public Property LOAI_GIAYTO As Decimal?

    ''' <summary>Số giấy tờ</summary>
    Public Property SO_GIAYTO As String

    ''' <summary>Ngày cấp giấy tờ</summary>
    Public Property NGAY_CAP As String

    ''' <summary>Nơi cấp giấy tờ</summary>
    Public Property NOI_CAP As String

    ''' <summary>Thời gian vào viện</summary>
    Public Property NGAYGIO_VV As String

    ''' <summary>Thời gian tử vong</summary>
    Public Property NGAY_TV As String

    ''' <summary>Tình trạng tử vong</summary>
    Public Property TINH_TRANG_TV As Decimal?

    ''' <summary>Nguyên nhân tử vong</summary>
    Public Property NGUYENNHAN_TV As String

    ''' <summary>Người lập phiếu</summary>
    Public Property NGUOI_GHIGIAY As String

    ''' <summary>Người thân thích</summary>
    Public Property NGUOI_THANTHICH As String

    ''' <summary>Thủ trưởng đơn vị</summary>
    Public Property TTRUONG_DVI As String

    ''' <summary>Số Giấy báo tử</summary>
    Public Property SO_BAOTU As String

    ''' <summary>Quyển số</summary>
    Public Property QUYEN_SO As String

    ''' <summary>Ngày cấp Giấy báo tử</summary>
    Public Property NGAY_CAPGIAYBT As String

    ''' <summary>Số Giấy báo tử cấp lần đầu</summary>
    Public Property SO_BAOTU_BD As String

    ''' <summary>Quyển số báo tử cấp lần đầu</summary>
    Public Property QUYEN_SO_BD As String

    ''' <summary>Mã cơ sở KBCB nơi tử vong</summary>
    Public Property MACSKCB As String

    ''' <summary>Địa chỉ cơ sở KBCB</summary>
    Public Property DIACHI_CSKCB As String

End Class
