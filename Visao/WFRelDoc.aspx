<%@ Page Title="" Language="C#" MasterPageFile="~/masterExterna.Master" AutoEventWireup="true" CodeBehind="WFRelDoc.aspx.cs" Inherits="Visao.WFRelDoc1" %>

<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=11.0.0.0, Culture=neutral, PublicKeyToken=89845dcd8080cc91" Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="row">
        <div class="col-md-12 col-lg-12 col-sm-12 col-xs-12">
            <asp:Panel ID="pnlDocumento" runat="server" Visible="false">
                <rsweb:ReportViewer ID="rpvDocumento" runat="server" Font-Names="Verdana" Font-Size="8pt" WaitMessageFont-Names="Verdana" WaitMessageFont-Size="14pt">
                    <LocalReport ReportPath="Report1.rdlc" ReportEmbeddedResource="SIPAD.Report1.rdlc">
                    </LocalReport>
                </rsweb:ReportViewer>
            </asp:Panel>
        </div>
        <asp:Panel ID="pnlDigitalizacao" runat="server" Visible="false">
            <div class="table table-responsive">
                <asp:GridView ID="gdwDigitalizacao" runat="server" AutoGenerateColumns="False" CssClass="img-responsive img-thumbnail centralizar" BorderColor="White">
                    <Columns>
                        <asp:ImageField DataImageUrlField="_Digitalizacao" DataImageUrlFormatString="~/Digitalizacao/{0}">
                            <ControlStyle CssClass="img-responsive img-thumbnail centralizar" />
                        </asp:ImageField>
                    </Columns>
                </asp:GridView>
            </div>
        </asp:Panel>
    </div>

</asp:Content>
