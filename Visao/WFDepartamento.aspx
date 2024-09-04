<%@ Page Title="" Language="C#" MasterPageFile="~/masterInterna.master" AutoEventWireup="true" CodeBehind="WFDepartamento.aspx.cs" Inherits="Visao.pages.WFPerfil" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">

    <div class="row">
        <div class="col-md-12 col-lg-12 col-sm-12 col-xs-12">
            <div class="col-md-12 col-lg-12 col-sm-12 col-xs-12">
                <div class="panel panel-info">
                    <div class="panel-heading">
                        <h4>Departamento</h4>
                    </div>
                    <div class="panel-body">

                        <div class="col-md-12 col-lg-12 col-sm-12 col-xs-12 form-group">
                            <div class="col-md-1 col-lg-1 col-sm-1 col-xs-3 form-group">
                                <label>Nome:</label>
                            </div>
                            <div class="col-md-8 col-lg-8 col-sm-8 col-xs-6 form-group">
                                <asp:TextBox runat="server" ID="txtBuscaNome" CssClass="form-control"></asp:TextBox>
                            </div>
                            <div class="col-md-3 col-lg-3 col-sm-3 col-xs-3 form-group">
                                <asp:LinkButton ID="btnBuscar" runat="server" CssClass="btn btn-info" OnClick="btnBuscar_Click"><span class="glyphicon glyphicon-search"></span> Pesquisar</asp:LinkButton>
                                <!-- Botão novo para abrir modal -->
                                <asp:LinkButton ID="btnNovo" CssClass="btn btn-info" runat="server" OnClick="btnNovo_Click"><span class="glyphicon glyphicon glyphicon-file"></span> Novo</asp:LinkButton>
                            </div>
                        </div>
                        <!-- Grid -->
                        <div class="col-md-12 col-lg-12 col-sm-12 col-xs-12 table-responsive">

                            <asp:GridView ID="gdwDepartamento" runat="server" AutoGenerateColumns="False" CssClass="table table-bordered table-responsive" OnRowDataBound="gdwDepartamento_RowDataBound" OnRowCommand="gdwDepartamento_RowCommand" CellPadding="4" ForeColor="#333333" GridLines="None">
                                <AlternatingRowStyle BackColor="White" />
                                <Columns>
                                    <asp:BoundField AccessibleHeaderText="DepartamentoID" DataField="_DepartamentoID" FooterText="Nome" HeaderText="DepartamentoID" />
                                    <asp:BoundField AccessibleHeaderText="Nome" DataField="_Nome" HeaderText="Nome" />
                                    <asp:BoundField AccessibleHeaderText="Descrição" DataField="_Descricao" HeaderText="Descrição" />
                                    <asp:TemplateField ShowHeader="False" HeaderText="Editar">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="btnEditar" runat="server" CausesValidation="false" CommandName="Editar" CommandArgument="<%# ((GridViewRow) Container).RowIndex %>"><span class="glyphicon glyphicon-pencil"></span></asp:LinkButton>
                                        </ItemTemplate>
                                        <ControlStyle CssClass="btn btn-success" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Excluir" ShowHeader="False">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="btnExcluir" runat="server" CausesValidation="false" CommandName="Excluir" Text="Excluir" CommandArgument="<%# ((GridViewRow) Container).RowIndex %>"><span class="glyphicon glyphicon-trash"></span></asp:LinkButton>
                                        </ItemTemplate>
                                        <ControlStyle CssClass="btn btn-danger" />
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
                                <h4 class="modal-title" id="myModalLabel">Departamento</h4>
                            </div>
                            <div class="col-md-12 col-lg-12 col-sm-12 col-xs-12 form-group">
                                <div class="col-md-6 col-md-offset-6 col-lg-6 col-lg-offset-3 col-sm-6 col-sm-offset-3 col-xs-12">
                                    <asp:Label ID="lblMsg" runat="server" Visible="false" role="alert"></asp:Label>
                                </div>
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
                                            <div class="col-md-12 col-lg-12 col-sm-12 col-xs-12">
                                                <div class="col-md-2 col-md-offset-5 col-lg-2 col-lg-offset-5 col-sm-2 col-sm-offset-5 col-xs-12">
                                                    <asp:LinkButton ID="btnSalvar" CssClass="btn btn-success btn-block" runat="server" OnClick="btnSalvar_Click"><span class="glyphicon glyphicon-floppy-disk"></span> Salvar</asp:LinkButton>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>

                            <!-- Botão Fechar  -->
                            <div class="modal-footer">
                                <button type="button" class="btn btn-default" data-dismiss="modal">Fechar</button>
                            </div>
                        </div>
                    </div>
                </div>
            </asp:Panel>


        </div>
    </div>

</asp:Content>
