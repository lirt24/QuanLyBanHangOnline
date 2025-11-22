using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace QUANLYBANHANG_ONLINE
{
    public partial class pageGIOHANG : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["LOGIN"]!= null)
            {
                DataTable tbLogin = (DataTable)Session["LOGIN"];
                if (!IsPostBack && tbLogin.Rows.Count > 0)
                {
                    LoadCart();
                }
            }
            else
            {
                Response.Redirect("DANHSACHSANPHAM.aspx");
            }
            if (Session["CART"] != null)
            {
                App_Code.CART cart = (App_Code.CART)Session["CART"];
                this.grvCART.DataSource = cart.LISTCARTS.Values.ToList();
                this.grvCART.DataBind();
                this.grvCART.FooterRow.Cells[3].Text = "Tổng tiền:";
                this.grvCART.FooterRow.Cells[4].Text = cart.TotalBill().ToString();
            }
        }

        protected void grvCART_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void btnDELETE_Click(object sender, EventArgs e)
        {
            App_Code.CART cart = (App_Code.CART)Session["CART"];
            foreach (GridViewRow row in grvCART.Rows)
            {
                CheckBox chk = (CheckBox)row.FindControl("chkDELETE");
                if (chk != null && chk.Checked)
                {
                    string masanpham = grvCART.DataKeys[row.RowIndex].Value.ToString();
                    cart.RemoveCart(masanpham);
                }
            }
            Session["CART"] = cart;
            LoadCart();
        }
        public void LoadCart()
        {
            if (Session["CART"] != null)
            {
                App_Code.CART cart = (App_Code.CART)Session["CART"];
                this.grvCART.DataSource = cart.LISTCARTS.Values.ToList();
                this.grvCART.DataBind();
                this.grvCART.FooterRow.Cells[0].Text = "Tổng tiền:";
                this.grvCART.FooterRow.Cells[4].Text = cart.TotalBill().ToString();
            }
        }
    }
}