namespace QuanLyCafeNew
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("DoUong")]
    public partial class DoUong
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public DoUong()
        {
            ChiTietHoaDons = new HashSet<ChiTietHoaDon>();
        }

        [Key]
        [StringLength(32)]
        public string MaDU { get; set; }

        [Required]
        [StringLength(256)]
        public string TenDU { get; set; }

        [StringLength(32)]
        public string MaLoai { get; set; }

        public decimal? DonGia { get; set; }

        [StringLength(512)]
        public string HinhAnh { get; set; }

        [StringLength(50)]
        public string SizeSP { get; set; }        

        public int? TonKhoSP { get; set; }      

        public int? DaBanSP { get; set; }         

        [StringLength(50)]
        public string TrangThaiSP { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ChiTietHoaDon> ChiTietHoaDons { get; set; }

        public virtual LoaiDoUong LoaiDoUong { get; set; }
    }
}
