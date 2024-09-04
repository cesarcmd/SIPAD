<%@ Page Title="" Language="C#" MasterPageFile="~/masterInterna.master" AutoEventWireup="true" CodeBehind="WFFuncionario.aspx.cs" Inherits="Visao.pages.WFBuscaFuncionario" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">

    <div class="row">
        <div class="col-md-12 col-lg-12 col-sm-12 col-xs-12">
            <div id="GVBuscaFuncionario" class="panel panel-info">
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
                        <asp:GridView ID="gdwBuscaFuncionario" runat="server" AutoGenerateColumns="False" OnSelectedIndexChanged="gdwBuscaFuncionario_SelectedIndexChanged" DataKeyNames="_FuncionarioID" BackColor="White" BorderColor="#3366CC" BorderStyle="None" BorderWidth="1px" CellPadding="4" CssClass="table table-condensed table-responsive" OnRowDataBound="gdwBuscaFuncionario_RowDataBound">
                            <Columns>
                                <asp:BoundField AccessibleHeaderText="FuncionarioID" DataField="_FuncionarioID" HeaderText="ID" />
                                <asp:BoundField AccessibleHeaderText="Nome" DataField="_Nome" FooterText="Nome" HeaderText="Nome" />
                                <asp:BoundField AccessibleHeaderText="Telefone" DataField="_Telefone" HeaderText="Telefone" />
                                <asp:BoundField AccessibleHeaderText="Email" DataField="_Email" HeaderText="Email" />
                                <asp:BoundField AccessibleHeaderText="Data Nascimento" DataField="_DtNascimento" HeaderText="Data de Nascimento" />
                                <asp:BoundField AccessibleHeaderText="Estado Civil" DataField="_EstadoCivil" HeaderText="Estado Civil" />
                                <asp:BoundField AccessibleHeaderText="Mãe" DataField="_Mae" HeaderText="Mãe" />
                                <asp:BoundField AccessibleHeaderText="Pai" DataField="_Pai" HeaderText="Pai" />
                                <asp:BoundField AccessibleHeaderText="Departamento" DataField="_Departamento._DepartamentoID" HeaderText="Departamento" />
                                <asp:BoundField AccessibleHeaderText="Salário" DataField="_Salario" HeaderText="Salário" />
                                <asp:BoundField AccessibleHeaderText="Rua" DataField="_logradouro" HeaderText="Rua" />
                                <asp:BoundField AccessibleHeaderText="Bairro" DataField="_Bairro" HeaderText="Bairro" />
                                <asp:BoundField AccessibleHeaderText="Numero" DataField="_Numero" HeaderText="Numero" />
                                <asp:BoundField AccessibleHeaderText="Cidade" DataField="_Cidade" HeaderText="Cidade" />
                                <asp:BoundField AccessibleHeaderText="UF" DataField="_Estado" HeaderText="UF" />
                                <asp:BoundField AccessibleHeaderText="CEP" DataField="_Cep" HeaderText="CEP" />
                                <asp:BoundField AccessibleHeaderText="Usuário" DataField="_Usuario" HeaderText="Usuário" />
                                <asp:BoundField AccessibleHeaderText="Perfil" DataField="_Perfil._PerfilID" HeaderText="Perfil" />
                                <asp:CommandField AccessibleHeaderText="Selecionar" ButtonType="Button" ShowSelectButton="True" />
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
                <!-- Painel Modal  -->
                <asp:Panel ID="pnlModal" runat="server" Visible="False">
                    <!-- Inicio Modal  -->
                    <div class="modal fade modal-webform">
                        <div class="modal-dialog modal-lg">
                            <div class="modal-content">
                                <div class="modal-header">
                                    <button type="button" class="close" data-dismiss="modal"><span aria-hidden="true">&times;</span><span class="sr-only">Fechar</span></button>
                                    <h4 class="modal-title" id="myModalLabel">Funcionario</h4>
                                </div>
                                <div class="panel panel-info">
                                    <div class="panel-heading"></div>
                                    <div class="panel-body">

                                        <asp:Label ID="lblID" runat="server" Enabled="False"></asp:Label>

                                        <!-- Foto  -->
                                        <div class="col-md-12 col-lg-12 col-sm-12 col-xs-12">
                                            <div class="panel panel-info">
                                                <div class="panel-heading">Foto do Funcionário</div>
                                                <div class="panel-body">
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
                                                </div>
                                            </div>
                                        </div>

                                        <!-- Contato -->
                                        <div class="col-md-6 col-lg-6 col-sm-6 col-xs-12">
                                            <div id="infoFuncionario" class="panel panel-info">
                                                <div class="panel-heading">Informações do Funcionário</div>
                                                <div class="panel-body">

                                                    <div>
                                                        <label>Nome:</label>
                                                        <asp:TextBox runat="server" ID="txtNome" CssClass="form-control"></asp:TextBox>
                                                    </div>
                                                    <div>
                                                        <label>Telefone:</label>
                                                        <asp:TextBox runat="server" ID="txtTelefone" CssClass="form-control" data-mask="(99) 9999-9999"></asp:TextBox>
                                                    </div>
                                                    <div>
                                                        <label>E-Mail:</label>
                                                        <asp:TextBox runat="server" ID="txtEmail" CssClass="form-control"></asp:TextBox>
                                                    </div>
                                                    <div>
                                                        <label for="data">Data de Nascimento:</label>
                                                        <asp:TextBox runat="server" ID="txtDtNasc" CssClass="form-control datepicker"></asp:TextBox>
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
                                                        <label>Nome da Mãe:</label>
                                                        <asp:TextBox runat="server" ID="txtMae" CssClass="form-control"></asp:TextBox>
                                                    </div>
                                                    <div>
                                                        <label>Nome do Pai:</label>
                                                        <asp:TextBox runat="server" ID="txtPai" CssClass="form-control"></asp:TextBox>
                                                    </div>

                                                    <div>
                                                        <label>Departamento:</label>
                                                        <asp:DropDownList ID="ddlDepartamento" runat="server" CssClass="form-control">
                                                            <asp:ListItem Value="0">Selecionar...</asp:ListItem>
                                                        </asp:DropDownList>
                                                    </div>

                                                    <div>
                                                        <label>Salário</label>
                                                        <asp:TextBox runat="server" ID="txtSalario" CssClass="form-control"></asp:TextBox>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>

                                        <!--    Endereço     -->
                                        <div class="col-md-6 col-lg-6 col-sm-6 col-xs-12">
                                            <div id="enderecoFuncionario" class="panel panel-info">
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
                                                        <asp:TextBox runat="server" ID="txtNumero" CssClass="form-control"></asp:TextBox>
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
                                                        <asp:TextBox runat="server" ID="txtCep" CssClass="form-control" data-mask="99.999-999"></asp:TextBox>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>

                                        <!-- Acesso -->
                                        <div class="col-md-6 col-lg-6 col-sm-6 col-xs-12">
                                            <div id="acessoFuncionario" class="panel panel-info">
                                                <div class="panel-heading">Acesso do Funcionário</div>
                                                <div class="panel-body">
                                                    <div>
                                                        <label>Usuário</label>
                                                        <asp:TextBox runat="server" ID="txtUsuário" CssClass="form-control"></asp:TextBox>
                                                    </div>
                                                    <div>
                                                        <label>Senha</label>
                                                        <asp:TextBox runat="server" ID="txtSenha" CssClass="form-control" TextMode="Password"></asp:TextBox>
                                                    </div>
                                                    <div>
                                                        <label>Perfil</label>
                                                        <asp:DropDownList ID="ddlPerfil" runat="server" CssClass="form-control">
                                                            <asp:ListItem Value="0">Selecionar...</asp:ListItem>
                                                        </asp:DropDownList>
                                                    </div>

                                                </div>
                                            </div>
                                        </div>

                                    </div>
                                    <!-- Botões -->
                                    <div class="row">
                                        <div class="col-md-2 col-md-offset-2 col-lg-2 col-lg-offset-2 col-sm-2 col-sm-offset-2 col-xs-12">
                                            <asp:LinkButton ID="btnSalvar" CssClass="btn btn-success btn-block" runat="server" OnClick="btnSalvar_Click"><span class="glyphicon glyphicon-floppy-disk"></span> Salvar</asp:LinkButton>
                                        </div>
                                        <div class="col-md-2 col-lg-2 col-sm-2 col-xs-12">
                                            <asp:LinkButton ID="btnExcluir" CssClass="btn btn-danger btn-block" runat="server" OnClick="btnExcluir_Click"><span class="glyphicon glyphicon glyphicon-trash"></span> Excluir</asp:LinkButton>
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
