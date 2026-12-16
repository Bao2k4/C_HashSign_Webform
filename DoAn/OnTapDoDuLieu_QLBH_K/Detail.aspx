<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Detail.aspx.cs" Inherits="OnTapDoDuLieu_QLBH_K.Detail" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .gia{
            color: red;
            font-weight: 400;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:DataList ID="DataList2" runat="server">
        <ItemTemplate>
            <div class="sanpham">
                <div>
            <asp:Image ID="Image2" runat="server" ImageUrl='<%# "~/img/" + Eval("HinhAnh") %>' style="width: 150px; height: 180px; margin-top: 10px;" />
                </div>
                <div class="item">
                    <div class="tensp"> Tên Loại Hoa: <%# Eval("TenHang") %></div>
                    <div class="gia"> Giá: <%# Eval("DonGia") %></div>
                    <div class="thongtin"> Thông tin loại hoa:  <%# Eval("MoTa") %></div>
                </div>
            </div>
        </ItemTemplate>
    </asp:DataList>
</asp:Content>
