<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPageUser.Master"
    AutoEventWireup="true" CodeBehind="DANHSACHSANPHAM.aspx.cs"
    Inherits="QUANLYBANHANG_ONLINE.DANHSACHSANPHAM" %>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="center_content">
        <div class="center_title_bar">Latest Products</div>

        <asp:DataList ID="DataList1" runat="server" 
            RepeatColumns="3" 
            Width="582px" 
            RepeatLayout="Table" 
            RepeatDirection="Horizontal"
            CellPadding="5">
            <ItemTemplate>
                
                <div class="prod_box"> 
                    
                    <div class="top_prod_box"></div>
                    <div class="center_prod_box">
                        
                        <div class="product_title" style="height: 3em; overflow: hidden;">
                            <a href='CHITIETSANPHAM.aspx?MASANPHAM=<%# Eval("MASANPHAM") %>'>
                                <%# Eval("TENSANPHAM") %>
                            </a>
                        </div>

                        <div class="product_img">
                            <a href='CHITIETSANPHAM.aspx?MASANPHAM=<%# Eval("MASANPHAM") %>'>
                                <img src='images/<%# Eval("HINHANH") %>' 
                                     alt='<%# Eval("TENSANPHAM") %>' 
                                     width="100px" height="100px" border="0" />
                            </a>
                        </div>

                        <div class="prod_price">
                            <span class="price"><%# Eval("DONGIA", "{0:N0} đ") %></span>
                        </div>
                    </div>

                    <div class="bottom_prod_box"></div>

                    <div class="prod_details_tab" style="display:flex; align-items:center">
                        <asp:ImageButton ID="imgAddToCart" runat="server"
                            ImageUrl="images/cart.gif" CssClass="left_bt"
                            CommandArgument='<%# Eval("MASANPHAM") %>'
                            ToolTip="Nút này sẽ được lập trình ở trang Chi Tiết"
                            style="width:20px; height:20px;" />

                        <a href="#" title="header=[Specials] body=[&nbsp;] fade=[on]">
                            <img src="images/favs.gif" alt="" border="0" class="left_bt" style="width:20px; height:20px;" />
                        </a>
                        <a href="#" title="header=[Gifts] body=[&nbsp;] fade=[on]">
                            <img src="images/favorites.gif" alt="" border="0" class="left_bt" style="width:20px; height:20px;" />
                        </a>
                        <a href='CHITIETSANPHAM.aspx?MASANPHAM=<%# Eval("MASANPHAM") %>' class="prod_details">
                            details
                        </a>
                    </div>
                </div>
            </ItemTemplate>
        </asp:DataList>
    </div>
</asp:Content>