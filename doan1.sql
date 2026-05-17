	CREATE TABLE NhanVien (
    MaNV VARCHAR(20) PRIMARY KEY,
    TenDangNhap VARCHAR(50) NOT NULL UNIQUE,
    MatKhau VARCHAR(255) NOT NULL,
    HoTen NVARCHAR(100) NOT NULL,
    NgayTao DATETIME NOT NULL DEFAULT GETDATE(),
    SDT VARCHAR(20),
    Email VARCHAR(100),
    VaiTro VARCHAR(30) NOT NULL,
    TrangThai BIT NOT NULL DEFAULT 1,

    CONSTRAINT CK_NhanVien_VaiTro CHECK (
        VaiTro IN ('ADMIN', 'NHAN_VIEN')
    )
);
CREATE TABLE KhachHang (
    MaKH VARCHAR(20) PRIMARY KEY,
    TenChuHo NVARCHAR(100) NOT NULL,
    DiaChi NVARCHAR(200),
    SDT VARCHAR(20),
    TrangThai VARCHAR(30) NOT NULL DEFAULT 'DANG_SU_DUNG',
    NgayTao DATETIME NOT NULL DEFAULT GETDATE(),

    CONSTRAINT CK_KhachHang_TrangThai CHECK (
        TrangThai IN ('DANG_SU_DUNG', 'TAM_NGUNG', 'NGUNG_SU_DUNG')
    )
);
GO
CREATE TABLE HopDongDien (
    MaHD VARCHAR(20) PRIMARY KEY,
    MaKH VARCHAR(20) NOT NULL,
    NgayKy DATETIME NOT NULL DEFAULT GETDATE(),
    NgayBatDau DATETIME NOT NULL DEFAULT GETDATE(),
    NgayKetThuc DATETIME NULL,
    DiaDiem NVARCHAR(200),

    MucDichSD VARCHAR(30) NOT NULL,
    CapDienAp VARCHAR(50) NOT NULL DEFAULT 'DUOI_6KV',

    SoHoDungChung INT NOT NULL DEFAULT 1,
    HinhThucTT VARCHAR(30) NOT NULL DEFAULT 'TIEN_MAT',
    TrangThai VARCHAR(30) NOT NULL DEFAULT 'DANG_HIEU_LUC',
    MaSoThue VARCHAR(30) NULL,

    CONSTRAINT FK_HopDongDien_KhachHang
        FOREIGN KEY (MaKH) REFERENCES KhachHang(MaKH),

    CONSTRAINT CK_HopDongDien_MucDichSD CHECK (
        MucDichSD IN (
            'SINH_HOAT',
            'KINH_DOANH',
            'SAN_XUAT',
            'HANH_CHINH'
        )
    ),

    CONSTRAINT CK_HopDongDien_CapDienAp CHECK (
        CapDienAp IN (
            'TU_110KV_TRO_LEN',
            'TU_22KV_DEN_DUOI_110KV',
            'TU_6KV_DEN_DUOI_22KV',
            'DUOI_6KV'
        )
    ),

    CONSTRAINT CK_HopDongDien_HinhThucTT CHECK (
        HinhThucTT IN (
            'TIEN_MAT',
            'CHUYEN_KHOAN',
            'VI_DIEN_TU',
            'THU_HO'
        )
    ),

    CONSTRAINT CK_HopDongDien_TrangThai CHECK (
        TrangThai IN (
            'DANG_HIEU_LUC',
            'TAM_NGUNG',
            'DA_THANH_LY',
            'DA_HUY'
        )
    ),

    CONSTRAINT CK_HopDongDien_SoHoDungChung 
        CHECK (SoHoDungChung >= 1)
);
CREATE TABLE CongToDien (
    MaCT VARCHAR(20) PRIMARY KEY,
    MaHD VARCHAR(20) NOT NULL,
    LoaiCT NVARCHAR(50),
    NgayLapDat DATETIME NOT NULL DEFAULT GETDATE(),
    ChiSoBanDau INT NOT NULL DEFAULT 0,
    TinhTrang VARCHAR(30) NOT NULL DEFAULT 'DANG_SU_DUNG',
    SoSerial VARCHAR(50) NOT NULL UNIQUE,

    CONSTRAINT FK_CongToDien_HopDongDien
        FOREIGN KEY (MaHD) REFERENCES HopDongDien(MaHD),

    CONSTRAINT CK_CongToDien_ChiSoBanDau CHECK (ChiSoBanDau >= 0),

    CONSTRAINT CK_CongToDien_TinhTrang CHECK (
        TinhTrang IN ('DANG_SU_DUNG', 'TAM_NGUNG', 'DA_THAY', 'HONG')
    )
);
GO
CREATE TABLE ChiSoDien (
    MaChiSo VARCHAR(30) PRIMARY KEY,
    MaCT VARCHAR(20) NOT NULL,
    NgayGhi DATETIME NOT NULL DEFAULT GETDATE(),
    Thang INT NOT NULL,
    Nam INT NOT NULL,
    MaNV VARCHAR(20) NOT NULL,
    TrangThai VARCHAR(30) NOT NULL DEFAULT 'DA_GHI',

    CONSTRAINT FK_ChiSoDien_CongToDien
        FOREIGN KEY (MaCT) REFERENCES CongToDien(MaCT),

    CONSTRAINT FK_ChiSoDien_NhanVien
        FOREIGN KEY (MaNV) REFERENCES NhanVien(MaNV),

    CONSTRAINT UQ_ChiSoDien_CongTo_Ky 
        UNIQUE (MaCT, Thang, Nam),

    CONSTRAINT CK_ChiSoDien_Thang 
        CHECK (Thang BETWEEN 1 AND 12),

    CONSTRAINT CK_ChiSoDien_Nam 
        CHECK (Nam >= 2000),

    CONSTRAINT CK_ChiSoDien_TrangThai 
        CHECK (TrangThai IN ('DA_GHI', 'DA_LAP_HOA_DON', 'DA_HUY'))
);
CREATE TABLE CT_ChiSoDien (
    MaCTChiSo INT IDENTITY(1,1) PRIMARY KEY,
    MaChiSo VARCHAR(30) NOT NULL,
    KhungGio VARCHAR(30) NOT NULL,
    ChiSoCu INT NOT NULL,
    ChiSoMoi INT NOT NULL,

    SoDienTieuThu AS (ChiSoMoi - ChiSoCu) PERSISTED,

    CONSTRAINT FK_CTChiSoDien_ChiSoDien
        FOREIGN KEY (MaChiSo) REFERENCES ChiSoDien(MaChiSo),

    CONSTRAINT CK_CTChiSoDien_KhungGio CHECK (
        KhungGio IN (
            'TOAN_THOI_GIAN',
            'BINH_THUONG',
            'THAP_DIEM',
            'CAO_DIEM'
        )
    ),

    CONSTRAINT CK_CTChiSoDien_ChiSoCu CHECK (ChiSoCu >= 0),
    CONSTRAINT CK_CTChiSoDien_ChiSoMoi CHECK (ChiSoMoi >= 0),
    CONSTRAINT CK_CTChiSoDien_HopLe CHECK (ChiSoMoi >= ChiSoCu),

    CONSTRAINT UQ_CTChiSoDien_MaChiSo_KhungGio
        UNIQUE (MaChiSo, KhungGio)
);
CREATE TABLE BangGiaDien (
    MaBangGia VARCHAR(20) PRIMARY KEY,
    TenBangGia NVARCHAR(100) NOT NULL,
    MucDichSD VARCHAR(30) NOT NULL,
    KieuTinhGia VARCHAR(30) NOT NULL,
    NgayApDung DATETIME NOT NULL,
    NgayKetThuc DATETIME NULL,
    TrangThai BIT NOT NULL DEFAULT 1,

    CONSTRAINT CK_BangGiaDien_MucDichSD CHECK (
        MucDichSD IN (
            'SINH_HOAT',
            'KINH_DOANH',
            'SAN_XUAT',
            'HANH_CHINH'
        )
    ),

    CONSTRAINT CK_BangGiaDien_KieuTinhGia CHECK (
        KieuTinhGia IN ('BAC_THANG', 'MOT_GIA', 'THEO_KHUNG_GIO', 'THEO_CAP_DIEN_AP',  'THEO_CAP_DIEN_AP_KHUNG_GIO')
    ),

    CONSTRAINT CK_BangGiaDien_Ngay CHECK (
        NgayKetThuc IS NULL OR NgayKetThuc >= NgayApDung
    )
);
GO
CREATE TABLE BacGiaDien (
    MaBacGia VARCHAR(20) PRIMARY KEY,
    MaBangGia VARCHAR(20) NOT NULL,

    Bac INT NULL,
    TuKWh INT NULL,
    DenKWh INT NULL,

    CapDienAp VARCHAR(50) NULL,
    KhungGio VARCHAR(30) NULL,

    DonGia DECIMAL(18,2) NOT NULL,
    TrangThai BIT NOT NULL DEFAULT 1,

    CONSTRAINT FK_BacGiaDien_BangGiaDien
        FOREIGN KEY (MaBangGia) REFERENCES BangGiaDien(MaBangGia),

    CONSTRAINT CK_BacGiaDien_DonGia CHECK (DonGia >= 0),

    CONSTRAINT CK_BacGiaDien_CapDienAp CHECK (
        CapDienAp IS NULL OR CapDienAp IN (
            'TU_110KV_TRO_LEN',
            'TU_22KV_DEN_DUOI_110KV',
            'TU_6KV_DEN_DUOI_22KV',
            'DUOI_6KV'
        )
    ),

    CONSTRAINT CK_BacGiaDien_KhungGio CHECK (
        KhungGio IS NULL OR KhungGio IN (
            'TOAN_THOI_GIAN',
            'BINH_THUONG',
            'THAP_DIEM',
            'CAO_DIEM'
        )
    )
);
CREATE TABLE HoaDon (
    MaHoaDon VARCHAR(50) PRIMARY KEY,
    MaHD VARCHAR(20) NOT NULL,
    MaChiSo VARCHAR(30) NOT NULL UNIQUE,
    SoDienTieuThu INT NOT NULL,
    TrangThai VARCHAR(30) NOT NULL DEFAULT 'CHUA_THANH_TOAN',
    NgayLap DATETIME NOT NULL DEFAULT GETDATE(),
    Thang INT NOT NULL,
    Nam INT NOT NULL,
    HanTT DATETIME NOT NULL,
    TienDien DECIMAL(18,0) NOT NULL DEFAULT 0,
    TienThue DECIMAL(18,0) NOT NULL DEFAULT 0,
    TongTien AS (TienDien + TienThue) PERSISTED,

    CONSTRAINT FK_HoaDon_HopDongDien
        FOREIGN KEY (MaHD) REFERENCES HopDongDien(MaHD),

    CONSTRAINT FK_HoaDon_ChiSoDien
        FOREIGN KEY (MaChiSo) REFERENCES ChiSoDien(MaChiSo),

    CONSTRAINT UQ_HoaDon_HopDong_Ky 
        UNIQUE (MaHD, Thang, Nam),

    CONSTRAINT CK_HoaDon_SoDien CHECK (SoDienTieuThu >= 0),

    CONSTRAINT CK_HoaDon_TrangThai CHECK (
        TrangThai IN (
            'CHUA_THANH_TOAN',
            'DA_THANH_TOAN',           
            'QUA_HAN'
         )
		
    )
);
CREATE TABLE CT_HoaDon (
    MaCTHD INT IDENTITY(1,1) PRIMARY KEY,
    MaHoaDon VARCHAR(50) NOT NULL,
    MaBacGia VARCHAR(20) NOT NULL,
    Bac INT NOT NULL,
    SoKWhTinh INT NOT NULL,
    DonGia DECIMAL(18,2) NOT NULL,
    ThanhTien AS CAST(SoKWhTinh * DonGia AS DECIMAL(18,0)) PERSISTED,

    CONSTRAINT FK_CTHoaDon_HoaDon
        FOREIGN KEY (MaHoaDon) REFERENCES HoaDon(MaHoaDon),

    CONSTRAINT FK_CTHoaDon_BacGiaDien
        FOREIGN KEY (MaBacGia) REFERENCES BacGiaDien(MaBacGia),

    CONSTRAINT CK_CTHoaDon_SoKWh CHECK (SoKWhTinh >= 0),
    CONSTRAINT CK_CTHoaDon_DonGia CHECK (DonGia >= 0)
);
GO
CREATE TABLE ThanhToan (
    MaThanhToan INT IDENTITY(1,1) PRIMARY KEY,
    MaHoaDon VARCHAR(50) NOT NULL,
    MaNV VARCHAR(20) NOT NULL,
    SoTien DECIMAL(18,0) NOT NULL,
    NgayTT DATETIME NOT NULL DEFAULT GETDATE(),
    HinhThucTT VARCHAR(30) NOT NULL,
    MaGD VARCHAR(50) NULL,
    TrangThai VARCHAR(30) NOT NULL DEFAULT 'HIEU_LUC',

    CONSTRAINT FK_ThanhToan_HoaDon
        FOREIGN KEY (MaHoaDon) REFERENCES HoaDon(MaHoaDon),

    CONSTRAINT FK_ThanhToan_NhanVien
        FOREIGN KEY (MaNV) REFERENCES NhanVien(MaNV),

    CONSTRAINT CK_ThanhToan_SoTien CHECK (SoTien > 0),

    CONSTRAINT CK_ThanhToan_HinhThucTT CHECK (
        HinhThucTT IN ('TIEN_MAT', 'CHUYEN_KHOAN', 'VI_DIEN_TU', 'THU_HO')
    ),

    CONSTRAINT CK_ThanhToan_TrangThai CHECK (
        TrangThai IN ('HIEU_LUC', 'DA_HUY')
    )
);
GO
CREATE OR ALTER VIEW v_HoaDon AS
SELECT 
    hd.MaHoaDon,
    kh.MaKH,
    kh.TenChuHo,
    kh.DiaChi,
    hdd.MaHD,
    hdd.MucDichSD,
    hd.Thang,
    hd.Nam,
    hd.SoDienTieuThu,
    hd.TienDien,
    hd.TienThue,
    hd.TongTien,
    ISNULL(tt.TongDaThanhToan, 0) AS TongDaThanhToan,
    hd.TongTien - ISNULL(tt.TongDaThanhToan, 0) AS SoTienConNo,
    hd.NgayLap,
    hd.HanTT,
    CASE 
        WHEN ISNULL(tt.TongDaThanhToan, 0) >= hd.TongTien THEN N'Đã thanh toán'
        WHEN GETDATE() > hd.HanTT THEN N'Quá hạn'
        ELSE N'Chưa thanh toán'
    END AS TrangThaiHienThi
