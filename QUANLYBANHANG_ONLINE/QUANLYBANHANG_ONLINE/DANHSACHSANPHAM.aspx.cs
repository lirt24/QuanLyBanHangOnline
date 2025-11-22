using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using QUANLYBANHANG_ONLINE.App_Code; // Đảm bảo bạn đã using lớp CART

namespace QUANLYBANHANG_ONLINE
{
    public partial class DANHSACHSANPHAM : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // TOÀN BỘ logic tải dữ liệu PHẢI nằm trong !IsPostBack
            // để tránh lỗi "Invalid postback or callback argument"
            if (!IsPostBack)
            {
                XULYDULIEU xuly = new XULYDULIEU();
                String madanhmuc = Request.QueryString.Get("MADANHMUC");

                // Đặt các thuộc tính chung ra ngoài
                this.DataList1.RepeatColumns = 3;

                // KIỂM TRA: Người dùng có bấm vào một danh mục không?
                if (!string.IsNullOrEmpty(madanhmuc))
                {
                    // CÓ: Tải sản phẩm theo danh mục (Logic từ Trang 32)
                    String SQL = "SELECT * FROM tbSANPHAM WHERE MADANHMUC=" + madanhmuc;
                    this.DataList1.DataSource = xuly.getTable(SQL);
                }
                else
                {
                    // KHÔNG: Tải tất cả sản phẩm (Logic từ Trang 23)
                    SqlParameter[] pr = new SqlParameter[1];
                    pr[0] = new SqlParameter("@MASANPHAM", DBNull.Value);
                    this.DataList1.DataSource = xuly.getTable("psGetTableSANPHAM", pr);
                }

                // Chỉ gọi DataBind() MỘT LẦN ở cuối
                this.DataList1.DataBind();
            }
            // Không viết code DataBind() ở ngoài này
        }

        // Dán hàm Imagecart_Click bạn đã tạo ở bước trước vào đây
        protected void Imagecart_Click(object sender, ImageClickEventArgs e)
        {
            // === BƯỚC 1: LẤY MASANPHAM TỪ NÚT ĐÃ BẤM ===
            ImageButton btn = (ImageButton)sender;
            string masanpham = btn.CommandArgument;

            // === BƯỚC 2: LẤY THÔNG TIN SẢN PHẨM TỪ CSDL ===
            XULYDULIEU xuly = new XULYDULIEU();
            SqlParameter[] pr = new SqlParameter[1];
            pr[0] = new SqlParameter("@MASANPHAM", masanpham);

            DataTable tbSANPHAM = xuly.getTable("psGetTableSANPHAM", pr);

            // === BƯỚC 3: LẤY GIỎ HÀNG TỪ SESSION ===
            Session.Timeout = 2;
            CART cart;

            if (Session["CART"] != null)
            {
                cart = (CART)Session["CART"];
            }
            else
            {
                cart = new CART();
            }

            // === BƯỚC 4: THÊM SẢN PHẨM VÀO GIỎ ===
            if (tbSANPHAM != null && tbSANPHAM.Rows.Count > 0)
            {
                string tensanpham = tbSANPHAM.Rows[0]["TENSANPHAM"].ToString();
                double dongia = Double.Parse(tbSANPHAM.Rows[0]["DONGIA"].ToString());
                string hinhanh = tbSANPHAM.Rows[0]["HINHANH"].ToString();

                cart.AddCart(masanpham, tensanpham, hinhanh, 1, dongia);

                Session["CART"] = cart;
                Response.Redirect("pageGIOHANG.aspx");
            }
        }
    }
}