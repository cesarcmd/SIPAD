<%@ Page Title="" Language="C#" MasterPageFile="~/masterInterna.master" AutoEventWireup="true" CodeBehind="WFDocumentos.aspx.cs" Inherits="Visao.WFBuscarDoc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">

    <div class="row">
        <div class="col-md-12 col-lg-12 col-sm-12 col-xs-12">
            <!-- Pesquisa -->
            <div class="panel panel-info">
                <div class="panel-heading"></div>
                <div class="panel-body">

                    <div class="col-md-12 col-lg-12 col-sm-12 col-xs-12">
                        <div>
                            <label>Numero:</label>
                            <asp:TextBox runat="server" ID="txtNumero" CssClass="form-control"></asp:TextBox>
                        </div>
                        <div>
                            <label>Ano:</label>
                            <asp:TextBox runat="server" ID="txtAno" CssClass="form-control"></asp:TextBox>
                        </div>
                        <div class="col-md-3 col-lg-3 col-sm-3 col-xs-3">
                            <asp:LinkButton ID="btnBuscar" runat="server" CssClass="btn btn-info" OnClick="btnBuscar_Click"><span class="glyphicon glyphicon-search"></span> Pesquisar</asp:LinkButton>
                            <!-- Botão novo para abrir modal -->
                            <asp:LinkButton ID="btnNovo" CssClass="btn btn-info" runat="server" OnClick="btnNovo_Click"><span class="glyphicon glyphicon glyphicon-file"></span> Novo</asp:LinkButton>
                        </div>
                    </div>

                    <!-- Grid -->

                    <div class="col-md-12 col-lg-12 col-sm-12 col-xs-12">
                        <asp:GridView ID="gdwBuscaDoc" runat="server" AutoGenerateColumns="False" CssClass="table table-hover" OnSelectedIndexChanged="gdwBuscaDoc_SelectedIndexChanged" OnRowDataBound="gdwBuscaDoc_RowDataBound">
                            <Columns>
                                <asp:BoundField AccessibleHeaderText="Numero Documento" DataField="_NumeroDocumento" HeaderText="Numero Documento" />
                                <asp:BoundField AccessibleHeaderText="Ano Documento" DataField="_AnoDocumento" FooterText="Nome" HeaderText="Ano Documento" />
                                <asp:BoundField AccessibleHeaderText="Descrição" DataField="_Descricao" HeaderText="Descrição" />
                                <asp:BoundField AccessibleHeaderText="Digitalização" DataField="_Digitalizacao" HeaderText="Digitalização" />
                                <asp:BoundField AccessibleHeaderText="DocumentoID" DataField="_DocumentoID" FooterText="Nome" HeaderText="DocumentoID" />
                                <asp:BoundField AccessibleHeaderText="Tipo Documento" DataField="_TipoDocumento" HeaderText="Tipo Documento" />
                                <asp:BoundField AccessibleHeaderText="Tratamento" DataField="_Tratamento" HeaderText="Tratamento" />
                                <asp:BoundField AccessibleHeaderText="Departamento" DataField="_Departamento._DepartamentoID" HeaderText="Departamento" />
                                <asp:CommandField AccessibleHeaderText="Selecionar" ButtonType="Button" HeaderText="Selecionar" ShowSelectButton="True" />
                            </Columns>
                        </asp:GridView>
                    </div>

                </div>
            </div>
            <!-- Painel Modal  -->
            <asp:Panel ID="pnlModal" runat="server" Visible="false">
                <!-- Inicio Modal  -->
                <div class="modal fade modal-webform">
                    <div class="modal-dialog modal-lg">
                        <div class="modal-content">
                            <div class="modal-header">
                                <button type="button" class="close" data-dismiss="modal"><span aria-hidden="true">&times;</span><span class="sr-only">Fechar</span></button>
                                <h4 class="modal-title" id="myModalLabel">Documentos</h4>
                            </div>
                            <div class="panel panel-info">
                                <div class="panel-heading"></div>
                                <div class="panel-body">

                                    <div class="row">
                                        <div class="col-md-12 col-lg-12 col-sm-12 col-xs-12">

                                            <!-- Documento Digitalizado -->
                                            <div>
                                                <asp:RadioButtonList ID="rlbDoc" runat="server" AutoPostBack="True" OnSelectedIndexChanged="rlbDoc_SelectedIndexChanged" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="0">Enviar Documento &nbsp;&nbsp;&nbsp;</asp:ListItem>
                                                    <asp:ListItem Value="1">Receber Documento</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <asp:Panel ID="pnlDigitalizar" runat="server" Visible="False">
                                                <div class="col-md-12 col-lg-12 col-sm-12 col-xs-12">
                                                    <div class="panel panel-info">
                                                        <div class="panel-heading">Documento Digitalizado</div>
                                                        <div class="panel-body">
                                                            <div id="frmMain" runat="server" class="dropzone">
                                                                <div>
                                                                    <div class="fallback">
                                                                    </div>
                                                                </div>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>
                                            </asp:Panel>

                                        </div>
                                        <!-- Informação do documento -->
                                        <div class="col-md-12 col-lg-12 col-sm-12 col-xs-12">
                                            <div class="panel panel-info">
                                                <div class="panel-heading">Documento Digitalizado</div>
                                                <div class="panel-body">
                                                    <div>
                                                        <asp:Label ID="lblDocumentoID" runat="server" Visible="False"></asp:Label>
                                                        <asp:Label ID="lblItemMembroID" runat="server" Visible="False"></asp:Label>
                                                        <asp:Label ID="lblItemEntidadeID" runat="server" Visible="False"></asp:Label>
                                                        <asp:Label ID="lblAno" runat="server" Visible="False"></asp:Label>
                                                        <asp:Label ID="lblNumero" runat="server" Visible="False"></asp:Label>
                                                    </div>
                                                    <div>
                                                        <label>Tratamento:</label>
                                                        <asp:DropDownList ID="ddlTratamento" CssClass="form-control" runat="server">
                                                            <asp:ListItem Value="0">Selecionar...</asp:ListItem>
                                                            <asp:ListItem Value="1">Sr.</asp:ListItem>
                                                            <asp:ListItem Value="2">Srª.</asp:ListItem>
                                                            <asp:ListItem Value="3">V. S.ª</asp:ListItem>
                                                            <asp:ListItem Value="4">V.Exª</asp:ListItem>
                                                            <asp:ListItem Value="5">V. Emª</asp:ListItem>
                                                            <asp:ListItem Value="6">V. A.</asp:ListItem>
                                                            <asp:ListItem Value="7">V. S.</asp:ListItem>
                                                            <asp:ListItem Value="8">V. Rev.m.ª</asp:ListItem>
                                                            <asp:ListItem Value="9">V. P.</asp:ListItem>
                                                            <asp:ListItem Value="10">V. Magª</asp:ListItem>
                                                            <asp:ListItem Value="11">V. M.</asp:ListItem>
                                                        </asp:DropDownList>
                                                    </div>
                                                    <div class="col-md-12 col-lg-12 col-sm-12 col-xs-12">
                                                        <asp:CheckBox ID="ckbEntidade" runat="server" AutoPostBack="True" OnCheckedChanged="ckbEntidade_CheckedChanged" Text="Entidade" />
                                                    </div>
                                                    <div>
                                                        <asp:Panel ID="pnlEntidade" runat="server" Visible="false" CssClass="panel">
                                                            <div class="col-md-12 col-lg-12 col-sm-12 col-xs-12">
                                                                <label>Entidade:</label>
                                                            </div>
                                                            <div class="col-xs-12 col-sm-6 col-md-11">
                                                                <asp:DropDownList ID="ddlEntidade" CssClass="form-control" runat="server">
                                                                    <asp:ListItem Value="0">Selecionar...</asp:ListItem>
                                                                </asp:DropDownList>
                                                            </div>
                                                            <div class="col-xs-6 col-md-1">
                                                                <asp:LinkButton ID="btnAddGdwEntidade" runat="server" CssClass="btn btn-info" OnClick="btnAddGdwEntidade_Click"><span class="glyphicon glyphicon-plus"></span></asp:LinkButton>
                                                            </div>
                                                            <div class="col-md-12 col-lg-12 col-sm-12 col-xs-12">
                                                                <asp:GridView ID="gdwEntidade" runat="server" AutoGenerateColumns="False" CssClass="table table-condensed table-responsive" OnRowDataBound="gdwEntidade_RowDataBound">
                                                                    <Columns>
                                                                        <asp:BoundField AccessibleHeaderText="EntidadeID" DataField="_EntidadeID" HeaderText="ID" />
                                                                        <asp:BoundField AccessibleHeaderText="Nome" DataField="_Nome" HeaderText="Nome" />
                                                                    </Columns>
                                                                </asp:GridView>
                                                            </div>

                                                        </asp:Panel>
                                                    </div>
                                                    <div class="col-md-12 col-lg-12 col-sm-12 col-xs-12">
                                                        <asp:CheckBox ID="ckbMembro" runat="server" AutoPostBack="True" OnCheckedChanged="ckbMembro_CheckedChanged" Text="Membros" />
                                                    </div>
                                                    <div>
                                                        <asp:Panel ID="pnlMembro" runat="server" Visible="false" CssClass="panel">
                                                            <div class="col-md-12 col-lg-12 col-sm-12 col-xs-12">
                                                                <label>Membro:</label>
                                                            </div>
                                                            <div class="col-xs-12 col-sm-6 col-md-11">
                                                                <asp:DropDownList ID="ddlMembro" CssClass="form-control" runat="server">
                                                                    <asp:ListItem Value="0">Selecionar...</asp:ListItem>
                                                                </asp:DropDownList>
                                                            </div>
                                                            <div class="col-xs-6 col-md-1">
                                                                <asp:LinkButton ID="btnAddGdwMembros" runat="server" CssClass="btn btn-info" OnClick="btnAddGdwMembros_Click"><span class="glyphicon glyphicon-plus"></span></asp:LinkButton>
                                                            </div>
                                                            <div class="col-md-12 col-lg-12 col-sm-12 col-xs-12">
                                                                <asp:GridView ID="gdwMembros" runat="server" AutoGenerateColumns="False" CssClass="table table-condensed table-responsive" OnRowDataBound="gdwMembros_RowDataBound">
                                                                    <Columns>
                                                                        <asp:BoundField AccessibleHeaderText="MembrosID" DataField="_MembrosID" HeaderText="ID" />
                                                                        <asp:BoundField AccessibleHeaderText="Nome" DataField="_Nome" HeaderText="Nome" />
                                                                    </Columns>
                                                                </asp:GridView>
                                                            </div>

                                                        </asp:Panel>
                                                    </div>
                                                    <div>
                                                        <label>Tipo:</label>
                                                        <asp:TextBox runat="server" ID="txtTipo" CssClass="form-control"></asp:TextBox>
                                                    </div>
                                                    <div>
                                                        <label>Descrição:</label>
                                                        <asp:TextBox runat="server" ID="txtDescricao" CssClass="form-control" TextMode="MultiLine" Rows="3"></asp:TextBox>
                                                    </div>


                                                </div>

                                            </div>
                                        </div>

                                        <!-- Botões -->
                                        <div class="row">
                                            <div class="col-md-12 col-lg-12 col-sm-12 col-xs-12">
                                                <div class="col-md-2 col-md-offset-3 col-lg-2 col-lg-offset-3 col-sm-2 col-sm-offset-3 col-xs-12">
                                                    <asp:LinkButton ID="btnSalvar" CssClass="btn btn-success btn-block" runat="server" OnClick="btnSalvar_Click"><span class="glyphicon glyphicon-floppy-disk"></span> Salvar</asp:LinkButton>
                                                </div>
                                                <div class="col-md-2 col-lg-2 col-sm-2 col-xs-12">
                                                    <asp:LinkButton ID="btnExcluir" CssClass="btn btn-danger btn-block" runat="server" OnClick="btnExcluir_Click"><span class="glyphicon glyphicon glyphicon-trash"></span> Excluir</asp:LinkButton>
                                                </div>
                                                <div class="col-md-2 col-lg-2 col-sm-2 col-xs-12">
                                                    <asp:LinkButton ID="btnImprimir" CssClass="btn btn-info btn-block" runat="server" Enabled="false" Visible="false" OnClick="btnImprimir_Click" ><span class="glyphicon glyphicon glyphicon-print"></span> Imprimir</asp:LinkButton>
                                                </div>
                                            </div>
                                        </div>

                                    </div>
                                    <!-- fim-Div-class="col-md-12 col-lg-12 col-sm-12 col-xs-12" -->
                                </div>
                                <!-- fim-Div-class="row" -->
                            </div>
                        </div>
                    </div>
                </div>
            </asp:Panel>
        </div>
    </div>

</asp:Content>
