<%@ Page Language="C#" AutoEventWireup="true"
    CodeBehind="QUANLYSANPHAM_GUI.aspx.cs"
    Inherits="QUANLYBANHANG_ONLINE.ADMIN.GUI.QUANLYSANPHAM_GUI" %>
  

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Quản Lý Sản Phẩm</title>
</head>
<body>
<form id="form1" runat="server">
    <div style="width:900px;margin:auto">

        <h2 style="text-align:center">QUẢN LÝ DANH SÁCH SẢN PHẨM</h2>

        <!-- Bảng bố cục form -->
        <table border="0" cellpadding="5" cellspacing="0" style="width:100%">
            <tr>
                <td>Mã danh mục:</td>
                <td><asp:DropDownList ID="drpDANHMUC" runat="server" /></td>
            </tr>
            <tr>
                <td>Mã sản phẩm:</td>
                <td><asp:TextBox ID="txtMASANPHAM" runat="server" /></td>
            </tr>
            <tr>
                <td>Tên sản phẩm:</td>
                <td><asp:TextBox ID="txtTENSANPHAM" runat="server" /></td>
            </tr>
            <tr>
                <td>Đơn giá:</td>
                <td><asp:TextBox ID="txtDONGIA" runat="server" /></td>
            </tr>
            <tr>
                <td>Số lượng:</td>
                <td><asp:TextBox ID="txtSOLUONG" runat="server" /></td>
            </tr>
            <tr>
                <td>Upload ảnh:</td>
                <td><asp:FileUpload ID="FileANHSANPHAM" runat="server" /></td>
            </tr>
            <tr>
                <td>Mô tả:</td>
                <td>
                    <asp:TextBox ID="txtMOTA" runat="server"
                                 TextMode="MultiLine" Rows="5" Columns="60" />
                </td>
            </tr>
            <tr>
                <td colspan="2" style="text-align:center">
                    <asp:Button ID="btnInsert" runat="server" Text="Thêm mới"
                                OnClick="btnInsert_Click" />
                    &nbsp;
                    <asp:Button ID="btnDelete" runat="server" Text="Xóa"
                                />
                    &nbsp;
                    <asp:Button ID="btnUpdate" runat="server" Text="Sửa"
                                />
                </td>
            </tr>
            <tr>
                <td colspan="2">
                    <asp:GridView ID="grvSANPHAM" runat="server"
                                  AutoGenerateColumns="False"
                                  DataKeyNames="MASANPHAM"
                                  Width="100%">
                        <Columns>
                            <asp:BoundField DataField="MASANPHAM" HeaderText="Mã sản phẩm" />
                            <asp:BoundField DataField="TENSANPHAM" HeaderText="Tên sản phẩm" />
                            <asp:BoundField DataField="DONGIA" HeaderText="Đơn giá" />
                            <asp:BoundField DataField="SOLUONG" HeaderText="Số lượng" />
                           <asp:ImageField DataAlternateTextField="HINHANH" 
                        DataImageUrlField="HINHANH" 
                        DataImageUrlFormatString="~/IMAGES/{0}" 
                        HeaderText="Ảnh"
                        ControlStyle-Width="80px"
                        ControlStyle-Height="60px">
        </asp:ImageField>

                        </Columns>
                    </asp:GridView>
                </td>
            </tr>
        </table>

    </div>
</form>
</body>
</html>
