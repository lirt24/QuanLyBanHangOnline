using QUANLYBANHANG_ONLINE_MVC;
using System;
using System.Collections.Generic;

namespace QUANLYBANHANG_MVC.Models
{
    public partial class TbDanhmuc
    {
        public int Madanhmuc { get; set; }

        public string Tendanhmuc { get; set; }

        public int Danhmuccha { get; set; }

        public string Mota { get; set; }

        public virtual ICollection<tbSANPHAM> TbSanphams { get; set; } = new List<tbSANPHAM>();
    }
}
