<%@ Page Title="" Language="C#" MasterPageFile="~/masterInterna.master" AutoEventWireup="true" CodeBehind="WFDepartamento.aspx.cs" Inherits="Visao.pages.WFPerfil" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">

    <div class="row">
        <div class="col-md-12 col-lg-12 col-sm-12 col-xs-12">
            <div class="col-md-12 col-lg-12 col-sm-12 col-xs-12">
                <div class="panel panel-info">
                    <div class="panel-heading"></div>
                    <div class="panel-body">

                        <div class="col-md-12 col-lg-12 col-sm-12 col-xs-12">
                            <div class="col-md-1 col-lg-1 col-sm-1 col-xs-3">
                                <label>Nome:</label>
                            </div>
                            <div class="col-md-8 col-lg-8 col-sm-8 col-xs-6">
                                <asp:TextBox runat="server" ID="txtBuscaNome" CssClass="form-control"></asp:TextBox>
                            </div>
                            <div class="col-md-3 col-lg-3 col-sm-3 col-xs-3">
                                <asp:LinkButton ID="btnBuscar" runat="server" CssClass="btn btn-info" OnClick="btnBuscar_Click"><span class="glyphicon glyphicon-search"></span> Pesquisar</asp:LinkButton>
                                <!-- Botão novo para abrir modal -->
                                <asp:LinkButton ID="btnNovo" CssClass="btn btn-info" runat="server" OnClick="btnNovo_Click"><span class="glyphicon glyphicon glyphicon-file"></span> Novo</asp:LinkButton>
                            </div>
                        </div>
                        <!-- Grid -->
                        <div class="col-md-12 col-lg-12 col-sm-12 col-xs-12 table-responsive">

                            <asp:GridView ID="gdwDepartamento" runat="server" AutoGenerateColumns="False" OnSelectedIndexChanged="gdwDepartamento_SelectedIndexChanged" CssClass="table table-condensed table-responsive" OnRowDataBound="gdwDepartamento_RowDataBound">
                                <Columns>
                                    <asp:BoundField AccessibleHeaderText="DepartamentoID" DataField="_DepartamentoID" FooterText="Nome" HeaderText="DepartamentoID" />
                                    <asp:BoundField AccessibleHeaderText="Nome" DataField="_Nome" HeaderText="Nome" />
                                    <asp:BoundField AccessibleHeaderText="Descrição" DataField="_Descricao" HeaderText="Descrição" />
                                    <asp:CommandField AccessibleHeaderText="Selecionar" ButtonType="Button" HeaderText="Selecionar" ShowSelectButton="True" />
                                </Columns>
                            </asp:GridView>

                        </div>
                    </div>
                </div>
            </div>


            <asp:Panel ID="pnlModal" runat="server" Visible="False">
                <!-- Inicio Modal  -->
                <div class="modal fade modal-webform">
                    <div class="modal-dialog modal-lg">
                        <div class="modal-content">
                            <div class="modal-header">
                                <button type="button" class="close" data-dismiss="modal"><span aria-hidden="true">&times;</span><span class="sr-only">Fechar</span></button>
                                <h4 class="modal-title" id="myModalLabel">Entidades</h4>
                            </div>
                            <div class="panel panel-info flutuar">
                                <div class="panel-heading"></div>
                                <div class="panel-body">
                                    <div class="col-md-12 col-lg-12 col-sm-12 col-xs-12">
                                        <div class="panel panel-info">
                                            <div class="panel-heading">Informações do Departamento</div>
                                            <div class="panel-body">
                                                <div>
                                                    <asp:Label ID="lblID" runat="server" Visible="False"></asp:Label>
                                                </div>
                                                <div>
                                                    <label>Nome:</label>
                                                    <asp:TextBox runat="server" ID="txtNome" CssClass="form-control"></asp:TextBox>
                                                </div>
                                                <div>
                                                    <label>Descrição:</label>
                                                    <asp:TextBox runat="server" ID="txtDescricao" CssClass="form-control" TextMode="MultiLine" Rows="3"></asp:TextBox>
                                                </div>

                                                <!-- Botões -->
                                                <div class="row">
                                                    <div class="col-md-2 col-md-offset-3 col-lg-2 col-lg-offset-3 col-sm-2 col-sm-offset-3 col-xs-12">
                                                        <asp:LinkButton ID="btnSalvar" CssClass="btn btn-success btn-block" runat="server" OnClick="btnSalvar_Click"><span class="glyphicon glyphicon-floppy-disk"></span> Salvar</asp:LinkButton>
                                                    </div>
                                                    <div class="col-md-2 col-lg-2 col-sm-2 col-xs-12">
                                                        <asp:LinkButton ID="btnExcluir" CssClass="btn btn-danger btn-block" runat="server" OnClick="btnExcluir_Click"><span class="glyphicon glyphicon glyphicon-remove"></span> Excluir</asp:LinkButton>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </asp:Panel>


        </div>
    </div>

</asp:Content>
