<%@ Page Title="" Language="C#" MasterPageFile="~/masterInterna.master" AutoEventWireup="true" CodeBehind="WFMembros.aspx.cs" Inherits="Visao.pages.WFBuscaMembro" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
    <div class="row">
        <div class="col-md-12 col-lg-12 col-sm-12 col-xs-12">
            <div id="GVBuscaMembro" class="panel panel-info flutuar">
                <div class="panel-heading">
                    <h4>Membros</h4>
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
                        <asp:GridView ID="gdwBuscaMembro" runat="server" AutoGenerateColumns="False" CssClass="table table-bordered table-responsive" OnRowDataBound="gdwBuscaMembro_RowDataBound" OnRowCommand="gdwBuscaMembro_RowCommand" CellPadding="4" ForeColor="#333333" GridLines="None">
                            <AlternatingRowStyle BackColor="White" />
                            <Columns>
                                <asp:BoundField AccessibleHeaderText="MembrosID" DataField="_MembrosID" HeaderText="ID" />
                                <asp:BoundField AccessibleHeaderText="Nome" DataField="_Nome" FooterText="Nome" HeaderText="Nome" />
                                <asp:BoundField AccessibleHeaderText="Telefone" DataField="_Telefone" HeaderText="Telefone" />
                                <asp:BoundField AccessibleHeaderText="Email" DataField="_Email" HeaderText="Email" />
                                <asp:BoundField AccessibleHeaderText="Data Nascimento" DataField="_DtNascimento" HeaderText="Data de Nascimento" />
                                <asp:BoundField AccessibleHeaderText="Trabalho" DataField="_FirmaTrabalho" HeaderText="Estado Civil" />
                                <asp:BoundField AccessibleHeaderText="Mãe" DataField="_Mae" HeaderText="Mãe" />
                                <asp:BoundField AccessibleHeaderText="Pai" DataField="_Pai" HeaderText="Pai" />
                                <asp:BoundField AccessibleHeaderText="Estado Civil" DataField="_EstadoCivil" HeaderText="Estado Civil" />
                                <asp:BoundField AccessibleHeaderText="Nome do Conjugue" DataField="_Conjugue" HeaderText="Conjugue" />
                                <asp:BoundField AccessibleHeaderText="Data do Casamento" DataField="_DtCasamento" HeaderText="Data de Casamento" />
                                <asp:BoundField AccessibleHeaderText="Trabalho" DataField="_FirmaTrabalho" HeaderText="Trabalho" />
                                <asp:BoundField AccessibleHeaderText="Rua" DataField="_logradouro" HeaderText="Rua" />
                                <asp:BoundField AccessibleHeaderText="Bairro" DataField="_Bairro" HeaderText="Bairro" />
                                <asp:BoundField AccessibleHeaderText="Numero" DataField="_Numero" HeaderText="Numero" />
                                <asp:BoundField AccessibleHeaderText="Cidade" DataField="_Cidade" HeaderText="Cidade" />
                                <asp:BoundField AccessibleHeaderText="UF" DataField="_Estado" HeaderText="UF" />
                                <asp:BoundField AccessibleHeaderText="CEP" DataField="_Cep" HeaderText="CEP" />
                                <asp:ImageField DataImageUrlField="_Foto" DataImageUrlFormatString="~/FotoMem/{0}" HeaderText="Foto">
                                    <ControlStyle Width="80px" />
                                </asp:ImageField>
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



                <asp:Panel ID="pnlModal" runat="server" Visible="false">
                    <!-- Inicio Modal  -->
                    <div class="modal fade modal-webform">
                        <div class="modal-dialog modal-lg">
                            <div class="modal-content">
                                <div class="modal-header">
                                    <button type="button" class="close" data-dismiss="modal"><span aria-hidden="true">&times;</span><span class="sr-only">Fechar</span></button>
                                    <h4 class="modal-title" id="myModalLabel">Membros</h4>
                                </div>
                                <div class="col-md-6 col-md-offset-6 col-lg-6 col-lg-offset-3 col-sm-6 col-sm-offset-3 col-xs-12">
                                    <asp:Label ID="lblMsg" runat="server" Visible="false" role="alert"></asp:Label>
                                </div>
                                <div class="panel panel-info flutuar">
                                    <div class="panel-heading"></div>
                                    <div class="panel-body">

                                        <!-- Foto  -->
                                        <div class="col-md-12 col-lg-12 col-sm-12 col-xs-12">
                                            <div id="fotoMembro" class="panel panel-info">
                                                <div class="panel-heading">Foto do Membro</div>
                                                <div class="panel-body">

                                                    <asp:Label ID="lblID" runat="server" Visible="false"></asp:Label>
                                                    <!-- Escolher Foto  -->
                                                    <asp:Panel ID="pnlEscolherFoto" runat="server">
                                                        <div class="centralizar" style="width: 200px; height: 200px;">
                                                            <div class="fileinput fileinput-new" data-provides="fileinput">
                                                                <div class="fileinput-new thumbnail centralizar" style="width: 200px; height: 150px;">
                                                                    <img data-src="holder.js/100%x100%" alt="...">
                                                                </div>
                                                                <div class="fileinput-preview fileinput-exists thumbnail" style="max-width: 200px; max-height: 150px;"></div>
                                                                <div>
                                                                    <span class="btn btn-default btn-file">
                                                                        <span class="fileinput-new">Escolher Foto</span>
                                                                        <span class="fileinput-exists">Alterar</span>
                                                                        <asp:FileUpload ID="fuFoto" runat="server" CssClass="centralizar" name="..." />
                                                                    </span>
                                                                    <a href="#" class="btn btn-default fileinput-exists" data-dismiss="fileinput">Remover</a>
                                                                </div>
                                                            </div>
                                                        </div>
                                                    </asp:Panel>
                                                    <!-- Alterar Foto  -->
                                                    <asp:Panel ID="pnlAtribuirFoto" runat="server" Visible="false">
                                                        <div class="row">
                                                            <div class="col-md-2 col-md-offset-5 col-lg-2 col-lg-offset-5 col-sm-2 col-sm-offset-5 col-xs-12">
                                                                <asp:GridView ID="gdwFoto" runat="server" AutoGenerateColumns="False" CssClass="img-responsive img-thumbnail centralizar" BorderColor="White">
                                                                    <Columns>
                                                                        <asp:ImageField DataImageUrlField="_Foto" DataImageUrlFormatString="~/FotoMem/{0}">
                                                                            <ControlStyle Width="100px" CssClass="img-responsive img-thumbnail centralizar" />
                                                                        </asp:ImageField>
                                                                    </Columns>
                                                                </asp:GridView>
                                                                <asp:LinkButton ID="btnAlterarFoto" runat="server" CssClass="btn btn-default" OnClick="btnAlterarFoto_Click">Alterar Foto</asp:LinkButton>
                                                                <asp:Label ID="lblFoto" runat="server" Text="" Visible="false"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </asp:Panel>
                                                </div>
                                            </div>
                                        </div>


                                        <!-- Contato -->
                                        <div class="col-md-6 col-lg-6 col-sm-6 col-xs-12">
                                            <div id="infoMembro" class="panel panel-info">
                                                <div class="panel-heading">Informações do Membro</div>
                                                <div class="panel-body">

                                                    <div>
                                                        <label>Nome:</label>
                                                        <asp:TextBox runat="server" ID="txtNome" CssClass="form-control"></asp:TextBox>
                                                    </div>
                                                    <div>
                                                        <label>Telefone:</label>
                                                        <asp:TextBox runat="server" ID="txtTelefone" CssClass="form-control" onkeyup="formataTelefone(this,event);"></asp:TextBox>
                                                    </div>
                                                    <div>
                                                        <label>E-Mail:</label>
                                                        <asp:TextBox runat="server" ID="txtEmail" CssClass="form-control"></asp:TextBox>
                                                    </div>
                                                    <div>
                                                        <label for="date">Data de Nascimento:</label>
                                                        <asp:TextBox runat="server" ID="txtDtNasc" CssClass="form-control datepicker" onkeyup="formataData(this,event);"></asp:TextBox>
                                                    </div>
                                                    <div>
                                                        <label>Trabalho:</label>
                                                        <asp:TextBox runat="server" ID="txtTrabalho" CssClass="form-control"></asp:TextBox>
                                                    </div>
                                                    <div>
                                                        <label>Nome da Mãe:</label>
                                                        <asp:TextBox runat="server" ID="txtMae" CssClass="form-control"></asp:TextBox>
                                                    </div>
                                                    <div>
                                                        <label>Nome do Pai:</label>
                                                        <asp:TextBox runat="server" ID="txtPai" CssClass="form-control"></asp:TextBox>
                                                    </div>
                                                    <div>
                                                        <label>Estado Civil:</label>
                                                        <asp:DropDownList ID="ddlEstCivil" runat="server" CssClass="form-control">
                                                            <asp:ListItem Value="0">Selecionar...</asp:ListItem>
                                                            <asp:ListItem>Casado</asp:ListItem>
                                                            <asp:ListItem>Solteiro</asp:ListItem>
                                                            <asp:ListItem>Divorciado</asp:ListItem>
                                                            <asp:ListItem>Outros</asp:ListItem>
                                                        </asp:DropDownList>
                                                    </div>
                                                    <div>
                                                        <label>Nome do Conjugue:</label>
                                                        <asp:TextBox runat="server" ID="txtConjugue" CssClass="form-control"></asp:TextBox>
                                                    </div>
                                                    <div>
                                                        <label for="date">Data de Casamento:</label>
                                                        <asp:TextBox runat="server" ID="txtDtCasamento" CssClass="form-control datepicker" onkeyup="formataData(this,event);"></asp:TextBox>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>

                                        <!--    Endereço     -->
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
                                                        <asp:TextBox runat="server" ID="txtCep" CssClass="form-control" onkeyup="formataCEP(this,event);"></asp:TextBox>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>


                                    </div>
                                    <!-- Botões -->
                                    <div class="row">
                                        <div class="col-md-2 col-md-offset-5 col-lg-2 col-lg-offset-5 col-sm-2 col-sm-offset-5 col-xs-12">
                                            <asp:LinkButton ID="btnSalvar" CssClass="btn btn-success btn-block" runat="server" OnClick="btnSalvar_Click"><span class="glyphicon glyphicon-floppy-disk"></span> Salvar</asp:LinkButton>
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
