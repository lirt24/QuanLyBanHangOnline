<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPageUser.Master" AutoEventWireup="true" CodeBehind="pageGIOHANG.aspx.cs" Inherits="QUANLYBANHANG_ONLINE.pageGIOHANG" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
      <div class="center_content">
      <div class="center_title_bar">Gi&#7887; Hàng</div>
    <asp:GridView ID="grvCART" runat="server" AutoGenerateColumns="False" ShowFooter="True">
        <Columns>
            <asp:BoundField DataField="MASANPHAM" HeaderText="Mã s&#7843;n ph&#7849;m" />
            <asp:BoundField DataField="TENSANPHAM" HeaderText="Tên s&#7843;n ph&#7849;m" />
            <asp:BoundField DataField="SOLUONG" HeaderText="S&#7889; l&#432;&#7907;ng" />
            <asp:BoundField DataField="DONGIA" HeaderText="&#272;&#417;n giá" DataFormatString="{0:N0}" />
            <asp:BoundField DataField="THANHTIEN" HeaderText="Thành ti&#7873;n" DataFormatString="{0:N0}" />
            <asp:ImageField DataAlternateTextField="HINHANH" DataImageUrlField="HINHANH" 
                           DataImageUrlFormatString="IMAGES/{0}" HeaderText="&#7842;nh">
            </asp:ImageField>
            <asp:TemplateField HeaderText="Tr&#7843; hàng">
                <ItemTemplate>
                    <asp:CheckBox ID="ckbREMOVEITEM" runat="server" />
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>
        <EditRowStyle BackColor="#2461BF" />
        <FooterStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
        <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
        <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Center" />
        <RowStyle BackColor="#EFF3FB" />
        <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333" />
        <SortedAscendingCellStyle BackColor="#F5F7FB" />
        <SortedAscendingHeaderStyle BackColor="#6D95E1" />
        <SortedDescendingCellStyle BackColor="#E9EBEF" />
        <SortedDescendingHeaderStyle BackColor="#4870BE" />
    </asp:GridView>
    <asp:Button ID="btnDELETE" runat="server" Text="Tr&#7843; hàng" OnClick="btnDELETE_Click" />
</asp:Content>