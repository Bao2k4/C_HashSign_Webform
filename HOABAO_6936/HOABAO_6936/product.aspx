<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="product.aspx.cs" Inherits="HOABAO_6936.product" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .main{
            padding:5px;
        }
        .hinhsp{
            width:180px;
            height:230px;
        }
        .gia{
            color:red;
            font-weight:600;
        }
        .btn{
            padding: 3px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:DataList ID="DataList1" runat="server" RepeatColumns="4">
        <ItemTemplate>
        <div class="main">
            <asp:Image ID="Image1" runat="server" ImageUrl='<%# "~/img/" + Eval("HinhAnh") %>' CssClass="hinhsp" />
            <br />
            <b>Tên SP:</b>
            <asp:Label ID="Label1" runat="server" Text='<%# Eval("TenHang") %>'></asp:Label>
            <br />
            <b>Đơn Giá:</b>
            <span class="gia"> <%# Eval("DonGia") %> VNĐ</span>
            <br />
            <asp:Button ID="Button1" runat="server" Text="xem chi tiết" CssClass="btn"/>
        </div>
        </ItemTemplate>
    </asp:DataList>
</asp:Content>
