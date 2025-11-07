namespace QuanLyCafeNew
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("NhanVien")]
    public partial class NhanVien
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public NhanVien()
        {
            HoaDons = new HashSet<HoaDon>();
        }

        [Key]
        [StringLength(32)]
        public string MaNV { get; set; }

        [Required]
        [StringLength(256)]
        public string TenNV { get; set; }

        [StringLength(256)]
        public string MatKhau { get; set; }

        [StringLength(16)]
        public string SDT { get; set; }

        [StringLength(256)]
        public string DiaChi { get; set; }

        [StringLength(50)]
        public string ChucVu { get; set; }

        public DateTime? NgaySinh { get; set; }

        [StringLength(100)]
        public string Email { get; set; }

        public double? Luong { get; set; }

        [StringLength(100)]
        public string TenNganHang { get; set; }

        [StringLength(50)]
        public string SoTaiKhoanNH { get; set; }

        [StringLength(100)]
        public string TenTaiKhoan { get; set; }


        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<HoaDon> HoaDons { get; set; }
    }
}
