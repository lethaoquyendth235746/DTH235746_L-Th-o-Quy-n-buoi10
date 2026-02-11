using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyBanHang.Data
{
    public class DanhSachSanPham
    {
        
            public int ID { get; set; }
            public int HangSanXuatID { get; set; }
            public string TenHangSanXuat { get; set; }
            public int LoaiSanPhamID { get; set; }
            public string TenLoai { get; set; }
            public string TenSanPham { get; set; }
            public int DonGia { get; set; }
            public int SoLuong { get; set; }
            public string? HinhAnh { get; set; }
            public string? MoTa { get; set; }
        
    }
}
