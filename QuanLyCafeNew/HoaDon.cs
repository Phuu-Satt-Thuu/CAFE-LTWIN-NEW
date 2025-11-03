namespace QuanLyCafeNew
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("HoaDon")]
    public partial class HoaDon
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public HoaDon()
        {
            ChiTietHoaDons = new HashSet<ChiTietHoaDon>();
        }

        [Key]
        [StringLength(32)]
        public string MaHD { get; set; }

        public DateTime? NgayLap { get; set; }

        [StringLength(32)]
        public string MaNV { get; set; }

        [StringLength(32)]
        public string MaKH { get; set; }

        [StringLength(32)]
        public string MaBan { get; set; }

        public decimal? TamTinh { get; set; }

        [StringLength(32)]
        public string MaPhieu { get; set; }

        public decimal? TienGiamGia { get; set; }

        public int? DiemSuDung { get; set; }

        public decimal? TienGiamTuDiem { get; set; }

        public decimal? TongTien { get; set; }

        public int? DiemTichLuy { get; set; }

        public bool? TrangThai { get; set; }

        public virtual Ban Ban { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ChiTietHoaDon> ChiTietHoaDons { get; set; }

        public virtual KhachHang KhachHang { get; set; }

        public virtual NhanVien NhanVien { get; set; }

        public virtual PhieuGiamGia PhieuGiamGia { get; set; }
    }
}
