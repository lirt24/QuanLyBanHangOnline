<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="QUANLYBANHANG_ONLINE.Default" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Trang chủ - Quản lý bán hàng Online</title>
    <style>
        body {
            font-family: Arial, sans-serif;
            margin: 0;
            padding: 0;
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            min-height: 100vh;
            display: flex;
            justify-content: center;
            align-items: center;
        }
        .container {
            background: white;
            padding: 40px;
            border-radius: 10px;
            box-shadow: 0 10px 30px rgba(0,0,0,0.3);
            text-align: center;
            max-width: 600px;
        }
        h1 {
            color: #667eea;
            margin-bottom: 20px;
        }
        .btn {
            display: inline-block;
            padding: 15px 30px;
            margin: 10px;
            background: #667eea;
            color: white;
            text-decoration: none;
            border-radius: 5px;
            font-size: 16px;
            transition: all 0.3s;
        }
        .btn:hover {
            background: #5568d3;
            transform: translateY(-2px);
        }
        .info {
            margin: 20px 0;
            padding: 15px;
            background: #f8f9fa;
            border-radius: 5px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="container">
            <h1>🛒 Chào mừng đến với Hệ thống Bán hàng Online</h1>
            
            <div class="info">
                <p><strong>Đây là trang WebForm - Giao diện khách hàng</strong></p>
                <p>Sử dụng ASP.NET Web Forms</p>
            </div>
            
            <div>
                <a href="DANHSACHSANPHAM.aspx" class="btn">📦 Xem sản phẩm</a>
                <a href="pageLOGIN.aspx" class="btn">🔐 Đăng nhập</a>
                <a href="pageGIOHANG.aspx" class="btn">🛒 Giỏ hàng</a>
            </div>
            
            <div class="info" style="margin-top: 30px;">
                <p><strong>Thông tin đăng nhập:</strong></p>
                <p>Username: <code>admin</code></p>
                <p>Password: <code>123456</code></p>
            </div>
        </div>
    </form>
</body>
</html>
