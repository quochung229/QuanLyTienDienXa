
INSERT INTO NhanVien (
    MaNV, TenDangNhap, MatKhau, HoTen, SDT, Email, VaiTro
)
VALUES


('NV005', 'nv5', '123456', N'Phạm Văn F', '0900000005', 'nv5@gmail.com', 'NHAN_VIEN'),
('NV006', 'nv6', '123456', N'Hoàng Văn G', '0900000006', 'nv6@gmail.com', 'NHAN_VIEN'),
('NV007', 'nv7', '123456', N'Trần Văn H', '0900000007', 'nv7@gmail.com', 'NHAN_VIEN');
INSERT INTO KhachHang (
    MaKH, TenChuHo, DiaChi, SDT
)
VALUES

('KH005', N'Ngô Thị E', N'Thôn KN5', '0912345678'),
('KH006', N'Vũ Văn F', N'Thôn KN6', '0923456789'),
('KH007', N'Phan Thị G', N'Thôn KN7', '0934567890'),
('KH008', N'Bùi Văn H', N'Thôn KN8', '0945678901');

INSERT INTO HopDongDien (
    MaHD, MaKH, DiaDiem, MucDichSD, CapDienAp, SoHoDungChung, HinhThucTT, TrangThai
)
VALUES


('HD006', 'KH006', N'DN nhỏ KN6', 'KINH_DOANH', 'DUOI_6KV', 1, 'CHUYEN_KHOAN', 'DANG_HIEU_LUC'),
('HD007', 'KH007', N'Xưởng KN7', 'SAN_XUAT', 'DUOI_6KV', 1, 'CHUYEN_KHOAN', 'DANG_HIEU_LUC'),
('HD008', 'KH008', N'UBND KN8', 'HANH_CHINH', 'DUOI_6KV', 1, 'TIEN_MAT', 'DANG_HIEU_LUC');

INSERT INTO CongToDien ( MaCT, MaHD, LoaiCT, ChiSoBanDau, TinhTrang, SoSerial
)
VALUES
('CT004', 'HD004', N'Công tơ 1 pha', 120, 'DANG_SU_DUNG', 'SR004'),
('CT005', 'HD005', N'Công tơ 1 pha', 80, 'DANG_SU_DUNG', 'SR005'),
('CT006', 'HD006', N'Công tơ 3 pha', 300, 'DANG_SU_DUNG', 'SR006'),
('CT007', 'HD007', N'Công tơ 3 pha', 500, 'DANG_SU_DUNG', 'SR007'),
('CT008', 'HD008', N'Công tơ 1 pha', 60, 'DANG_SU_DUNG', 'SR008');

INSERT INTO ChiSoDien (
    MaChiSo, MaCT, Thang, Nam, MaNV
)
VALUES
('CS003', 'CT003', 1, 2026, 'NV002'),
('CS004', 'CT004', 1, 2026, 'NV003'),
('CS005', 'CT005', 1, 2026, 'NV004'),
('CS006', 'CT006', 1, 2026, 'NV005'),
('CS007', 'CT007', 1, 2026, 'NV006');

INSERT INTO CT_ChiSoDien (
    MaChiSo, KhungGio, ChiSoCu, ChiSoMoi
)
VALUES
('CS003', 'TOAN_THOI_GIAN', 200, 260),
('CS004', 'TOAN_THOI_GIAN', 120, 200),
('CS005', 'TOAN_THOI_GIAN', 80, 150),
('CS006', 'BINH_THUONG', 300, 400),
('CS006', 'THAP_DIEM', 100, 150);




