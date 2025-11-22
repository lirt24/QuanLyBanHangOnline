using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

namespace QUANLYBANHANG_ONLINE
{
    public partial class CHITIETSANPHAM : System.Web.UI.Page
    {
        DataTable tbSANPHAM;
        App_Code.CART cart;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadProductDetail(); // ✅ Gọi đúng như tài liệu
            }
        }

        private void LoadProductDetail()
        {
            try
            {
                XULYDULIEU xuly = new XULYDULIEU();
                string masanpham = Request.QueryString["MASANPHAM"];

                if (!string.IsNullOrEmpty(masanpham))
                {
                    SqlParameter[] pr = { new SqlParameter("@MASANPHAM", masanpham) };

                    tbSANPHAM = xuly.getTable("psGetTableSANPHAM", pr);

                    if (tbSANPHAM != null && tbSANPHAM.Rows.Count > 0)
                    {
                        Repeater1.DataSource = tbSANPHAM;
                        Repeater1.DataBind();

                        // Lưu dữ liệu sản phẩm hiện tại để dùng cho Add to Cart
                        Session["CURRENT_PRODUCT"] = tbSANPHAM;
                    }
                    else
                    {
                        Response.Write("<script>alert('Không tìm thấy sản phẩm!');</script>");
                    }
                }
            }
            catch (Exception ex)
            {
                Response.Write("Lỗi load sản phẩm: " + ex.Message);
            }
        }

        protected void Imagecart_Click(object sender, EventArgs e)
        {
            try
            {
                Session.Timeout = 20; // giữ giỏ hàng trong 20 phút

                // Lấy thông tin sản phẩm đã lưu
                DataTable productData = Session["CURRENT_PRODUCT"] as DataTable;

                if (productData != null && productData.Rows.Count > 0)
                {
                    string masanpham = productData.Rows[0]["MASANPHAM"].ToString();
                    string tensanpham = productData.Rows[0]["TENSANPHAM"].ToString();
                    double dongia = Convert.ToDouble(productData.Rows[0]["DONGIA"]);
                    string hinhanh = productData.Rows[0]["HINHANH"].ToString();

                    // Tạo hoặc lấy giỏ hàng hiện tại
                    if (Session["CART"] != null)
                        cart = (App_Code.CART)Session["CART"];
                    else
                        cart = new App_Code.CART();

                    // Thêm sản phẩm vào giỏ hàng
                    cart.AddCart(masanpham, tensanpham, hinhanh, 1, dongia);
                    Session["CART"] = cart;

                    Response.Redirect("pageGIOHANG.aspx");
                }
                else
                {
                    // Nếu Session rỗng, nạp lại sản phẩm
                    LoadProductDetail();
                }
            }
            catch (Exception ex)
            {
                Response.Write("Lỗi thêm vào giỏ hàng: " + ex.Message);
            }
        }
    }
}
