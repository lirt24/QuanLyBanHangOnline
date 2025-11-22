using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using QUANLYBANHANG_ONLINE.ADMIN.PROCESSDATA;

namespace QUANLYBANHANG_ONLINE.ADMIN.BUSINESSLOGIC
{
    public class QUANLYSANPHAM_BUSINESSLOGIC
    {
        QUANLYSANPHAM_PROCESSDATA processdata;
        Page pageSANPHAM;

        public QUANLYSANPHAM_BUSINESSLOGIC(Page page)
        {
            pageSANPHAM = page;
            processdata = new QUANLYSANPHAM_PROCESSDATA();
        }

        // Đổ dữ liệu cho DropDownList Danh Mục
        public void SetValueDropdownlistDanhMuc()
        {
            DropDownList drp = (DropDownList)pageSANPHAM.FindControl("drpDANHMUC");
            drp.DataSource = processdata.getTableDanhmuc();
            drp.DataTextField = "TENDANHMUC";
            drp.DataValueField = "MADANHMUC";
            drp.DataBind();
        }

        // Đổ dữ liệu cho GridView Sản Phẩm
        public void SetValueGridViewSanPham()
        {
            GridView grv = (GridView)pageSANPHAM.FindControl("grvSANPHAM");
            grv.DataSource = processdata.getTableSanPham();
            grv.DataBind();
        }

        // Upload ảnh sản phẩm
        public string UploadAnh()
        {
            FileUpload fileupload = (FileUpload)pageSANPHAM.FindControl("FileANHSANPHAM");
            string fileName = null;
            if (fileupload.HasFile)
            {
                fileName = fileupload.FileName;
                string path = pageSANPHAM.Server.MapPath("\\images\\");
                fileupload.PostedFile.SaveAs(path + fileName);
            }
            return fileName;
        }

        // Thêm mới sản phẩm
        public int InsertRecordSanPham()
        {
            string file = UploadAnh();
            object madanhmuc = ((DropDownList)pageSANPHAM.FindControl("drpDANHMUC")).SelectedValue;
            object tensanpham = ((TextBox)pageSANPHAM.FindControl("txtTENSANPHAM")).Text;
            object mota = ((TextBox)pageSANPHAM.FindControl("txtMOTA")).Text;
            object soluong = ((TextBox)pageSANPHAM.FindControl("txtSOLUONG")).Text;
            object dongia = ((TextBox)pageSANPHAM.FindControl("txtDONGIA")).Text;

            Dictionary<string, object> list = new Dictionary<string, object>();
            list.Add("@TENSANPHAM", tensanpham);
            list.Add("@DONGIA", dongia);
            list.Add("@SOLUONG", soluong);
            list.Add("@HINHANH", file);
            list.Add("@MOTA", mota);
            list.Add("@MADANHMUC", madanhmuc);

            int k = processdata.InsertRecord(list);
            return k;
        }

        // Cập nhật sản phẩm
        public int UpdateRecordSanPham()
        {
            string masanphamText = ((TextBox)pageSANPHAM.FindControl("txtMASANPHAM")).Text;
            // DEBUG - XEM GIÁ TRỊ
            System.Diagnostics.Debug.WriteLine("MASANPHAM: " + masanphamText);

            // Kiểm tra xem có rỗng không
            if (string.IsNullOrEmpty(masanphamText))
            {
                throw new Exception("Mã sản phẩm không được để trống!");
            }
            // Lấy mã sản phẩm từ TextBox
            object masanpham = ((TextBox)pageSANPHAM.FindControl("txtMASANPHAM")).Text;

            // Kiểm tra xem có upload ảnh mới không
            FileUpload fileupload = (FileUpload)pageSANPHAM.FindControl("FileANHSANPHAM");
            string file = null;

            if (fileupload.HasFile)
            {
                file = UploadAnh(); // Upload ảnh mới
            }
            else
            {
                // Giữ nguyên ảnh cũ (cần lấy từ database hoặc có thể để null)
                file = null; // Hoặc lấy tên file cũ từ database
            }

            object madanhmuc = ((DropDownList)pageSANPHAM.FindControl("drpDANHMUC")).SelectedValue;
            object tensanpham = ((TextBox)pageSANPHAM.FindControl("txtTENSANPHAM")).Text;
            object mota = ((TextBox)pageSANPHAM.FindControl("txtMOTA")).Text;
            object soluong = ((TextBox)pageSANPHAM.FindControl("txtSOLUONG")).Text;
            object dongia = ((TextBox)pageSANPHAM.FindControl("txtDONGIA")).Text;

            Dictionary<string, object> list = new Dictionary<string, object>();
            list.Add("@MASANPHAM", masanpham);
            list.Add("@TENSANPHAM", tensanpham);
            list.Add("@DONGIA", dongia);
            list.Add("@SOLUONG", soluong);
            list.Add("@HINHANH", file);
            list.Add("@MOTA", mota);
            list.Add("@MADANHMUC", madanhmuc);

            int k = processdata.UpdateRecord(list);
            return k;
        }

        // Xóa sản phẩm
        public int DeleteRecordSanPham()
        {
            object masanpham = ((TextBox)pageSANPHAM.FindControl("txtMASANPHAM")).Text;

            Dictionary<string, object> list = new Dictionary<string, object>();
            list.Add("@MASANPHAM", masanpham);

            int k = processdata.DeleteRecord(list);
            return k;
        }

        // Xóa dữ liệu trên form
        public void ClearForm()
        {
            ((TextBox)pageSANPHAM.FindControl("txtMASANPHAM")).Text = "";
            ((TextBox)pageSANPHAM.FindControl("txtTENSANPHAM")).Text = "";
            ((TextBox)pageSANPHAM.FindControl("txtDONGIA")).Text = "";
            ((TextBox)pageSANPHAM.FindControl("txtSOLUONG")).Text = "";
            ((TextBox)pageSANPHAM.FindControl("txtMOTA")).Text = "";
            ((DropDownList)pageSANPHAM.FindControl("drpDANHMUC")).SelectedIndex = 0;
        }

        // Kiểm tra validation
        public bool ValidateForm(out string message)
        {
            message = "";

            string tensanpham = ((TextBox)pageSANPHAM.FindControl("txtTENSANPHAM")).Text.Trim();
            string dongia = ((TextBox)pageSANPHAM.FindControl("txtDONGIA")).Text.Trim();
            string soluong = ((TextBox)pageSANPHAM.FindControl("txtSOLUONG")).Text.Trim();

            if (string.IsNullOrEmpty(tensanpham))
            {
                message = "Vui lòng nhập tên sản phẩm!";
                return false;
            }

            if (string.IsNullOrEmpty(dongia))
            {
                message = "Vui lòng nhập đơn giá!";
                return false;
            }

            if (string.IsNullOrEmpty(soluong))
            {
                message = "Vui lòng nhập số lượng!";
                return false;
            }

            return true;
        }
    }
}
