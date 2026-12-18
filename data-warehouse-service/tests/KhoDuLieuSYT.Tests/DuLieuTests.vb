Imports Xunit

' Endpoint và danh sách trường phải khớp tài liệu
Public Class DuLieuTests

    Public Shared Function CacApi() As IEnumerable(Of Object())
        Return New List(Of Object()) From {
            New Object() {GetType(clsHoatDongKhamBenh), "/api/v1/medical-care", New String() {
                "MA_LK", "STT", "MA_BN", "HO_TEN", "SO_CCCD", "NGAY_SINH",
                "GIOI_TINH", "NHOM_MAU", "MA_QUOCTICH", "MA_DANTOC", "MA_NGHE_NGHIEP", "DIA_CHI",
                "MATINH_CU_TRU", "MAHUYEN_CU_TRU", "MAXA_CU_TRU", "DIEN_THOAI", "MA_THE_BHYT", "MA_DKBD",
                "GT_THE_TU", "GT_THE_DEN", "NGAY_MIEN_CCT", "LY_DO_VV", "LY_DO_VNT", "MA_LY_DO_VNT",
                "CHAN_DOAN_VAO", "CHAN_DOAN_RV", "MA_BENH_CHINH", "MA_BENH_KT", "MA_BENH_YHCT", "MA_PTTT_QT",
                "MA_DOITUONG_KCB", "MA_NOI_DI", "MA_NOI_DEN", "MA_TAI_NAN", "NGAY_VAO", "NGAY_VAO_NOI_TRU",
                "NGAY_RA", "GIAY_CHUYEN_TUYEN", "SO_NGAY_DTRI", "PP_DIEU_TRI", "KET_QUA_DTRI", "MA_LOAI_RV",
                "GHI_CHU", "NGAY_TTOAN", "DON_THUOC", "T_THUOC", "T_VTYT", "T_TONGCHI_BV",
                "T_TONGCHI_BH", "T_BNTT", "T_BNCCT", "T_BHTT", "T_NGUONKHAC", "T_BHTT_GDV",
                "NAM_QT", "THANG_QT", "MA_LOAI_KCB", "MA_KHOA", "MA_CSKCB", "MA_KHUVUC",
                "CAN_NANG", "CAN_NANG_CON", "NAM_NAM_LIEN_TUC", "NGAY_TAI_KHAM", "MA_HSBA", "MA_TTDV",
                "DU_PHONG"
            }},
            New Object() {GetType(clsBenhTatTuVong), "/api/v1/morbidity-mortality", New String() {
                "STT", "NGAY_BAO_CAO", "TEN_BENH_NHOM_BENH", "MA_ICD10", "KB_TONG_SO", "KB_NU",
                "KB_TE_DUOI_15", "KB_NANG_XIN_VE", "KB_TU_VONG_TRUOC_VIEN", "KB_TU_VONG_TAI_VIEN", "NT_MAC_TONG_SO", "NT_MAC_NU",
                "NT_NANG_XIN_VE_TONG_SO", "NT_NANG_XIN_VE_NU", "NT_TU_VONG_TONG_SO", "NT_TU_VONG_NU", "NT_TE15_MAC_TONG_SO", "NT_TE5_MAC_TONG_SO",
                "NT_TE15_TU_VONG_TONG_SO", "NT_TE5_TU_VONG_TONG_SO", "ICU_TU_VONG_TONG_SO", "SO_CAP_GIAY_BAO_TU", "MA_CSYT", "TEN_CSYT",
                "MAXA_CSYT", "LOAI_CSYT", "NGAY_GUI", "NGUOI_LAP", "TRANG_THAI", "PHIEN_BAN"
            }},
            New Object() {GetType(clsKetQuaXetNghiem), "/api/v1/laboratory-results", New String() {
                "MA_LK", "STT", "MA_DICH_VU", "MA_CHI_SO", "TEN_CHI_SO", "GIA_TRI",
                "DON_VI_DO", "KET_LUAN", "NGAY_KQ", "MA_BS_DOC_KQ", "DU_PHONG", "CKDT_KET_QUA_CLS",
                "MA_CSKCB"
            }},
            New Object() {GetType(clsChanDoanHinhAnh), "/api/v1/diagnostic-imaging", New String() {
                "MA_LK", "STT", "MA_DICH_VU", "MA_CHI_SO", "TEN_CHI_SO", "MO_TA",
                "KET_LUAN", "NGAY_KQ", "MA_BS_DOC_KQ", "DU_PHONG", "CKDT_KET_QUA_CLS", "MA_CSKCB"
            }},
            New Object() {GetType(clsGiayChungSinhMau01), "/api/v1/birth-certificates-01", New String() {
                "TEN_CSKBCB", "MA_CSKBCB", "MA_GCS", "LAN_CAP", "HOTEN_ME", "NGAYSINH_ME",
                "MA_DANTOC_ME", "LOAI_GIAYTO_ME", "SO_DDCN_ME", "NOI_CU_TRU_ME", "MATINH_CU_TRU", "MAXA_CU_TRU",
                "MA_BHXH_ME", "MA_THE_ME", "NGAY_SINH_CON", "NOI_SINH_CON", "SOCON_LANNAY", "GIOI_TINH_CON",
                "CAN_NANG_CON", "MA_THE_TAM", "TEN_CON", "GHI_CHU", "SINHCON_PHAUTHUAT", "SINHCON_DUOI32TUAN",
                "SINHCON_PHAUTHUAT_DUOI32TUAN", "TINH_TRANG_CON", "NGAY_CS", "THAN_NHAN", "NGUOI_DO_DE", "THU_TRUONG_DVI"
            }},
            New Object() {GetType(clsGiayChungSinhMau02), "/api/v1/birth-certificates-02", New String() {
                "TEN_CSKBCB", "MA_CSKBCB", "MA_GCS", "LAN_CAP", "HOTEN_VO_NMTH", "NGAYSINH_VO_NMTH",
                "MA_DANTOC_VO_NMTH", "LOAI_GIAYTO_VO_NMTH", "SO_DDCN_VO_NMTH", "NOI_CU_TRU_VO_NMTH", "MATINH_CU_TRU_VO_NMTH", "MAXA_CU_TRU_VO_NMTH",
                "MA_BHXH_ME", "MA_THE_ME", "HOTEN_CHONG_NMTH", "NGAYSINH_CHONG_NMTH", "MA_DANTOC_CHONG_NMTH", "LOAI_GIAYTO_CHONG_NMTH",
                "SO_DDCN_CHONG_NMTH", "NOI_CU_TRU_CHONG_NMTH", "HOTEN_VO_MTH", "NGAYSINH_VO_MTH", "MA_DANTOC_VO_MTH", "LOAI_GIAYTO_VO_MTH",
                "SO_DDCN_VO_MTH", "NOI_CU_TRU_VO_MTH", "MATINH_CU_TRU", "MAXA_CU_TRU", "MA_BHXH_ME_MTH", "MA_THE_ME_MTH",
                "HOTEN_CHONG_MTH", "NGAYSINH_CHONG_MTH", "MA_DANTOC_CHONG_MTH", "LOAI_GIAYTO_CHONG_MTH", "SO_DDCN_CHONG_MTH", "NGAY_SINH_CON",
                "NOI_SINH_CON", "SOCON_LANNAY", "GIOI_TINH_CON", "CAN_NANG_CON", "MA_THE_TAM", "TEN_CON",
                "HOTEN_THAN_NHAN", "NGUOI_DO_DE", "THU_TRUONG_DVI"
            }},
            New Object() {GetType(clsGiayBaoTu), "/api/v1/death-certificates", New String() {
                "MA_GBT", "MA_BN", "MA_HSBA", "HO_TEN", "NGAY_SINH", "GIOI_TINH",
                "MA_THE", "MA_DANTOC", "MA_QUOCTICH", "DCHI_THUONGTRU", "MATINH_THUONGTRU", "MAHUYEN_THUONGTRU",
                "MAXA_THUONGTRU", "DCHI_HIENTAI", "MATINH_HIENTAI", "MAHUYEN_HIENTAI", "MAXA_HIENTAI", "LOAI_GIAYTO",
                "SO_GIAYTO", "NGAY_CAP", "NOI_CAP", "NGAYGIO_VV", "NGAY_TV", "TINH_TRANG_TV",
                "NGUYENNHAN_TV", "NGUOI_GHIGIAY", "NGUOI_THANTHICH", "TTRUONG_DVI", "SO_BAOTU", "QUYEN_SO",
                "NGAY_CAPGIAYBT", "SO_BAOTU_BD", "QUYEN_SO_BD", "MACSKCB", "DIACHI_CSKCB"
            }},
            New Object() {GetType(clsDanSo), "/api/v1/population", New String() {
                "MATINH", "MAXA", "TEN_XA", "THANG_BAO_CAO", "NAM_BAO_CAO", "DAN_SO_TB",
                "DAN_SO_NU_TB", "TRE_DUOI_5", "TRE_DUOI_15", "PN_15_49", "XA_DAT_BTCQG_YT", "TYT_TRIEN_KHAI_KLN",
                "XA_CO_TYT", "BS_DINH_BIEN", "BS_LAM_VIEC", "TO_YHCT", "HS_YS_SAN_NHI", "SO_THON_KP",
                "THON_KP_CO_NVYT", "THON_KP_CO_CO_DO", "CTV_DAN_SO", "NGAY_GUI", "NGUOI_LAP", "TRANG_THAI",
                "PHIEN_BAN"
            }},
            New Object() {GetType(clsChamSocBaMe), "/api/v1/maternal-child-health", New String() {
                "MA_CSYT", "TEN_CSYT", "MAXA_CSYT", "LOAI_CSYT", "THANG_BAO_CAO", "NAM_BAO_CAO",
                "PN_CO_THAI", "PN_CO_THAI_VTN", "SO_LUOT_KHAM_THAI", "LUOT_XN_PROTEIN_NIEU", "PN_DE_TONG_SO", "DE_TUOI_VTN",
                "KHAM_THAI_4LAN_3KY", "XN_VGB_THAI_KY", "XN_GIANG_MAI_THAI_KY", "XN_HIV_THAI_KY", "HIV_KHANG_DINH_DUONG", "PN_DE_HIV_ARV",
                "XN_DUONG_HUYET_THAI_KY", "CAN_THIEP_FX_GH", "MO_DE", "DE_CB_KY_NANG_DO", "CAP_GIAY_CHUNG_SINH", "CS_SAU_SINH_DUOI_2_TUAN",
                "CS_SAU_SINH_2_6_TUAN", "TU_VONG_ME_THAM_DINH", "NGAY_GUI", "NGUOI_LAP", "TRANG_THAI", "PHIEN_BAN"
            }},
            New Object() {GetType(clsSucKhoeTreEm), "/api/v1/maternal-child-health-child", New String() {
                "MA_CSYT", "TEN_CSYT", "MAXA_CSYT", "LOAI_CSYT", "THANG_BAO_CAO", "NAM_BAO_CAO",
                "TRE_DE_SONG_TONG", "TRE_DE_SONG_NU", "TRE_EENC", "TRE_DE_NON", "TRE_BI_NGAT", "TRE_SO_SINH_DUOC_CAN",
                "TRE_DUOI_2500G", "TRE_TREN_4000G", "TIEM_VITAMIN_K1", "SANG_LOC_SO_SINH", "TRE_ME_HIV_DUONG", "TU_VONG_THAI_TU_22_TUAN",
                "NGAY_GUI", "NGUOI_LAP", "TRANG_THAI", "PHIEN_BAN"
            }},
            New Object() {GetType(clsTaiBienSanKhoa), "/api/v1/obstetric-morbidity-mortality", New String() {
                "MA_CSYT", "TEN_CSYT", "MAXA_CSYT", "LOAI_CSYT", "THANG_BAO_CAO", "NAM_BAO_CAO",
                "TONG_MAC", "TONG_TV", "BANG_HUYET_MAC", "BANG_HUYET_TV", "SAN_GIAT_MAC", "SAN_GIAT_TV",
                "VO_TU_CUNG_MAC", "VO_TU_CUNG_TV", "NHIEM_TRUNG_SAU_DE_MAC", "NHIEM_TRUNG_SAU_DE_TV", "TB_PHA_THAI_MAC", "TB_PHA_THAI_TV",
                "TAI_BIEN_KHAC_MAC", "TAI_BIEN_KHAC_TV", "NGAY_GUI", "NGUOI_LAP", "TRANG_THAI", "PHIEN_BAN"
            }},
            New Object() {GetType(clsPhuKhoaUngThuCTC), "/api/v1/gynecology-cervical-cancer-screening", New String() {
                "MA_CSYT", "TEN_CSYT", "MAXA_CSYT", "LOAI_CSYT", "THANG_BAO_CAO", "NAM_BAO_CAO",
                "LUOT_KHAM_PHU_KHOA", "LUOT_DIEU_TRI_PHU_KHOA", "DIEU_TRI_GIANG_MAI", "DIEU_TRI_LAU", "DOT_DIEN_AP_LANH", "THUC_HIEN_LEEP",
                "KHOET_CHOP_CTC", "VIA_VILI_THUC_HIEN", "VIA_VILI_DUONG", "VIA_VILI_NGHI_K", "TE_BAO_HOC_XN", "TE_BAO_HOC_BAT_THUONG",
                "HPV_XN", "HPV_DUONG", "NGAY_GUI", "NGUOI_LAP", "TRANG_THAI", "PHIEN_BAN"
            }},
            New Object() {GetType(clsKHHGDPhaThai), "/api/v1/family-planning-abortion", New String() {
                "MA_CSYT", "TEN_CSYT", "MAXA_CSYT", "LOAI_CSYT", "THANG_BAO_CAO", "NAM_BAO_CAO",
                "BPTT_HIEN_DAI_TONG", "BPTT_DCTC", "BPTT_THUOC_TIEM", "BPTT_THUOC_CAY", "TRIET_SAN_TONG", "TRIET_SAN_NAM",
                "BPTT_KHAC", "PHA_THAI_TONG", "PHA_THAI_LE_7_TUAN", "PHA_THAI_7_12_TUAN", "PHA_THAI_TREN_12_TUAN", "PHA_THAI_TUOI_VTN",
                "NGAY_GUI", "NGUOI_LAP", "TRANG_THAI", "PHIEN_BAN"
            }},
            New Object() {GetType(clsPhongChongBenh), "/api/v1/disease-prevention-programs", New String() {
                "MA_CSYT", "TEN_CSYT", "MAXA_CSYT", "LOAI_CSYT", "THANG_BAO_CAO", "NAM_BAO_CAO",
                "SR_MOI_TONG", "SR_MOI_NU", "SR_TU_VONG", "HIV_MOI_TONG", "HIV_MOI_NU", "HIV_HIEN_NHIEM",
                "HIV_15_49_TONG", "HIV_15_49_NU", "AIDS_HIEN_MAC_TONG", "AIDS_HIEN_MAC_NU", "HIV_AIDS_TU_VONG", "TNTT_GIAO_THONG",
                "TNTT_LAO_DONG", "TNTT_DUOI_NUOC", "TNTT_NGA", "TNTT_BONG", "TNTT_TU_TU", "TNTT_NGO_DOC",
                "TNTT_HOC_SAC", "TNTT_DONG_VAT", "TNTT_BAO_LUC", "TNTT_KHAC", "DONG_KINH_HIEN_MAC", "DONG_KINH_QUAN_LY",
                "DONG_KINH_MOI", "TTPL_HIEN_MAC", "TTPL_MOI", "LAO_PHOI_VK_MOI", "LAO_CAC_THE_TONG", "LAO_CAC_THE_NU",
                "LAO_VK_DIEU_TRI_KHOI", "LAO_TU_VONG", "PHONG_HIEN_MAC_TONG", "PHONG_HIEN_MAC_NU", "PHONG_MOI_TONG", "PHONG_MOI_NU",
                "PHONG_MOI_DUOI15", "PHONG_TAN_TAT_DO_II", "NGUON_DU_LIEU", "NGAY_GUI", "NGUOI_LAP", "TRANG_THAI",
                "PHIEN_BAN"
            }},
            New Object() {GetType(clsBenhTruyenNhiem), "/api/v1/communicable-disease-morbidity-mortality", New String() {
                "MA_CSYT", "TEN_CSYT", "MAXA_CSYT", "LOAI_CSYT", "THANG_BAO_CAO", "NAM_BAO_CAO",
                "MA_BENH_TN", "TEN_BENH", "MA_ICD10", "SO_MAC", "SO_TU_VONG", "NGUON_DU_LIEU",
                "NGAY_GUI", "NGUOI_LAP", "TRANG_THAI", "PHIEN_BAN"
            }},
            New Object() {GetType(clsBenhKhongLayNhiem), "/api/v1/noncommunicable-disease-management", New String() {
                "MA_CSYT", "TEN_CSYT", "MAXA_CSYT", "LOAI_CSYT", "THANG_BAO_CAO", "NAM_BAO_CAO",
                "MA_BENH_KLN", "TEN_BENH_KLN", "PHAT_HIEN_TONG", "PHAT_HIEN_MOI", "DANG_QUAN_LY", "KHAM_CAP_THUOC",
                "DAT_MUC_TIEU", "NGUON_DU_LIEU", "NGAY_GUI", "NGUOI_LAP", "TRANG_THAI", "PHIEN_BAN"
            }},
            New Object() {GetType(clsTuVongCongDong), "/api/v1/community-mortality", New String() {
                "MA_CSYT", "TEN_CSYT", "MAXA_CSYT", "LOAI_CSYT", "THANG_BAO_CAO", "NAM_BAO_CAO",
                "MA_VN", "TEN_NGUYEN_NHAN", "MA_ICD10", "TU_VONG_TONG", "TU_VONG_NU", "TV_0_28N_TONG",
                "TV_0_28N_NU", "TV_28N_1T_TONG", "TV_28N_1T_NU", "TV_1_5T_TONG", "TV_1_5T_NU", "TV_5_10T_TONG",
                "TV_5_10T_NU", "TV_10_15T_TONG", "TV_10_15T_NU", "TV_15_20T_TONG", "TV_15_20T_NU", "TV_20_30T_TONG",
                "TV_20_30T_NU", "TV_30_40T_TONG", "TV_30_40T_NU", "TV_40_50T_TONG", "TV_40_50T_NU", "TV_50_60T_TONG",
                "TV_50_60T_NU", "TV_60_70T_TONG", "TV_60_70T_NU", "TV_70_PLUS_TONG", "TV_70_PLUS_NU", "TU_VONG_ME",
                "NGUON_DU_LIEU", "NGAY_GUI", "NGUOI_LAP", "TRANG_THAI", "PHIEN_BAN"
            }},
            New Object() {GetType(clsHoSoSucKhoe), "/api/v1/electronic-health-records", New String() {
                "MA_CSKCB", "MA_BN", "MA_HSSK", "HO_TEN", "SO_CCCD", "NGAY_SINH",
                "GIOI_TINH", "NHOM_MAU", "MA_QUOCTICH", "MA_DANTOC", "MA_NGHE_NGHIEP", "DIA_CHI",
                "MATINH_CU_TRU", "MAHUYEN_CU_TRU", "MAXA_CU_TRU", "DIEN_THOAI", "MA_THE_BHYT", "HO_TEN_CHA",
                "HO_TEN_ME", "NGUOI_GIAM_HO", "TT_LUC_SINH", "CAN_NANG_LUC_SINH", "DI_TAT_BAM_SINH", "HUT_THUOC",
                "RUOU_BIA", "MA_TUY", "HOAT_DONG_THE_LUC", "YT_TIEP_XUC", "DI_UNG_THUOC", "DI_UNG_HOA_CHAT",
                "DI_UNG_THUC_PHAM", "DI_UNG_KHAC", "KHUYET_TAT", "TIEN_SU_BAN_THAN", "TIEN_SU_PHAU_THUAT", "TIEN_SU_GIA_DINH",
                "TIEN_SU_SAN_PHU_KHOA", "BIEN_PHAP_TRANH_THAI", "TIEM_CHUNG", "NGAY_KHAM", "CHIEU_CAO", "CAN_NANG",
                "MACH", "NHIET_DO", "HA_TAM_THU", "HA_TAM_TRUONG", "NHIP_THO", "MA_BENH",
                "KET_LUAN_TU_VAN", "MA_CSYT_QUAN_LY", "NGAY_CAP_NHAT"
            }},
            New Object() {GetType(clsTomTatBenhAn), "/api/v1/medical-record-summaries", New String() {
                "MA_CSKCB", "MA_LK", "MA_LOAI_KCB", "HO_TEN_CHA", "HO_TEN_ME", "NGUOI_GIAM_HO",
                "DON_VI", "NGAY_VAO", "NGAY_RA", "CHAN_DOAN_VAO", "CHAN_DOAN_RV", "QT_BENHLY",
                "TOMTAT_KQ", "PP_DIEUTRI", "NGAY_SINHCON", "NGAY_CONCHET", "SO_CONCHET", "KET_QUA_DTRI",
                "GHI_CHU", "MA_TTDV", "NGAY_CT", "MA_THE_TAM", "DU_PHONG"
            }},
            New Object() {GetType(clsHoatDongDieuTri), "/api/v1/treatment-activities", New String() {
                "MA_CSKCB", "MA_LK", "STT", "DIEN_BIEN_LS", "GIAI_DOAN_BENH", "HOI_CHAN",
                "PHAU_THUAT", "THOI_DIEM_DBLS", "NGUOI_THUC_HIEN", "DU_PHONG"
            }},
            New Object() {GetType(clsPhauThuatThuThuat), "/api/v1/surgical-procedures", New String() {
                "MA_CSKCB", "MA_LK", "STT", "MA_DICH_VU", "MA_PTTT_QT", "TEN_DICH_VU",
                "MA_NHOM", "LOAI_PTTT", "MA_BENH", "MA_KHOA", "MA_BAC_SI", "NGUOI_THUC_HIEN",
                "PP_VO_CAM", "VI_TRI_TH_DVKT", "NGAY_YL", "NGAY_TH_YL", "NGAY_KQ", "MA_MAY",
                "SO_LUONG", "DON_GIA_BV", "THANH_TIEN_BV", "MA_PTTT", "TAI_BIEN_PTTT"
            }},
            New Object() {GetType(clsDuocSuDungThuoc), "/api/v1/hospital-pharmacy", New String() {
                "MA_CSKCB", "MA_LK", "STT", "MA_THUOC", "MA_PP_CHEBIEN", "MA_CSKCB_THUOC",
                "MA_NHOM", "TEN_THUOC", "DON_VI_TINH", "HAM_LUONG", "DUONG_DUNG", "DANG_BAO_CHE",
                "LIEU_DUNG", "CACH_DUNG", "SO_DANG_KY", "TT_THAU", "PHAM_VI", "TYLE_TT_BH",
                "SO_LUONG", "DON_GIA", "THANH_TIEN_BV", "THANH_TIEN_BH", "MA_KHOA", "MA_BAC_SI",
                "NGAY_YL", "NGAY_TH_YL", "NGUON_CTRA"
            }},
            New Object() {GetType(clsDuocNhapXuatTon), "/api/v1/hospital-pharmacy-inventory", New String() {
                "MA_CSKCB", "MA_KHO", "THANG_BAO_CAO", "NAM_BAO_CAO", "MA_THUOC", "TEN_HOAT_CHAT",
                "SO_LO", "HAN_DUNG", "CO_SO_SAN_XUAT", "NUOC_SAN_XUAT", "TON_DAU_KY", "NHAP_TRONG_KY",
                "XUAT_TRONG_KY", "HONG_VO_HUY", "TON_CUOI_KY", "DON_GIA_NHAP", "GIA_TRI_SU_DUNG", "LOAI_KSDB",
                "NGAY_GUI", "NGUOI_LAP", "TRANG_THAI", "PHIEN_BAN"
            }},
            New Object() {GetType(clsTrangThietBi), "/api/v1/medical-equipment", New String() {
                "MA_CSKCB", "MA_MAY", "MA_TTB", "TEN_TTB", "MODEL", "SO_SERI",
                "HANG_NUOC_SX", "CHU_SO_HUU", "NAM_SAN_XUAT", "SO_LUU_HANH", "PHAN_LOAI_RUI_RO", "MA_KHOA",
                "NGAY_SU_DUNG", "HINH_THUC_DAU_TU", "NGUYEN_GIA", "GIA_TRI_CON_LAI", "TINH_TRANG", "NGAY_KIEM_DINH",
                "HAN_KIEM_DINH", "NGAY_BAO_DUONG", "SO_LUOT_SU_DUNG"
            }},
            New Object() {GetType(clsChiPhiKCB), "/api/v1/finance-budget", New String() {
                "MA_CSKCB", "MA_LK", "T_THUOC", "T_VTYT", "T_TONGCHI_BV", "T_TONGCHI_BH",
                "T_TONGCHI_KHAC", "T_BNTT", "T_BNCCT", "T_BHTT", "T_NGUONKHAC", "T_BHTT_GDV",
                "NGAY_TTOAN", "NAM_QT", "THANG_QT"
            }},
            New Object() {GetType(clsThuChiTheoKy), "/api/v1/finance-budget-summary", New String() {
                "MA_CSKCB", "KY_BAO_CAO", "SO_KY", "NAM_BAO_CAO", "MUC_TU_CHU", "DU_TOAN_NSNN",
                "NSNN_CHI_TX", "NSNN_CHI_DT", "THU_BHYT", "THU_VIEN_PHI", "THU_DV_YEU_CAU", "THU_LDLK",
                "THU_KHAC", "TONG_THU", "CHI_CA_NHAN", "CHI_CHUYEN_MON", "CHI_QUAN_LY", "CHI_MUA_SAM_SUA_CHUA",
                "CHI_DAU_TU", "CHI_KHAC", "TONG_CHI", "CHENH_LECH", "QUY_PTHDSN", "QUY_BSTN",
                "QUY_KT_PL", "BHYT_CHO_QT", "NGAY_GUI", "NGUOI_LAP", "TRANG_THAI", "PHIEN_BAN"
            }},
            New Object() {GetType(clsDeAn06), "/api/v1/project-06-report", New String() {
                "MA_CSKCB", "TEN_CSKCB", "KY_BAO_CAO", "SO_KY", "NAM_BAO_CAO", "NGAY_BAO_CAO",
                "TONG_LUOT_KCB_BHYT", "LUOT_KCB_CCCD", "LUOT_KCB_VNEID", "LUOT_TRA_CUU_TC", "LUOT_TRA_CUU_LOI", "SO_THIET_BI_DOC",
                "GCS_DA_CAP", "GCS_LIEN_THONG", "GCS_LIEN_THONG_LOI", "GBT_DA_CAP", "GBT_LIEN_THONG", "GBT_LIEN_THONG_LOI",
                "KSK_LX_DA_CAP", "KSK_LX_LIEN_THONG", "SSKDT_TAO_LAP", "SSKDT_VNEID", "HSBN_TONG", "HSBN_CO_DDCN",
                "HSBN_XAC_THUC", "GD_KHONG_TM", "GT_KHONG_TM", "TONG_GT_THANH_TOAN", "KHO_KHAN", "KIEN_NGHI",
                "NGAY_GUI", "NGUOI_LAP", "TRANG_THAI", "PHIEN_BAN"
            }},
            New Object() {GetType(clsSucKhoeSinhSan), "/api/v1/reproductive-health", New String() {
                "MA_CSKCB", "MA_LK", "MA_BN", "NGAY_SINH", "GIOI_TINH", "MATINH_CU_TRU",
                "MAXA_CU_TRU", "NHOM_DV_SKSS", "NGAY_TH", "MA_DICH_VU", "MA_BENH", "PARA",
                "TUOI_THAI", "LAN_KHAM_THAI", "NGAY_DU_SINH", "XN_HIV", "XN_VGB", "XN_GIANG_MAI",
                "PP_DE", "SO_CON_SINH", "TAI_BIEN_SK", "BPTT", "PP_PHA_THAI", "PP_SANG_LOC",
                "KQ_SANG_LOC", "TU_VONG_ME", "KET_LUAN", "MA_BAC_SI", "GHI_CHU"
            }},
            New Object() {GetType(clsNhanLucYTe), "/api/v1/health-workforce", New String() {
                "MA_CSYT", "TEN_CSYT", "MAXA_CSYT", "LOAI_CSYT", "THANG_BAO_CAO", "NAM_BAO_CAO",
                "NL_TONG", "NL_TONG_NU", "NL_VIEN_CHUC", "NL_HOP_DONG", "BAC_SI_TONG", "BAC_SI_NU",
                "BAC_SI_SAU_DH", "BAC_SI_YHCT", "Y_SI", "DUOC_SI_DH", "DUOC_CD_TC", "DIEU_DUONG",
                "HO_SINH", "KY_THUAT_Y", "Y_TE_CONG_CONG", "NL_KHAC", "NL_CO_GPHN", "NV_YT_THON_BAN",
                "CO_DO_THON_BAN", "TUYEN_MOI", "GIAM_TRONG_KY", "DAO_TAO_LIEN_TUC", "NL_LUAN_PHIEN_DEN", "NGAY_GUI",
                "NGUOI_LAP", "TRANG_THAI", "PHIEN_BAN"
            }}
        }
    End Function

    <Theory>
    <MemberData(NameOf(CacApi))>
    Public Sub DungEndpointVaDanhSachTruong(loai As Type, endpoint As String, truong As String())
        Dim record = DirectCast(Activator.CreateInstance(loai), clsKDLBase)
        Dim json = Newtonsoft.Json.Linq.JObject.Parse(KdlJson.Serialize(record))

        Assert.Equal(endpoint, record.ENDPOINT)
        Assert.Equal(truong, json.Properties().Select(Function(p) p.Name).ToArray())
    End Sub

    <Fact>
    Public Sub MoiClassDuLieuDeuCoTrongTaiLieu()
        Dim trongTest = CacApi().Select(Function(x) DirectCast(x(0), Type)).ToList()
        Dim trongDll = GetType(clsKDLBase).Assembly.GetTypes().Where(Function(t) t.IsSubclassOf(GetType(clsKDLBase))).ToList()

        Assert.Equal(trongTest.Count, trongDll.Count)
        Assert.All(trongDll, Sub(t) Assert.Contains(t, trongTest))
        Assert.Equal(trongTest.Count, CacApi().Select(Function(x) CStr(x(1))).Distinct().Count())
    End Sub

End Class
