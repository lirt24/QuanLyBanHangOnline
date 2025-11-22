using QUANLYBANHANG_ONLINE_MVC;
using System;
using System.Collections.Generic;

namespace QUANLYBANHANG_MVC.Models
{

    public partial class TbSanpham
    {
        public int Masanpham { get; set; }

        public string Tensanpham { get; set; }

        public decimal Dongia { get; set; }

        public decimal Soluong { get; set; }

        public string Hinhanh { get; set; }

        public string Mota { get; set; }

        public int? Madanhmuc { get; set; }

        public virtual TbDanhmuc MadanhmucNavigation { get; set; }

        public virtual ICollection<tbCHITIETHOADON> TbChitiethoadons { get; set; } = new List<tbCHITIETHOADON>();
    }
}
