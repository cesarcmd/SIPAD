<%@ Page Title="" Language="C#" MasterPageFile="~/masterExterna.Master" AutoEventWireup="true" CodeBehind="WFLogin.aspx.cs" Inherits="Visao.pages.WFLogin" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div>
        <div class="row">
            <div class="col-md-5 col-md-offset-3 col-lg-5 col-lg-offset-3 col-sm-5 col-sm-offset-3 col-xs-12">
                <!-- Div de Aleta -->
                <div style="padding: 10px 10px 10px 0px">
                    <asp:Label ID="lblAlerta" runat="server" Visible="False" role="alert"></asp:Label>
                </div>

                <div class="form-group">
                    <label class="col-sm-2 control-label">Login:</label>
                    <div class="col-sm-10">
                        <asp:TextBox runat="server" ID="txtLogin" placeholder="Login" CssClass="form-control"></asp:TextBox>
                    </div>
                </div>
                <div class="form-group">
                    <label class="col-sm-2 control-label">Senha:</label>
                    <div class="col-sm-10">
                        <asp:TextBox runat="server" ID="txtSenha" placeholder="Senha" TextMode="Password" CssClass="form-control"></asp:TextBox>
                    </div>
                </div>
                <div class="form-group">
                    <div class="col-sm-offset-2 col-sm-10">
                        <asp:Button runat="server" Text="Entrar" ID="btnEntrar" CssClass="btn btn-info" OnClick="btnEntrar_Click" />
                    </div>
                </div>
            </div>
        </div>
    </div>

</asp:Content>