FROM HoaDon hd
JOIN HopDongDien hdd ON hd.MaHD = hdd.MaHD
JOIN KhachHang kh ON hdd.MaKH = kh.MaKH
OUTER APPLY (
    SELECT SUM(SoTien) AS TongDaThanhToan
    FROM ThanhToan tt
    WHERE tt.MaHoaDon = hd.MaHoaDon
      AND tt.TrangThai = 'HIEU_LUC'
) tt;
GO

CREATE OR ALTER PROCEDURE sp_LapHoaDonTuChiSo
    @MaChiSo VARCHAR(30),
    @VATRate DECIMAL(5,2) = 0.10
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE
        @MaCT VARCHAR(20),
        @MaHD VARCHAR(20),
        @MucDichSD VARCHAR(30),
        @CapDienAp VARCHAR(50),
        @SoHoDungChung INT,
        @Thang INT,
        @Nam INT,
        @NgayGhi DATETIME,
        @SoKWh INT,
        @MaBangGia VARCHAR(20),
        @KieuTinhGia VARCHAR(50),
        @MaHoaDon VARCHAR(50),
        @TienDien DECIMAL(18,0),
        @TienThue DECIMAL(18,0),
        @HanTT DATETIME;

    DECLARE 
        @MaBacGia VARCHAR(20),
        @Bac INT,
        @TuKWh INT,
        @DenKWh INT,
        @DonGia DECIMAL(18,2),
        @TuTinh INT,
        @DenTinh INT,
        @SoKWhTinh INT;

    BEGIN TRY
        BEGIN TRANSACTION;

        /* =====================================================
           1. LẤY THÔNG TIN KỲ CHỈ SỐ
           ===================================================== */
        SELECT
            @MaCT = cs.MaCT,
            @Thang = cs.Thang,
            @Nam = cs.Nam,
            @NgayGhi = cs.NgayGhi
        FROM ChiSoDien cs
        WHERE cs.MaChiSo = @MaChiSo
          AND cs.TrangThai <> 'DA_HUY';

        IF @MaCT IS NULL
        BEGIN
            RAISERROR(N'Không tìm thấy chỉ số điện hợp lệ.', 16, 1);
            ROLLBACK TRANSACTION;
            RETURN;
        END;

        /* =====================================================
           2. TÍNH TỔNG SỐ ĐIỆN TIÊU THỤ TỪ CT_ChiSoDien
           ===================================================== */
        SELECT 
            @SoKWh = SUM(ct.SoDienTieuThu)
        FROM CT_ChiSoDien ct
        WHERE ct.MaChiSo = @MaChiSo;

        IF @SoKWh IS NULL
        BEGIN
            RAISERROR(N'Chỉ số điện chưa có chi tiết chỉ số.', 16, 1);
            ROLLBACK TRANSACTION;
            RETURN;
        END;

        IF @SoKWh < 0
        BEGIN
            RAISERROR(N'Số điện tiêu thụ không hợp lệ.', 16, 1);
            ROLLBACK TRANSACTION;
            RETURN;
        END;

        /* =====================================================
           3. LẤY HỢP ĐỒNG TỪ CÔNG TƠ
           ===================================================== */
        SELECT 
            @MaHD = ct.MaHD
        FROM CongToDien ct
        WHERE ct.MaCT = @MaCT;

        IF @MaHD IS NULL
        BEGIN
            RAISERROR(N'Không tìm thấy hợp đồng của công tơ.', 16, 1);
            ROLLBACK TRANSACTION;
            RETURN;
        END;

        /* =====================================================
           4. LẤY THÔNG TIN HỢP ĐỒNG
           ===================================================== */
        SELECT 
            @MucDichSD = hd.MucDichSD,
            @CapDienAp = hd.CapDienAp,
            @SoHoDungChung = hd.SoHoDungChung
        FROM HopDongDien hd
        WHERE hd.MaHD = @MaHD
          AND hd.TrangThai = 'DANG_HIEU_LUC';

        IF @MucDichSD IS NULL
        BEGIN
            RAISERROR(N'Hợp đồng không tồn tại hoặc không còn hiệu lực.', 16, 1);
            ROLLBACK TRANSACTION;
            RETURN;
        END;

        /* =====================================================
           5. LẤY BẢNG GIÁ ĐANG ÁP DỤNG THEO NGÀY GHI CHỈ SỐ
           ===================================================== */
        SELECT TOP 1
            @MaBangGia = bg.MaBangGia,
            @KieuTinhGia = bg.KieuTinhGia
        FROM BangGiaDien bg
        WHERE bg.MucDichSD = @MucDichSD
          AND bg.TrangThai = 1
          AND bg.NgayApDung <= @NgayGhi
          AND (bg.NgayKetThuc IS NULL OR bg.NgayKetThuc >= @NgayGhi)
        ORDER BY bg.NgayApDung DESC;

        IF @MaBangGia IS NULL
        BEGIN
            RAISERROR(N'Không tìm thấy bảng giá điện đang áp dụng.', 16, 1);
            ROLLBACK TRANSACTION;
            RETURN;
        END;

        /* =====================================================
           6. KIỂM TRA HÓA ĐƠN ĐÃ TỒN TẠI CHƯA
           ===================================================== */
        SELECT 
            @MaHoaDon = MaHoaDon
        FROM HoaDon
        WHERE MaChiSo = @MaChiSo;

        IF @MaHoaDon IS NOT NULL
        BEGIN
            IF EXISTS (
                SELECT 1
                FROM ThanhToan
                WHERE MaHoaDon = @MaHoaDon
                  AND TrangThai = 'HIEU_LUC'
            )
            BEGIN
                RAISERROR(N'Hóa đơn đã có thanh toán, không thể lập lại.', 16, 1);
                ROLLBACK TRANSACTION;
                RETURN;
            END;

            DELETE FROM CT_HoaDon
            WHERE MaHoaDon = @MaHoaDon;

            UPDATE HoaDon
            SET 
                SoDienTieuThu = @SoKWh,
                TienDien = 0,
                TienThue = 0,
                TrangThai = 'CHUA_THANH_TOAN'
            WHERE MaHoaDon = @MaHoaDon;
        END
        ELSE
        BEGIN
            SET @MaHoaDon = 'HD-' 
                + CAST(@Nam AS VARCHAR(4)) + '-' 
                + RIGHT('0' + CAST(@Thang AS VARCHAR(2)), 2) + '-' 
                + @MaChiSo;

            SET @HanTT = DATEADD(DAY, 15, GETDATE());

            INSERT INTO HoaDon (
                MaHoaDon,
                MaHD,
                MaChiSo,
                SoDienTieuThu,
                TrangThai,
                NgayLap,
                Thang,
                Nam,
                HanTT,
                TienDien,
                TienThue
            )
            VALUES (
                @MaHoaDon,
                @MaHD,
                @MaChiSo,
                @SoKWh,
                'CHUA_THANH_TOAN',
                GETDATE(),
                @Thang,
                @Nam,
                @HanTT,
                0,
                0
            );
        END;

        /* =====================================================
           7. TÍNH TIỀN THEO KIỂU GIÁ
           ===================================================== */

        /* ===============================
           7.1. Tính giá bậc thang
           Dùng cho điện sinh hoạt
           =============================== */
        IF @KieuTinhGia = 'BAC_THANG'
        BEGIN
            DECLARE cur_Bac CURSOR FOR
                SELECT MaBacGia, Bac, TuKWh, DenKWh, DonGia
                FROM BacGiaDien
                WHERE MaBangGia = @MaBangGia
                  AND TrangThai = 1
                ORDER BY Bac;

            OPEN cur_Bac;

            FETCH NEXT FROM cur_Bac
            INTO @MaBacGia, @Bac, @TuKWh, @DenKWh, @DonGia;

            WHILE @@FETCH_STATUS = 0
            BEGIN
                /*
                   Với nhiều hộ dùng chung:
                   Bậc 1: 1 - 50 nếu 3 hộ => 1 - 150
                   Bậc 2: 51 - 100 nếu 3 hộ => 151 - 300
                */

                SET @TuTinh = ((@TuKWh - 1) * @SoHoDungChung) + 1;

                SET @DenTinh =
                    CASE
                        WHEN @DenKWh IS NULL THEN NULL
                        ELSE @DenKWh * @SoHoDungChung
                    END;

                IF @SoKWh >= @TuTinh
                BEGIN
                    SET @SoKWhTinh =
                        CASE
                            WHEN @DenTinh IS NULL 
                                THEN @SoKWh - @TuTinh + 1

                            WHEN @SoKWh >= @DenTinh 
                                THEN @DenTinh - @TuTinh + 1

                            ELSE @SoKWh - @TuTinh + 1
                        END;

                    IF @SoKWhTinh > 0
                    BEGIN
                        INSERT INTO CT_HoaDon (
                            MaHoaDon,
                            MaBacGia,
                            Bac,
                            SoKWhTinh,
                            DonGia
                        )
                        VALUES (
                            @MaHoaDon,
                            @MaBacGia,
                            ISNULL(@Bac, 1),
                            @SoKWhTinh,
                            @DonGia
                        );
                    END;
                END;

                FETCH NEXT FROM cur_Bac
                INTO @MaBacGia, @Bac, @TuKWh, @DenKWh, @DonGia;
            END;

            CLOSE cur_Bac;
            DEALLOCATE cur_Bac;
        END

        /* ===============================
           7.2. Tính một giá
           =============================== */
        ELSE IF @KieuTinhGia = 'MOT_GIA'
        BEGIN
            SELECT TOP 1
                @MaBacGia = MaBacGia,
                @Bac = ISNULL(Bac, 1),
                @DonGia = DonGia
            FROM BacGiaDien
            WHERE MaBangGia = @MaBangGia
              AND TrangThai = 1
              AND (
                    CapDienAp = @CapDienAp
                    OR CapDienAp IS NULL
                  )
              AND (
                    KhungGio = 'TOAN_THOI_GIAN'
                    OR KhungGio IS NULL
                  )
            ORDER BY 
                CASE WHEN CapDienAp = @CapDienAp THEN 0 ELSE 1 END,
                Bac;

            IF @MaBacGia IS NULL
            BEGIN
                RAISERROR(N'Không tìm thấy đơn giá điện.', 16, 1);
                ROLLBACK TRANSACTION;
                RETURN;
            END;

            INSERT INTO CT_HoaDon (
                MaHoaDon,
                MaBacGia,
                Bac,
                SoKWhTinh,
                DonGia
            )
            VALUES (
                @MaHoaDon,
                @MaBacGia,
                ISNULL(@Bac, 1),
                @SoKWh,
                @DonGia
            );
        END

        /* ===============================
           7.3. Tính theo cấp điện áp
           Dùng cho hành chính hoặc một số loại giá theo cấp điện áp
           =============================== */
        ELSE IF @KieuTinhGia = 'THEO_CAP_DIEN_AP'
        BEGIN
            SELECT TOP 1
                @MaBacGia = MaBacGia,
                @Bac = ISNULL(Bac, 1),
                @DonGia = DonGia
            FROM BacGiaDien
            WHERE MaBangGia = @MaBangGia
              AND TrangThai = 1
              AND CapDienAp = @CapDienAp
              AND (
                    KhungGio = 'TOAN_THOI_GIAN'
                    OR KhungGio IS NULL
                  )
            ORDER BY Bac;

            IF @MaBacGia IS NULL
            BEGIN
                RAISERROR(N'Không tìm thấy đơn giá theo cấp điện áp.', 16, 1);
                ROLLBACK TRANSACTION;
                RETURN;
            END;

            INSERT INTO CT_HoaDon (
                MaHoaDon,
                MaBacGia,
                Bac,
                SoKWhTinh,
                DonGia
            )
            VALUES (
                @MaHoaDon,
                @MaBacGia,
                ISNULL(@Bac, 1),
                @SoKWh,
                @DonGia
            );
        END

        /* ===============================
           7.4. Tính theo khung giờ
           Không xét cấp điện áp
           =============================== */
        ELSE IF @KieuTinhGia = 'THEO_KHUNG_GIO'
        BEGIN
            INSERT INTO CT_HoaDon (
                MaHoaDon,
                MaBacGia,
                Bac,
                SoKWhTinh,
                DonGia
            )
            SELECT
                @MaHoaDon,
                bg.MaBacGia,
                ISNULL(bg.Bac, 1),
                cts.SoDienTieuThu,
                bg.DonGia
            FROM CT_ChiSoDien cts
            JOIN BacGiaDien bg
                ON bg.MaBangGia = @MaBangGia
               AND bg.KhungGio = cts.KhungGio
               AND bg.TrangThai = 1
            WHERE cts.MaChiSo = @MaChiSo
              AND cts.SoDienTieuThu > 0;

            IF NOT EXISTS (
                SELECT 1
                FROM CT_HoaDon
                WHERE MaHoaDon = @MaHoaDon
            )
            BEGIN
                RAISERROR(N'Không tìm thấy đơn giá theo khung giờ.', 16, 1);
                ROLLBACK TRANSACTION;
                RETURN;
            END;
        END

        /* ===============================
           7.5. Tính theo cấp điện áp + khung giờ
           Dùng cho kinh doanh, sản xuất
           =============================== */
        ELSE IF @KieuTinhGia = 'THEO_CAP_DIEN_AP_KHUNG_GIO'
        BEGIN
            INSERT INTO CT_HoaDon (
                MaHoaDon,
                MaBacGia,
                Bac,
                SoKWhTinh,
                DonGia
            )
            SELECT
                @MaHoaDon,
                bg.MaBacGia,
                ISNULL(bg.Bac, 1),
                cts.SoDienTieuThu,
                bg.DonGia
            FROM CT_ChiSoDien cts
            JOIN BacGiaDien bg
                ON bg.MaBangGia = @MaBangGia
               AND bg.CapDienAp = @CapDienAp
               AND bg.KhungGio = cts.KhungGio
               AND bg.TrangThai = 1
            WHERE cts.MaChiSo = @MaChiSo
              AND cts.SoDienTieuThu > 0;

            IF NOT EXISTS (
                SELECT 1
                FROM CT_HoaDon
                WHERE MaHoaDon = @MaHoaDon
            )
            BEGIN
                RAISERROR(N'Không tìm thấy đơn giá theo cấp điện áp và khung giờ.', 16, 1);
                ROLLBACK TRANSACTION;
                RETURN;
            END;
        END

        /* ===============================
           7.6. Kiểu giá không hỗ trợ
           =============================== */
        ELSE
        BEGIN
            RAISERROR(N'Kiểu tính giá chưa được hỗ trợ.', 16, 1);
            ROLLBACK TRANSACTION;
            RETURN;
        END;

        /* =====================================================
           8. CẬP NHẬT TỔNG TIỀN HÓA ĐƠN
           ===================================================== */
        SELECT 
            @TienDien = ISNULL(SUM(ThanhTien), 0)
        FROM CT_HoaDon
        WHERE MaHoaDon = @MaHoaDon;

        SET @TienThue = CAST(@TienDien * @VATRate AS DECIMAL(18,0));

        UPDATE HoaDon
        SET 
            SoDienTieuThu = @SoKWh,
            TienDien = @TienDien,
            TienThue = @TienThue,
            TrangThai = 'CHUA_THANH_TOAN'
        WHERE MaHoaDon = @MaHoaDon;

        UPDATE ChiSoDien
        SET TrangThai = 'DA_LAP_HOA_DON'
        WHERE MaChiSo = @MaChiSo;

        COMMIT TRANSACTION;

        SELECT *
        FROM v_HoaDon
        WHERE MaHoaDon = @MaHoaDon;

    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;

        DECLARE @ErrorMessage NVARCHAR(4000);
        SET @ErrorMessage = ERROR_MESSAGE();

        RAISERROR(@ErrorMessage, 16, 1);
    END CATCH
