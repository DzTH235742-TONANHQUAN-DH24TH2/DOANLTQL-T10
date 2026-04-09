using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyCuaHangXeMayDien.Data
{
    [Table("LichSu")]
    public class LichSu
    {
        [Key]
        public int ID { get; set; }

        public DateTime ThoiGian { get; set; }

        public int NhanVienID { get; set; }

        [ForeignKey("NhanVienID")]
        public virtual NhanVien NhanVien { get; set; }

        [StringLength(255)]
        public string HanhDong { get; set; }
    }
}