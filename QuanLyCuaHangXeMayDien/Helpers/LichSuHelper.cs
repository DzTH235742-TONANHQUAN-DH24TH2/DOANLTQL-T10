using QuanLyCuaHangXeMayDien.Data;
using System;

namespace QuanLyCuaHangXeMayDien.Helpers
{
    public static class LichSuHelper
    {
        public static int CurrentNhanVienID { get; set; }

        public static void GhiLog(string hanhDong)
        {
            if (CurrentNhanVienID <= 0) return;

            using (var context = new QLXMDDbContext())
            {
                var ls = new LichSu
                {
                    ThoiGian = DateTime.Now,
                    NhanVienID = CurrentNhanVienID,
                    HanhDong = hanhDong
                };
                context.LichSus.Add(ls);
                context.SaveChanges();
            }
        }
    }
}