END;
GO
CREATE OR ALTER PROCEDURE sp_CapNhatHoaDonQuaHan
AS
BEGIN
    UPDATE HoaDon
    SET TrangThai = 'QUA_HAN'
    WHERE TrangThai = 'CHUA_THANH_TOAN'
      AND GETDATE() > HanTT;
END;
GO

INSERT INTO NhanVien (
    MaNV, TenDangNhap, MatKhau, HoTen, SDT, Email, VaiTro
)
VALUES
('NV001', 'admin', '123456', N'Quản trị hệ thống', '0900000001', 'admin@example.com', 'ADMIN'),
('NV002', 'nhanvien', '123456', N'Nhân viên điện xã', '0900000002', 'nhanvien@example.com', 'NHAN_VIEN');

INSERT INTO KhachHang (
    MaKH, TenChuHo, DiaChi, SDT
)
VALUES
('KH001', N'Nguyễn Văn A', N'Thôn KN1', '0981234567'),
('KH002', N'Trần Thị B', N'Thôn KN2', '0977654321'),
('KH003', N'Phạm Văn C', N'Thôn KN3', '0912345678');
GO

INSERT INTO HopDongDien (
    MaHD, MaKH, NgayKy, NgayBatDau, DiaDiem, 
    MucDichSD, CapDienAp, SoHoDungChung, HinhThucTT, TrangThai
)
VALUES
('HD001', 'KH001', GETDATE(), GETDATE(), N'Thôn KN1', 
 'SINH_HOAT', 'DUOI_6KV', 1, 'TIEN_MAT', 'DANG_HIEU_LUC'),

