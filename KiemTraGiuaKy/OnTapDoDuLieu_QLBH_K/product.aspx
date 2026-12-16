<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="product.aspx.cs" Inherits="OnTapDoDuLieu_QLBH_K.product" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .hinh{
            width: 150px;
            height: 180px;
            transition: 0.5s;
            margin-top: 10px;
        }
        .hinh:hover{
            transform: scale(1.1);
        }
        .gia{
            color: red;
            font-weight: 400;
        }
        .main{
            padding: 10px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:DataList ID="DataList1" runat="server" RepeatColumns="5" >
        <ItemTemplate>
            <asp:ImageButton ID="ImageButton1" runat="server" ImageUrl='<%# "~/img/" + Eval("HinhAnh") %>' CssClass="hinh" CommandArgument='<%# Eval("MaHang") %>' OnClick="ImageButton1_Click" />
            <br />
            <div class="main">
                Tên SP:
            <asp:Label ID="Label1" runat="server" Text='<%# Eval("TenHang") %>'></asp:Label>
            <br />
            Đơn Giá:
            <span class="gia"> <%# Eval("DonGia") %></span>
                <br />
                <asp:Button ID="Button1" runat="server" Text="xem chi tiết" CommandArgument='<%# Eval("MaHang") %>' OnClick="Button1_Click" />
            </div>
        </ItemTemplate>
    </asp:DataList>
</asp:Content>
