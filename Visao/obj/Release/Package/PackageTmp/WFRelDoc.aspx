<%@ Page Title="" Language="C#" MasterPageFile="~/masterInterna.master" AutoEventWireup="true" CodeBehind="WFRelDoc.aspx.cs" Inherits="Visao.WFRelDoc" %>

<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=11.0.0.0, Culture=neutral, PublicKeyToken=89845dcd8080cc91" Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">

    <div class="row">
        <div class="col-md-12 col-lg-12 col-sm-12 col-xs-12">
            <rsweb:ReportViewer ID="rpvDocumento" runat="server" Font-Names="Verdana" Font-Size="8pt" WaitMessageFont-Names="Verdana" WaitMessageFont-Size="14pt">
                <LocalReport ReportPath="RLTWFDoc.rdlc">
                </LocalReport>
            </rsweb:ReportViewer>
        </div>
    </div>

</asp:Content>