('HD002', 'KH002', GETDATE(), GETDATE(), N'Thôn KN2', 
 'SINH_HOAT', 'DUOI_6KV', 2, 'TIEN_MAT', 'DANG_HIEU_LUC'),

('HD003', 'KH003', GETDATE(), GETDATE(), N'Cửa hàng tạp hóa thôn KN3', 
 'KINH_DOANH', 'DUOI_6KV', 1, 'CHUYEN_KHOAN', 'DANG_HIEU_LUC');

INSERT INTO CongToDien (
    MaCT, MaHD, LoaiCT, NgayLapDat, ChiSoBanDau, TinhTrang, SoSerial
)
VALUES
('CT001', 'HD001', N'Công tơ 1 pha', GETDATE(), 100, 'DANG_SU_DUNG', 'SR001'),
('CT002', 'HD002', N'Công tơ 1 pha', GETDATE(), 50, 'DANG_SU_DUNG', 'SR002'),
('CT003', 'HD003', N'Công tơ 1 pha', GETDATE(), 200, 'DANG_SU_DUNG', 'SR003');
GO

/* Bảng giá sinh hoạt bậc thang */
INSERT INTO BangGiaDien (
    MaBangGia, TenBangGia, MucDichSD, KieuTinhGia, NgayApDung, TrangThai
)
VALUES
('BG_SH_2025', N'Bảng giá sinh hoạt 2025', 'SINH_HOAT', 'BAC_THANG', '2025-01-01', 1),
('BG_SX_2025', N'Bảng giá sản xuất 2025', 'SAN_XUAT', 'THEO_CAP_DIEN_AP_KHUNG_GIO', '2025-01-01', 1),
('BG_KD_2025', N'Bảng giá kinh doanh 2025', 'KINH_DOANH', 'THEO_CAP_DIEN_AP_KHUNG_GIO', '2025-01-01', 1),
('BG_HC_2025', N'Bảng giá hành chính 2025', 'HANH_CHINH', 'THEO_CAP_DIEN_AP', '2025-01-01', 1);
INSERT INTO BacGiaDien (
    MaBacGia, MaBangGia, Bac, TuKWh, DenKWh, CapDienAp, KhungGio, DonGia
)
VALUES
('SH_B1', 'BG_SH_2025', 1, 1,   50,  NULL, 'TOAN_THOI_GIAN', 1806),
('SH_B2', 'BG_SH_2025', 2, 51,  100, NULL, 'TOAN_THOI_GIAN', 1866),
('SH_B3', 'BG_SH_2025', 3, 101, 200, NULL, 'TOAN_THOI_GIAN', 2167),
('SH_B4', 'BG_SH_2025', 4, 201, 300, NULL, 'TOAN_THOI_GIAN', 2729),
('SH_B5', 'BG_SH_2025', 5, 301, 400, NULL, 'TOAN_THOI_GIAN', 3050),
('SH_B6', 'BG_SH_2025', 6, 401, NULL, NULL, 'TOAN_THOI_GIAN', 3151),
('KD_D6_BT', 'BG_KD_2025', 1, NULL, NULL, 'DUOI_6KV', 'BINH_THUONG', 3152),
('KD_D6_TD', 'BG_KD_2025', 1, NULL, NULL, 'DUOI_6KV', 'THAP_DIEM',   1918),
('KD_D6_CD', 'BG_KD_2025', 1, NULL, NULL, 'DUOI_6KV', 'CAO_DIEM',    5422),
('SX_D6_BT', 'BG_SX_2025', 1, NULL, NULL, 'DUOI_6KV', 'BINH_THUONG', 1987),
('SX_D6_TD', 'BG_SX_2025', 1, NULL, NULL, 'DUOI_6KV', 'THAP_DIEM',   1300),
('SX_D6_CD', 'BG_SX_2025', 1, NULL, NULL, 'DUOI_6KV', 'CAO_DIEM',    3640),
('HC_D6', 'BG_HC_2025', 1, NULL, NULL, 'DUOI_6KV', 'TOAN_THOI_GIAN', 2226);
INSERT INTO ChiSoDien (
    MaChiSo, MaCT, NgayGhi, Thang, Nam, MaNV
)
VALUES
('CS001', 'CT001', GETDATE(), 12, 2025, 'NV002'),
('CS002', 'CT002', GETDATE(), 12, 2025, 'NV002');
INSERT INTO CT_ChiSoDien (
    MaChiSo, KhungGio, ChiSoCu, ChiSoMoi
)
VALUES
('CS001', 'TOAN_THOI_GIAN', 100, 180),
('CS002', 'TOAN_THOI_GIAN', 50, 260);

EXEC sp_LapHoaDonTuChiSo 'CS001';
EXEC sp_LapHoaDonTuChiSo 'CS002';

GO

SELECT * FROM v_HoaDon;
SELECT * FROM CT_HoaDon;
GO

EXEC sp_XacNhanThanhToan 
    @MaHoaDon = 'HD-2025-12-CS001',
    @MaNV = 'NV002',
    @SoTien = 100000,
    @HinhThucTT = 'TIEN_MAT',
    @MaGD = NULL;
GO

SELECT * FROM v_HoaDon;
GO
-- Lập hóa đơn từ kỳ chỉ số sinh hoạt
EXEC sp_LapHoaDonTuChiSo 'CS001';

-- Lập hóa đơn từ kỳ chỉ số kinh doanh/sản xuất theo khung giờ
EXEC sp_LapHoaDonTuChiSo 'CS002';

SELECT * FROM v_HoaDon;
SELECT * FROM CT_HoaDon;
EXEC sp_CapNhatHoaDonQuaHan;