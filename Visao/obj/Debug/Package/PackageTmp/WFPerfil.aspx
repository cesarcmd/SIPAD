<%@ Page Title="" Language="C#" MasterPageFile="~/masterInterna.master" AutoEventWireup="true" CodeBehind="WFPerfil.aspx.cs" Inherits="Visao.WFPerfil" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">

    <div class="row">
        <div class="col-md-12 col-lg-12 col-sm-12 col-xs-12">

            <div class="panel panel-info flutuar">
                <div class="panel-heading">
                    <h4>Perfil</h4>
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

                    <!--  Grid  -->
                    <div class="col-md-12 col-lg-12 col-sm-12 col-xs-12 table-responsive">
                        <asp:GridView ID="gdwBuscaPerfil" runat="server" AutoGenerateColumns="False" CssClass="table table-bordered table-responsive" OnRowDataBound="gdwBuscaPerfil_RowDataBound" OnRowCommand="gdwBuscaPerfil_RowCommand" CellPadding="4" ForeColor="#333333" GridLines="None">
                            <AlternatingRowStyle BackColor="White" />
                            <Columns>
                                <asp:BoundField AccessibleHeaderText="PerfilID" DataField="_PerfilID" HeaderText="ID" />
                                <asp:BoundField AccessibleHeaderText="Cargo" DataField="_Nome" HeaderText="Cargo" />
                                <asp:BoundField AccessibleHeaderText="Descricao" DataField="_Descricao" HeaderText="Descrição" />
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

            <!-- Inicio Modal  -->
            <asp:Panel ID="pnlModal" runat="server" Visible="false">
                <div class="modal fade  modal-webform">
                    <div class="modal-dialog modal-lg">
                        <div class="modal-content">
                            <div class="modal-header">
                                <button type="button" class="close" data-dismiss="modal"><span aria-hidden="true">&times;</span><span class="sr-only">Fechar</span></button>
                                <h4 class="modal-title" id="myModalLabel">Perfil</h4>
                            </div>
                            <div class="col-md-6 col-md-offset-6 col-lg-6 col-lg-offset-3 col-sm-6 col-sm-offset-3 col-xs-12">
                                <asp:Label ID="lblMsg" runat="server" Visible="false" role="alert"></asp:Label>
                            </div>
                            <!--  Form  -->
                            <div class="col-md-12 col-lg-12 col-sm-12 col-xs-12">
                                <div class="panel panel-info">
                                    <div class="panel-heading">Informações do Perfil</div>
                                    <div class="panel-body">
                                        <asp:Label ID="lblID" runat="server" Visible="False"></asp:Label>
                                        <asp:Label ID="lblIDAcesso" runat="server" Visible="False"></asp:Label>
                                        <div>
                                            <label>Cargo:</label>
                                            <asp:TextBox runat="server" ID="txtCargo" CssClass="form-control"></asp:TextBox>
                                        </div>
                                        <div>
                                            <label>Descrição:</label>
                                            <asp:TextBox runat="server" ID="txtDescricao" CssClass="form-control" TextMode="MultiLine" Rows="3"></asp:TextBox>
                                        </div>

                                    </div>
                                </div>
                            </div>

                            <!--  Grid  -->
                            <div class="col-md-12 col-lg-12 col-sm-12 col-xs-12 table-responsive">
                                <div class="panel panel-info">
                                    <div class="panel-heading">Acessos do Perfil</div>
                                    <div class="panel-body">
                                        <div class="col-md-12 col-lg-12 col-sm-12 col-xs-12 table-responsive">
                                            <table border="1" class="table table-bordered table-responsive">
                                                <tr class="table table-bordered table-responsive">
                                                    <td></td>
                                                    <td><b>Alterar</b></td>
                                                    <td><b>Excluir</b></td>
                                                    <td><b>Incluir</b></td>
                                                    <td><b>Pesquisar</b></td>
                                                    <td></td>
                                                    <td></td>
                                                </tr>
                                                <tr>
                                                    <td>Departamentos</td>
                                                    <td>
                                                        <asp:CheckBox ID="depAlterar" runat="server" /></td>
                                                    <td>
                                                        <asp:CheckBox ID="depExcluir" runat="server" /></td>
                                                    <td>
                                                        <asp:CheckBox ID="depIncluir" runat="server" /></td>
                                                    <td>
                                                        <asp:CheckBox ID="depPesquisar" runat="server" /></td>
                                                    <td>
                                                        <asp:LinkButton ID="btnTodosDep" runat="server" CssClass="btn btn-default" OnClick="btnTodosDep_Click">Todos</asp:LinkButton></td>
                                                    <td>
                                                        <asp:LinkButton ID="btnLimparDep" runat="server" CssClass="btn btn-default" OnClick="btnLimparDep_Click">Limpar</asp:LinkButton></td>
                                                </tr>
                                                <tr>
                                                    <td>Documentos</td>
                                                    <td>
                                                        <asp:CheckBox ID="docAlterar" runat="server" /></td>
                                                    <td>
                                                        <asp:CheckBox ID="docExcluir" runat="server" /></td>
                                                    <td>
                                                        <asp:CheckBox ID="docIncluir" runat="server" /></td>
                                                    <td>
                                                        <asp:CheckBox ID="docPesquisar" runat="server" /></td>
                                                    <td>
                                                        <asp:LinkButton ID="btnTodosDoc" runat="server" CssClass="btn btn-default" OnClick="btnTodosDoc_Click">Todos</asp:LinkButton></td>
                                                    <td>
                                                        <asp:LinkButton ID="btnLimparDoc" runat="server" CssClass="btn btn-default" OnClick="btnLimparDoc_Click">Limpar</asp:LinkButton></td>
                                                </tr>
                                                <tr>
                                                    <td>Entidades</td>
                                                    <td>
                                                        <asp:CheckBox ID="entAlterar" runat="server" /></td>
                                                    <td>
                                                        <asp:CheckBox ID="entExcluir" runat="server" /></td>
                                                    <td>
                                                        <asp:CheckBox ID="entIncluir" runat="server" /></td>
                                                    <td>
                                                        <asp:CheckBox ID="entPesquisar" runat="server" /></td>
                                                    <td>
                                                        <asp:LinkButton ID="btnTodosEnt" runat="server" CssClass="btn btn-default" OnClick="btnTodosEnt_Click">Todos</asp:LinkButton></td>
                                                    <td>
                                                        <asp:LinkButton ID="btnLimparEnt" runat="server" CssClass="btn btn-default" OnClick="btnLimparEnt_Click">Limpar</asp:LinkButton></td>
                                                </tr>
                                                <tr>
                                                    <td>Funcionário</td>
                                                    <td>
                                                        <asp:CheckBox ID="funAlterar" runat="server" /></td>
                                                    <td>
                                                        <asp:CheckBox ID="funExcluir" runat="server" /></td>
                                                    <td>
                                                        <asp:CheckBox ID="funIncluir" runat="server" /></td>
                                                    <td>
                                                        <asp:CheckBox ID="funPesquisar" runat="server" /></td>
                                                    <td>
                                                        <asp:LinkButton ID="btnTodosFun" runat="server" CssClass="btn btn-default" OnClick="btnTodosFun_Click">Todos</asp:LinkButton></td>
                                                    <td>
                                                        <asp:LinkButton ID="btnLimparFun" runat="server" CssClass="btn btn-default" OnClick="btnLimparFun_Click">Limpar</asp:LinkButton></td>
                                                </tr>
                                                <tr>
                                                    <td>Membros</td>
                                                    <td>
                                                        <asp:CheckBox ID="memAlterar" runat="server" /></td>
                                                    <td>
                                                        <asp:CheckBox ID="memExcluir" runat="server" /></td>
                                                    <td>
                                                        <asp:CheckBox ID="memIncluir" runat="server" /></td>
                                                    <td>
                                                        <asp:CheckBox ID="memPesquisar" runat="server" /></td>
                                                    <td>
                                                        <asp:LinkButton ID="btnTodosMem" runat="server" CssClass="btn btn-default" OnClick="btnTodosMem_Click">Todos</asp:LinkButton></td>
                                                    <td>
                                                        <asp:LinkButton ID="btnLimparMem" runat="server" CssClass="btn btn-default" OnClick="btnLimparMem_Click">Limpar</asp:LinkButton></td>
                                                </tr>
                                                <tr>
                                                    <td>Perfil</td>
                                                    <td>
                                                        <asp:CheckBox ID="perAlterar" runat="server" /></td>
                                                    <td>
                                                        <asp:CheckBox ID="perExcluir" runat="server" /></td>
                                                    <td>
                                                        <asp:CheckBox ID="perIncluir" runat="server" /></td>
                                                    <td>
                                                        <asp:CheckBox ID="perPesquisar" runat="server" /></td>
                                                    <td>
                                                        <asp:LinkButton ID="btnTodosPer" runat="server" CssClass="btn btn-default" OnClick="btnTodosPer_Click">Todos</asp:LinkButton></td>
                                                    <td>
                                                        <asp:LinkButton ID="btnLimparPer" runat="server" CssClass="btn btn-default" OnClick="btnLimparPer_Click">Limpar</asp:LinkButton></td>
                                                </tr>
                                                <tr>
                                                    <td>Tipo de Documento</td>
                                                    <td>
                                                        <asp:CheckBox ID="tipDocAlterar" runat="server" /></td>
                                                    <td>
                                                        <asp:CheckBox ID="tipDocExcluir" runat="server" /></td>
                                                    <td>
                                                        <asp:CheckBox ID="tipDocIncluir" runat="server" /></td>
                                                    <td>
                                                        <asp:CheckBox ID="tipDocPesquisar" runat="server" /></td>
                                                    <td>
                                                        <asp:LinkButton ID="btnTodostipDoc" runat="server" CssClass="btn btn-default" OnClick="btnTodostipDoc_Click">Todos</asp:LinkButton></td>
                                                    <td>
                                                        <asp:LinkButton ID="btnLimpartipDoc" runat="server" CssClass="btn btn-default" OnClick="btnLimpartipDoc_Click">Limpar</asp:LinkButton></td>
                                                </tr>
                                            </table>
                                        </div>

                                    </div>
                                </div>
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
            </asp:Panel>


        </div>
    </div>

</asp:Content>
