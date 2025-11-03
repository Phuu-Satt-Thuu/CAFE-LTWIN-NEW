namespace QuanLyCafeNew
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("LoaiDoUong")]
    public partial class LoaiDoUong
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public LoaiDoUong()
        {
            DoUongs = new HashSet<DoUong>();
        }

        [Key]
        [StringLength(32)]
        public string MaLoai { get; set; }

        [Required]
        [StringLength(256)]
        public string TenLoai { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<DoUong> DoUongs { get; set; }
    }
}
