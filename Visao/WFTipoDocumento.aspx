<%@ Page Title="" Language="C#" MasterPageFile="~/masterInterna.master" AutoEventWireup="true" CodeBehind="WFTipoDocumento.aspx.cs" Inherits="Visao.WFTipoDocumento" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">

    <div class="row">
        <div class="col-md-12 col-lg-12 col-sm-12 col-xs-12">
            <div class="col-md-12 col-lg-12 col-sm-12 col-xs-12">
                <div class="panel panel-info">
                    <div class="panel-heading"><h4>Tipo de Documento</h4></div>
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

                            <asp:GridView ID="gdwTipoDocumento" runat="server" AutoGenerateColumns="False" CssClass="table table-bordered table-responsive" OnRowDataBound="gdwTipoDocumento_RowDataBound" OnRowCommand="gdwTipoDocumento_RowCommand" CellPadding="4" ForeColor="#333333" GridLines="None">
                                <AlternatingRowStyle BackColor="White" />
                                <Columns>
                                    <asp:BoundField AccessibleHeaderText="TipoDocumentoID" DataField="_TipoDocumentoID" FooterText="Nome" HeaderText="TipoDocumentoID" />
                                    <asp:BoundField AccessibleHeaderText="Nome" DataField="_Nome" HeaderText="Nome" />
                                    <asp:BoundField AccessibleHeaderText="Modelo" DataField="_Modelo" HeaderText="Modelo" />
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


            <asp:Panel ID="pnlModal" runat="server" Visible="false">
                <!-- Inicio Modal  -->
                <div class="modal fade modal-webform">
                    <div class="modal-dialog modal-lg">
                        <div class="modal-content">
                            <div class="modal-header">
                                <button type="button" class="close" data-dismiss="modal"><span aria-hidden="true">&times;</span><span class="sr-only">Fechar</span></button>
                                <h4 class="modal-title" id="myModalLabel">Tipo de Documento</h4>
                            </div>

                            <div class="col-md-6 col-md-offset-6 col-lg-6 col-lg-offset-3 col-sm-6 col-sm-offset-3 col-xs-12">
                                <asp:Label ID="lblMsg" runat="server" Visible="false" role="alert"></asp:Label>
                            </div>

                            <div class="col-md-12 col-lg-12 col-sm-12 col-xs-12">
                                <div class="panel panel-info">
                                    <div class="panel-heading"></div>
                                    <div class="panel-body">
                                        <div>
                                            <asp:Label ID="lblID" runat="server" Visible="False"></asp:Label>
                                        </div>
                                        <div>
                                            <label>Nome:</label>
                                            <asp:TextBox runat="server" ID="txtNomeDoc" CssClass="form-control"></asp:TextBox>
                                        </div>
                                        <div>
                                            <label>Modelo:</label>
                                            <asp:RadioButtonList ID="rblModelo" runat="server" RepeatDirection="Horizontal" OnSelectedIndexChanged="rblModelo_SelectedIndexChanged" AutoPostBack="True">
                                                <asp:ListItem Value="0">Padrão &nbsp;&nbsp;&nbsp;</asp:ListItem>
                                                <asp:ListItem Value="1">Selecionar Modelo do Computador</asp:ListItem>
                                            </asp:RadioButtonList>
                                        </div>

                                        <div>
                                            <asp:Panel ID="pnlDocPadrao" runat="server" Visible="false">
                                                <h4>Exemplo de layout do documento padrão</h4>
                                                <img src="img/docPadrao.png" class="img-responsive centralizar" />
                                            </asp:Panel>
                                            <asp:Panel ID="pnlModeloNovo" runat="server" Visible="false">
                                                <div class="col-md-12 col-lg-12 col-sm-12 col-xs-12">
                                                    <h4>Insira o arquivo aqui</h4>
                                                    <asp:FileUpload ID="fuModeloTipoDoc" runat="server" accept=".docx" />
                                                </div>
                                                <div class="col-md-12 col-lg-12 col-sm-12 col-xs-12">
                                                    <h4>Ao inserir um novo documento, ele deve conter</h4>

                                                    <p>Ao inserir um novo documento contendo um layout diferente, deve conter as seguintes tags para ser inserido no sistema:</p>
                                                    <br />
                                                    <table border="1" class="table table-condensed table-responsive">
                                                        <tr>
                                                            <td>&lt;departamento&gt;</td>
                                                            <td>Para por o nome do departamento</td>
                                                        </tr>
                                                        <tr>
                                                            <td>&lt;numero&gt;</td>
                                                            <td>Para gerar o numero do documento (gerido pelo sistema)</td>
                                                        </tr>
                                                        <tr>
                                                            <td>&lt;ano&gt;</td>
                                                            <td>Para gerar o ano do documento (gerido pelo sistema)</td>
                                                        </tr>
                                                        <tr>
                                                            <td>&lt;tipo&gt;</td>
                                                            <td>Nome do tipo do documento (Ex.: C. I., Memorando ... )</td>
                                                        </tr>
                                                        <tr>
                                                            <td>&lt;texto&gt;</td>
                                                            <td>Para inserir o Texto do documento</td>
                                                        </tr>
                                                        <tr>
                                                            <td>&lt;paragrafo&gt;</td>
                                                            <td>Para inserir a primeira linha do documento</td>
                                                        </tr>
                                                        <tr>
                                                            <td>&lt;tratamento&gt;</td>
                                                            <td>Para por o Tratamento selecionado no documento</td>
                                                        </tr>
                                                        <tr>
                                                            <td>&lt;entidade&gt;</td>
                                                            <td>Para por a entidade a qual será enviado o documento</td>
                                                        </tr>
                                                        <tr>
                                                            <td>&lt;membro&gt;</td>
                                                            <td>Para por a membro a qual será enviado o documento</td>
                                                        </tr>
                                                        <tr>
                                                            <td>&lt;data&gt;</td>
                                                            <td>Para gerar o data de emissão do documento (gerido pelo sistema)</td>
                                                        </tr>
                                                        <tr>
                                                            <td>&lt;funcionario&gt;</td>
                                                            <td>Por funcionário que emitiu o documento (gerido pelo sistema)</td>
                                                        </tr>
                                                        <tr>
                                                            <td>&lt;cargo&gt;</td>
                                                            <td>Para por cargo do funcionário (gerido pelo sistema)</td>
                                                        </tr>
                                                    </table>

                                                    <p>O sistema aceita documentos no formato Word, ou seja, com extensões .docx</p>

                                                </div>


                                            </asp:Panel>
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
