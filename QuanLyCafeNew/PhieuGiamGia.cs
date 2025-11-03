namespace QuanLyCafeNew
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("PhieuGiamGia")]
    public partial class PhieuGiamGia
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public PhieuGiamGia()
        {
            HoaDons = new HashSet<HoaDon>();
        }

        [Key]
        [StringLength(32)]
        public string MaPhieu { get; set; }

        [Required]
        [StringLength(256)]
        public string TenChienDich { get; set; }

        public int LoaiGiamGia { get; set; }

        public decimal GiaTriGiam { get; set; }

        public decimal? DonHangToiThieu { get; set; }

        public decimal? GiamToiDa { get; set; }

        public DateTime NgayBatDau { get; set; }

        public DateTime NgayKetThuc { get; set; }

        public int? SoLuongToiDa { get; set; }

        public int? SoLuongDaDung { get; set; }

        public bool? TrangThai { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<HoaDon> HoaDons { get; set; }
    }
}
