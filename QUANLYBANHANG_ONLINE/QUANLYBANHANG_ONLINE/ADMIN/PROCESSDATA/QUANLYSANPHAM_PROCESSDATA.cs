using System;
using System.Collections.Generic;
using System.Linq;                // cần để dùng ElementAt
using System.Web;
using System.Data;
using System.Data.SqlClient;

namespace QUANLYBANHANG_ONLINE.ADMIN.PROCESSDATA
{
    public class QUANLYSANPHAM_PROCESSDATA
    {
        XULYDULIEU xulydulieu;

        public QUANLYSANPHAM_PROCESSDATA()
        {
            xulydulieu = new XULYDULIEU();
        }

        // Lấy bảng danh mục
        public DataTable getTableDanhmuc()
        {
            SqlParameter[] pr = new SqlParameter[1];
            pr[0] = new SqlParameter("@MADANHMUC", DBNull.Value);
            return xulydulieu.getTable("psGetTableDANHMUC", pr);
        }

        // Lấy bảng sản phẩm
        public DataTable getTableSanPham()
        {
            SqlParameter[] pr = new SqlParameter[1];
            pr[0] = new SqlParameter("@MASANPHAM", DBNull.Value);
            return xulydulieu.getTable("psGetTableSANPHAM", pr);
        }

        // Thêm mới sản phẩm
        public int InsertRecord(Dictionary<string, object> List)
        {
            SqlParameter[] pr = new SqlParameter[List.Count];
            for (int i = 0; i < List.Count; i++)
            {
                SqlParameter param;
                if (List.ElementAt(i).Value != null)
                    param = new SqlParameter(List.ElementAt(i).Key, List.ElementAt(i).Value);
                else
                    param = new SqlParameter(List.ElementAt(i).Key, DBNull.Value);
                pr[i] = param;
            }
            return xulydulieu.ExeCute("psInsertRecordSANPHAM", pr);
        }

        // Cập nhật sản phẩm
        public int UpdateRecord(Dictionary<string, object> List)
        {
            SqlParameter[] pr = new SqlParameter[List.Count];
            for (int i = 0; i < List.Count; i++)
            {
                SqlParameter param;
                if (List.ElementAt(i).Value != null)
                    param = new SqlParameter(List.ElementAt(i).Key, List.ElementAt(i).Value);
                else
                    param = new SqlParameter(List.ElementAt(i).Key, DBNull.Value);
                pr[i] = param;
            }
            return xulydulieu.ExeCute("psUpdateRecordSANPHAM", pr);
        }

        // Xóa sản phẩm
        public int DeleteRecord(Dictionary<string, object> List)
        {
            SqlParameter[] pr = new SqlParameter[List.Count];

            for (int i = 0; i < List.Count; i++)
            {
                SqlParameter param;
                if (List.ElementAt(i).Value != null)
                    param = new SqlParameter(List.ElementAt(i).Key, List.ElementAt(i).Value);
                else
                    param = new SqlParameter(List.ElementAt(i).Key, DBNull.Value);
                pr[i] = param;
            }
            return xulydulieu.ExeCute("psDeleteRecordSANPHAM", pr);
        }
    }
}
