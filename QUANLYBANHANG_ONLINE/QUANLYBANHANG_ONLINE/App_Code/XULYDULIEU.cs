using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics; // Thêm using này để dùng Debug

public class XULYDULIEU
{
    SqlConnection con;
    public XULYDULIEU()
    {
        con = new SqlConnection();
        // Sửa lỗi: Bỏ Encrypt=True nếu bạn không cấu hình SSL cho SQL Server, đây là nguyên nhân gây lỗi kết nối phổ biến.
        con.ConnectionString = @"Data Source=MINHTRI\SQLEXPRESS;Initial Catalog=dbQUANLYBANHANG;Integrated Security=True;";
    }

    private void MoKetNoi()
    {
        if (con.State == ConnectionState.Closed)
            con.Open();
    }
    private void DongKetNoi()
    {
        if (con.State == ConnectionState.Open)
            con.Close();
    }

    public DataTable getTable(String SQL)
    {
        // SỬA LỖI: Luôn khởi tạo DataTable ở đây
        DataTable tb = new DataTable();
        try
        {
            this.MoKetNoi();
            SqlDataAdapter adp = new SqlDataAdapter(SQL, con);
            adp.Fill(tb);
        }
        catch (Exception ex)
        {
            // SỬA LỖI: Ghi lại lỗi để biết chuyện gì đã xảy ra
            Debug.WriteLine("Lỗi getTable(SQL): " + ex.Message);
        }
        finally
        {
            this.DongKetNoi();
        }
        return tb; // Luôn trả về một DataTable, không bao giờ là null
    }

    public DataTable getTable(String nameprocedurce, SqlParameter[] pr)
    {
        // Phương thức này vốn đã đúng, nhưng ta sẽ thêm ghi log lỗi cho tốt hơn
        DataTable tb = new DataTable();
        try
        {
            this.MoKetNoi();
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = nameprocedurce;
            if (pr != null)
                cmd.Parameters.AddRange(pr);
            SqlDataAdapter adp = new SqlDataAdapter(cmd);
            adp.Fill(tb);
        }
        catch (Exception ex)
        {
            // SỬA LỖI: Ghi lại lỗi để biết chuyện gì đã xảy ra
            Debug.WriteLine("Lỗi getTable(proc): " + ex.Message);
        }
        finally
        {
            this.DongKetNoi();
        }
        return tb;
    }

    // Các phương thức còn lại giữ nguyên nhưng nên thêm Debug.WriteLine vào khối catch
    public int ExeCute(string SQL)
    {
        int k = 0;
        try
        {
            this.MoKetNoi();
            SqlCommand cmd = new SqlCommand(SQL, this.con);
            k = cmd.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            Debug.WriteLine("Lỗi ExeCute(SQL): " + ex.Message);
            k = 0; // Đảm bảo trả về 0 khi có lỗi
        }
        finally
        {
            this.DongKetNoi();
        }
        return k;
    }

    public int ExeCute(String nameprocedurce, SqlParameter[] pr)
    {
        int k = 0;
        try
        {
            this.MoKetNoi();
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = nameprocedurce;
            if (pr != null)
                cmd.Parameters.AddRange(pr);
            k = cmd.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            Debug.WriteLine("Lỗi ExeCute(proc): " + ex.Message);
            k = 0; // Đảm bảo trả về 0 khi có lỗi
        }
        finally
        {
            this.DongKetNoi();
        }
        return k;
    }
}