<%@ Page Title="" Language="C#" MasterPageFile="~/masterInterna.master" AutoEventWireup="true" CodeBehind="WFEntidade.aspx.cs" Inherits="Visao.pages.WFBuscaEntidade" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">

    <div class="row">
        <div class="col-md-12 col-lg-12 col-sm-12 col-xs-12">

            <div class="panel panel-info flutuar">
                <div class="panel-heading">
                    <h4>Entidade</h4>
                </div>
                <div class="panel-body">
                    <!-- Form -->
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
                        <asp:GridView ID="gdwBuscaEntidade" runat="server" AutoGenerateColumns="False" CssClass="table table-bordered table-responsive" OnRowDataBound="gdwBuscaEntidade_RowDataBound" OnRowCommand="gdwBuscaEntidade_RowCommand" CellPadding="4" ForeColor="#333333" GridLines="None">
                            <AlternatingRowStyle BackColor="White" />
                            <Columns>
                                <asp:BoundField AccessibleHeaderText="EntidadeID" DataField="_EntidadeID" HeaderText="ID" />
                                <asp:BoundField AccessibleHeaderText="Contato" DataField="_Contato" HeaderText="Contato" />
                                <asp:BoundField AccessibleHeaderText="Nome" DataField="_Nome" FooterText="Nome" HeaderText="Nome" />
                                <asp:BoundField AccessibleHeaderText="Telefone" DataField="_Telefone" HeaderText="Telefone" />
                                <asp:BoundField AccessibleHeaderText="CNPJ" DataField="_Cnpj" HeaderText="CNPJ" />
                                <asp:BoundField AccessibleHeaderText="Rua" DataField="_logradouro" HeaderText="Rua" />
                                <asp:BoundField AccessibleHeaderText="Bairro" DataField="_Bairro" HeaderText="Bairro" />
                                <asp:BoundField AccessibleHeaderText="Numero" DataField="_Numero" HeaderText="Numero" />
                                <asp:BoundField AccessibleHeaderText="Cidade" DataField="_Cidade" HeaderText="Cidade" />
                                <asp:BoundField AccessibleHeaderText="UF" DataField="_Estado" HeaderText="UF" />
                                <asp:BoundField AccessibleHeaderText="CEP" DataField="_Cep" HeaderText="CEP" />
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
                                    <div class="col-md-6 col-md-offset-6 col-lg-6 col-lg-offset-3 col-sm-6 col-sm-offset-3 col-xs-12">
                                        <asp:Label ID="lblMsg" runat="server" Visible="false" role="alert"></asp:Label>
                                    </div>
                                    <div class="panel-heading"></div>
                                    <div class="panel-body">
                                        <!-- Contato -->
                                        <div class="col-md-6 col-lg-6 col-sm-6 col-xs-12">
                                            <div class="panel panel-info">
                                                <div class="panel-heading">Informações da Entidade</div>
                                                <div class="panel-body">
                                                    <div>
                                                        <asp:Label ID="lblID" runat="server" Enabled="False" Visible="True"></asp:Label>
                                                    </div>
                                                    <div>
                                                        <label>Contato:</label>
                                                        <asp:TextBox runat="server" ID="txtContato" CssClass="form-control"></asp:TextBox>
                                                    </div>
                                                    <div>
                                                        <label>Nome:</label>
                                                        <asp:TextBox runat="server" ID="txtNome" CssClass="form-control"></asp:TextBox>
                                                    </div>
                                                    <div>
                                                        <label>Telefone:</label>
                                                        <asp:TextBox runat="server" ID="txtTelefone" CssClass="form-control" onkeyup="formataTelefone(this,event);"></asp:TextBox>
                                                    </div>
                                                    <div>
                                                        <label>CNPJ:</label>
                                                        <asp:TextBox runat="server" ID="txtCnpj" CssClass="form-control" onkeyup="formataCNPJ(this,event);"></asp:TextBox>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>

                                        <!-- Endereço -->
                                        <div class="col-md-6 col-lg-6 col-sm-6 col-xs-12">
                                            <div id="enderecoMembro" class="panel panel-info">
                                                <div class="panel-heading">Endereço</div>
                                                <div class="panel-body">
                                                    <div>
                                                        <label>Rua:</label>
                                                        <asp:TextBox runat="server" ID="txtRua" CssClass="form-control"></asp:TextBox>
                                                    </div>
                                                    <div>
                                                        <label>Bairro:</label>
                                                        <asp:TextBox runat="server" ID="txtBairro" CssClass="form-control"></asp:TextBox>
                                                    </div>
                                                    <div>
                                                        <label>Numero:</label>
                                                        <asp:TextBox runat="server" ID="txtNumero" CssClass="form-control" onkeyup="formataInteiro(this,event);"></asp:TextBox>
                                                    </div>
                                                    <div>
                                                        <label>Cidade:</label>
                                                        <asp:TextBox runat="server" ID="txtCidade" CssClass="form-control"></asp:TextBox>
                                                    </div>
                                                    <div>
                                                        <label>UF:</label>
                                                        <asp:DropDownList ID="ddlUf" runat="server" CssClass="form-control">
                                                            <asp:ListItem Value="0">Selecionar...</asp:ListItem>
                                                            <asp:ListItem>AC</asp:ListItem>
                                                            <asp:ListItem>AL</asp:ListItem>
                                                            <asp:ListItem>AM</asp:ListItem>
                                                            <asp:ListItem>AP</asp:ListItem>
                                                            <asp:ListItem>BA</asp:ListItem>
                                                            <asp:ListItem>CE</asp:ListItem>
                                                            <asp:ListItem>DF</asp:ListItem>
                                                            <asp:ListItem>ES</asp:ListItem>
                                                            <asp:ListItem>GO</asp:ListItem>
                                                            <asp:ListItem>MA</asp:ListItem>
                                                            <asp:ListItem>MG</asp:ListItem>
                                                            <asp:ListItem>MS</asp:ListItem>
                                                            <asp:ListItem>MT</asp:ListItem>
                                                            <asp:ListItem>PA</asp:ListItem>
                                                            <asp:ListItem>PB</asp:ListItem>
                                                            <asp:ListItem>PE</asp:ListItem>
                                                            <asp:ListItem>PI</asp:ListItem>
                                                            <asp:ListItem>PR</asp:ListItem>
                                                            <asp:ListItem>RJ</asp:ListItem>
                                                            <asp:ListItem>RN</asp:ListItem>
                                                            <asp:ListItem>RO</asp:ListItem>
                                                            <asp:ListItem>RR</asp:ListItem>
                                                            <asp:ListItem>RS</asp:ListItem>
                                                            <asp:ListItem>SC</asp:ListItem>
                                                            <asp:ListItem>SE</asp:ListItem>
                                                            <asp:ListItem>SP</asp:ListItem>
                                                            <asp:ListItem>TO</asp:ListItem>
                                                        </asp:DropDownList>
                                                    </div>
                                                    <div>
                                                        <label>CEP:</label>
                                                        <asp:TextBox runat="server" ID="txtCep" CssClass="form-control" onkeyup="formataInteiro(this,event);"></asp:TextBox>
                                                    </div>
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
    </div>

</asp:Content>
