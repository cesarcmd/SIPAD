using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Negocio.BO;
using Negocio.Model;
using System.Data;

namespace Visao
{
    public partial class WFBuscarDoc : System.Web.UI.Page
    {
        Documento objDocumento = new Documento();
        DocumentoBO objDocumentoBo = new DocumentoBO();
        IList<Documento> listaDoc = new List<Documento>();
        Membros objMembros = new Membros();
        MembrosBO objMembroBo = new MembrosBO();
        Entidade objEntidade = new Entidade();
        EntidadeBO objEntidadeBo = new EntidadeBO();
        IList<Entidade> listaEntidade = new List<Entidade>();
        ItemEntidadeDocumentos objItemEntidadeDoc;
        ItemEntidadeDocumentoBo objItemEntidadeDocBo = new ItemEntidadeDocumentoBo();
        ItemMembrosDocumentos objItemMembrosDoc;
        ItemMembrosDocumentosBo objItemMembrosDocBo = new ItemMembrosDocumentosBo();
        TipoDocumento objTipoDoc = new TipoDocumento();
        TipoDocumentoBO objTipoDocBo = new TipoDocumentoBO();

        #region METODOS
        public string objVazio(string texto)
        {
            if (texto == "")
            {
                texto = "0";
            }
            if (texto == null)
            {
                texto = "0";
            }
            return texto;
        }

        public void addGdwMembro()
        {
            objItemMembrosDoc = new ItemMembrosDocumentos(objDocumento);
            for (int i = 0; i < gdwMembros.Rows.Count; i++)
            {
                objMembros = new Membros();
                objMembros._MembrosID = Convert.ToInt32(gdwMembros.Rows[i].Cells[0].Text);
                objMembros._Nome = gdwMembros.Rows[i].Cells[1].Text;

                objItemMembrosDoc._ListaMembros.Add(objMembros);
            }
            if (objItemMembrosDoc._ListaMembros == null || objItemMembrosDoc._ListaMembros.Count == 0)
            {
                objMembros = new Membros();
                objMembros._MembrosID = Convert.ToInt32(ddlMembro.SelectedValue);
                objMembros._Nome = ddlMembro.SelectedItem.Text;

                objItemMembrosDoc._ListaMembros.Add(objMembros);
                gdwMembros.DataSource = objItemMembrosDoc._ListaMembros;
                gdwMembros.DataBind();
                gdwMembros.Visible = true;
            }
            else
            {
                for (int j = 0; j < gdwMembros.Rows.Count; j++)
                {
                    if (Convert.ToInt32(ddlMembro.SelectedValue) == objItemMembrosDoc._ListaMembros[j]._MembrosID)
                    {
                        throw new Exception("Membro já foi selecionado!");
                    }
                }
                objMembros = new Membros();
                objMembros._MembrosID = Convert.ToInt32(ddlMembro.SelectedValue);
                objMembros._Nome = ddlMembro.SelectedItem.Text;

                objItemMembrosDoc._ListaMembros.Add(objMembros);
                gdwMembros.DataSource = objItemMembrosDoc._ListaMembros;
                gdwMembros.DataBind();
                gdwMembros.Visible = true;
            }

        }

        public void addGdwEntidade()
        {
            objItemEntidadeDoc = new ItemEntidadeDocumentos(objDocumento);
            for (int i = 0; i < gdwEntidade.Rows.Count; i++)
            {
                objEntidade = new Entidade();
                objEntidade._EntidadeID = Convert.ToInt32(gdwEntidade.Rows[i].Cells[0].Text);
                objEntidade._Nome = gdwEntidade.Rows[i].Cells[1].Text;

                objItemEntidadeDoc._ListaEntidade.Add(objEntidade);
            }
            if (objItemEntidadeDoc._ListaEntidade == null || objItemEntidadeDoc._ListaEntidade.Count == 0)
            {
                objEntidade = new Entidade();
                objEntidade._EntidadeID = Convert.ToInt32(ddlEntidade.SelectedValue);
                objEntidade._Nome = ddlEntidade.SelectedItem.Text;

                objItemEntidadeDoc._ListaEntidade.Add(objEntidade);
                gdwEntidade.DataSource = objItemEntidadeDoc._ListaEntidade;
                gdwEntidade.DataBind();
                gdwEntidade.Visible = true;
            }
            else
            {
                for (int j = 0; j < gdwEntidade.Rows.Count; j++)
                {
                    if (Convert.ToInt32(ddlEntidade.SelectedValue) == objItemEntidadeDoc._ListaEntidade[j]._EntidadeID)
                    {
                        throw new Exception("Entidade já foi selecionado");
                    }
                }
                objEntidade = new Entidade();
                objEntidade._EntidadeID = Convert.ToInt32(ddlEntidade.SelectedValue);
                objEntidade._Nome = ddlEntidade.SelectedItem.Text;
                objItemEntidadeDoc._ListaEntidade.Add(objEntidade);
                gdwEntidade.DataSource = objItemEntidadeDoc._ListaEntidade;
                gdwEntidade.DataBind();
                gdwEntidade.Visible = true;
            }

        }

        private static void MessagePopup1(String message, Control cntrl)
        {
            ScriptManager.RegisterStartupScript(cntrl, cntrl.GetType(), "information", "alert('" + message + "');", true);
        }

        private static void MessagePopupRedirect(String message, String redirect, Control crtl)
        {
            ScriptManager.RegisterStartupScript(crtl, crtl.GetType(), "information", "alert('" + message + "'); window.location.href='" + redirect + "' ", true);
        }

        public string retirarCaracter(string texto)
        {
            string r = objVazio(texto);
            string test = r.Replace(".", "").Replace("-", "").Replace("/", "").Replace("(", "").Replace(")", "");

            return test;
        }

        public void carregarGrid()
        {
            try
            {
                listaDoc = objDocumentoBo.BuscarTodosDecrecente();

                gdwBuscaDoc.DataSource = listaDoc;
                gdwBuscaDoc.DataBind();
            }
            catch (Exception ex) { MessagePopup1(ex.Message, this); }
        }

        public void campoDigitalizar()
        {
            try
            {
                foreach (string s in Request.Files)
                {
                    HttpPostedFile file = Request.Files[s];

                    if (file != null)
                    {
                        string fileExtension = "";

                        if (!string.IsNullOrEmpty(file.FileName))
                        {
                            fileExtension = Path.GetExtension(file.FileName);
                        }

                        // IMPORTANTE! Certifique-se de validar conteúdos carregados de arquivo, tamanho, etc, para evitar que os scripts que estão sendo carregados no seu diretório web app
                        string savedFileName = Path.Combine(Guid.NewGuid() + fileExtension);
                        file.SaveAs(Server.MapPath("~/Temp/") + savedFileName);
                        string arquivo = savedFileName;
                        string extencao = fileExtension;
                        Session["arquivo"] = (string)Session["arquivo"] + "," + arquivo;
                    }//fim-if
                }//fim-foreach
            }
            catch (Exception ex) { MessagePopup1(ex.Message, this); }
        }

        public void carregarDropEntidade()
        {
            try
            {
                if (!IsPostBack)
                {
                    ddlEntidade.DataTextField = "_Nome";
                    ddlEntidade.DataValueField = "_EntidadeID";

                    IList<Entidade> listaEntidade2 = new List<Entidade>();

                    listaEntidade = objEntidadeBo.BuscarTodos();
                    if (listaEntidade != null)
                    {
                        for (int i = 0; i <= listaEntidade.Count; i++)
                        {
                            if (i == 0)
                            {
                                objEntidade._Nome = "Selecionar...";
                                objEntidade._EntidadeID = 0;
                                listaEntidade2.Add(objEntidade);
                            }
                            else
                            {
                                listaEntidade2.Insert(i, listaEntidade[i - 1]);
                            }
                        }
                    }
                    else
                    {
                        objEntidade._Nome = "Selecionar...";
                        objEntidade._EntidadeID = 0;
                        listaEntidade2.Add(objEntidade);
                    }
                    ddlEntidade.DataSource = listaEntidade2;
                    ddlEntidade.DataBind();
                }
            }
            catch (Exception ex) { MessagePopup1(ex.Message, this); }
        }

        public void carregarDropMembros()
        {
            try
            {
                if (!IsPostBack)
                {
                    ddlMembro.DataTextField = "_Nome";
                    ddlMembro.DataValueField = "_MembrosID";
                    IList<Membros> listaMembros = new List<Membros>();
                    IList<Membros> listaMembros2 = new List<Membros>();

                    listaMembros = objMembroBo.BuscarTodos();
                    if (listaMembros != null)
                    {
                        for (int i = 0; i <= listaMembros.Count; i++)
                        {
                            if (i == 0)
                            {
                                objMembros._Nome = "Selecionar...";
                                objMembros._MembrosID = 0;
                                listaMembros2.Add(objMembros);
                            }
                            else
                            {
                                listaMembros2.Insert(i, listaMembros[i - 1]);
                            }

                        }
                    }
                    else
                    {
                        objMembros._Nome = "Selecionar...";
                        objMembros._MembrosID = 0;
                        listaMembros2.Add(objMembros);
                    }
                    ddlMembro.DataSource = listaMembros2;
                    ddlMembro.DataBind();
                }
            }
            catch (Exception ex) { MessagePopup1(ex.Message, this); }
        }

        public void carregarDropTipoDoc()
        {
            try
            {
                if (!IsPostBack)
                {
                    ddlTipo.DataTextField = "_Nome";
                    ddlTipo.DataValueField = "_TipoDocumentoID";
                    IList<TipoDocumento> listaTpDoc = new List<TipoDocumento>();
                    IList<TipoDocumento> listaTpDoc2 = new List<TipoDocumento>();

                    listaTpDoc = objTipoDocBo.BuscarTodos();
                    if (listaTpDoc != null)
                    {
                        for (int i = 0; i <= listaTpDoc.Count; i++)
                        {
                            if (i == 0)
                            {
                                objTipoDoc._Nome = "Selecionar...";
                                objTipoDoc._TipoDocumentoID = 0;
                                listaTpDoc2.Add(objTipoDoc);
                            }
                            else
                            {
                                listaTpDoc2.Insert(i, listaTpDoc[i - 1]);
                            }
                        }
                    }
                    else
                    {
                        objTipoDoc._Nome = "Selecionar...";
                        objTipoDoc._TipoDocumentoID = 0;
                        listaTpDoc2.Add(objTipoDoc);
                    }

                    ddlTipo.DataSource = listaTpDoc2;
                    ddlTipo.DataBind();
                }
            }
            catch (Exception ex) { MessagePopup1(ex.Message, this); }
        }

        public void limparForm()
        {
            try
            {
                pnlModal.Visible = true;
                lblDocumentoID.Text = string.Empty;
                lblItemEntidadeID.Text = string.Empty;
                lblItemMembroID.Text = string.Empty;
                lblAno.Text = string.Empty;
                lblAno.Visible = false;
                lblNumero.Text = string.Empty;
                lblNumero.Visible = false;
                txtAnoDoc.Enabled = true;
                txtAnoDoc.Text = string.Empty;
                txtNumDoc.Enabled = true;
                txtNumDoc.Text = string.Empty;
                txtTexto.Text = string.Empty;
                txtParagrafo.Text = string.Empty;
                txtNumero.Text = string.Empty;
                ddlTratamento.ClearSelection();
                ddlTipo.ClearSelection();
                ddlMembro.ClearSelection();
                ddlEntidade.ClearSelection();
                ckbEntidade.Checked = false;
                ckbMembro.Checked = false;
                Session.Remove("entidade");
                Session.Remove("membros");
                Session.Remove("Documentos");
                pnlEntidade.Visible = false;
                pnlMembro.Visible = false;
                gdwEntidade.DataSource = null;
                gdwEntidade.DataBind();
                gdwMembros.DataSource = null;
                gdwMembros.DataBind();
                pnlArquivoDigitalizacoes.Visible = false;
                pnlDigitalizar.Visible = false;
                pnlDropzone.Visible = false;
                gdwDigitalizacao.DataSource = null;
                gdwDigitalizacao.DataBind();
                pnlArquivoDigitalizacoes.Visible = false;
                rlbDoc.ClearSelection();
                lblMsg.Visible = false;
            }
            catch (Exception ex) { MessagePopup1(ex.Message, this); }
        }

        public void validarForm()
        {
            if (Session["Funcionario"] != null)
            {
                Funcionario objFunc = new FuncionarioBO().BuscarPorId(((Funcionario)Session["Funcionario"])._FuncionarioID);
                string alterar = objFunc._Perfil._Alterar;
                string alterarDoc = alterar[1].ToString();
                string excluir = objFunc._Perfil._Excluir;
                string excluirDoc = excluir[1].ToString();
                string incluir = objFunc._Perfil._Incluir;
                string incluirDoc = incluir[1].ToString();
                string pesquisar = objFunc._Perfil._Pesquisar;
                string pesquisarDoc = pesquisar[1].ToString();

                if (alterarDoc == "0")
                {
                    gdwBuscaDoc.Columns[10].Visible = false;
                    btnSalvar.Enabled = false;
                    btnSalvar.Visible = false;
                }
                else if (alterarDoc != "0")
                {
                    gdwBuscaDoc.Columns[10].Visible = true;
                    btnSalvar.Enabled = true;
                    btnSalvar.Visible = true;
                    carregarGrid();
                }

                if (excluirDoc == "0")
                {
                    gdwBuscaDoc.Columns[11].Visible = false;
                }
                else if (excluirDoc != "0")
                {
                    gdwBuscaDoc.Columns[11].Visible = true;
                    carregarGrid();
                }

                if (incluirDoc == "0")
                {
                    btnNovo.Enabled = false;
                    btnNovo.Visible = false;
                }
                else if (incluirDoc != "0")
                {
                    btnNovo.Enabled = true;
                    btnNovo.Visible = true;
                    btnSalvar.Enabled = true;
                    btnSalvar.Visible = true;
                }

                if (pesquisarDoc == "0")
                {
                    btnBuscar.Enabled = false;
                    btnBuscar.Visible = false;
                }
                else if (pesquisarDoc != "0")
                {
                    btnBuscar.Enabled = true;
                    btnBuscar.Visible = true;
                    carregarGrid();
                }
                if (alterarDoc == "0" && excluirDoc == "0")
                {
                    if (incluirDoc == "0" && pesquisarDoc == "0")
                    {
                        MessagePopupRedirect("Acesso não altorizado!", "WFLogin.aspx", this);
                    }
                }
            }
            else if (Session["Funcionario"] == null)
            {
                MessagePopupRedirect("Acesso não altorizado!", "WFLogin.aspx", this);
            }
        }

        public void verificarCampos()
        {
            if (rlbDoc.SelectedValue == "1")
            {
                if (txtAnoDoc.Text == "")
                {
                    string msg = "Digite o ano do documento recebido!";
                    lblMsg.Text = "<span class='" + "glyphicon glyphicon-warning-sign" + "'></span>  " + msg;
                    lblMsg.CssClass = "alert-warning";
                    lblMsg.Visible = true;
                    throw new ArgumentException(msg);
                }
                if (txtNumDoc.Text == "")
                {
                    string msg = "Digite o numero do documento recebido!";
                    lblMsg.Text = "<span class='" + "glyphicon glyphicon-warning-sign" + "'></span>  " + msg;
                    lblMsg.CssClass = "alert-warning";
                    lblMsg.Visible = true;
                    throw new ArgumentException(msg);
                }
            }
            if (rlbDoc.SelectedValue == "" || rlbDoc.SelectedValue == null)
            {
                string msg = "Selecione o documento enviado ou recebido!";
                lblMsg.Text = "<span class='" + "glyphicon glyphicon-warning-sign" + "'></span>  " + msg;
                lblMsg.CssClass = "alert-warning";
                lblMsg.Visible = true;
                throw new ArgumentException(msg);
            }
            if (ddlTratamento.SelectedValue == "0")
            {
                string msg = "Selecione o tratamento!";
                lblMsg.Text = "<span class='" + "glyphicon glyphicon-warning-sign" + "'></span>  " + msg;
                lblMsg.CssClass = "alert-warning";
                lblMsg.Visible = true;
                throw new ArgumentException(msg);
            }
            if (ckbEntidade.Checked == false && ckbMembro.Checked == false)
            {
                string msg = "Selecione uma entidade ou um Membro!";
                lblMsg.Text = "<span class='" + "glyphicon glyphicon-warning-sign" + "'></span>  " + msg;
                lblMsg.CssClass = "alert-warning";
                lblMsg.Visible = true;
                throw new ArgumentException(msg);
            }
            if (ddlTipo.SelectedValue == "0")
            {
                string msg = "Selecione o tipo do documento!";
                lblMsg.Text = "<span class='" + "glyphicon glyphicon-warning-sign" + "'></span>  " + msg;
                lblMsg.CssClass = "alert-warning";
                lblMsg.Visible = true;
                throw new ArgumentException(msg);
            }
            if (txtTexto.Text == "")
            {
                string msg = "Digite o texto no campo Texto!";
                lblMsg.Text = "<span class='" + "glyphicon glyphicon-warning-sign" + "'></span>  " + msg;
                lblMsg.CssClass = "alert-warning";
                lblMsg.Visible = true;
                throw new ArgumentException(msg);
            }
            if (txtParagrafo.Text == "")
            {
                string msg = "Digite a primeira linha no campo Paragrafo!";
                lblMsg.Text = "<span class='" + "glyphicon glyphicon-warning-sign" + "'></span>  " + msg;
                lblMsg.CssClass = "alert-warning";
                lblMsg.Visible = true;
                throw new ArgumentException(msg);
            }
        }

        public string moverArquivoDigitalizado(string caminhoAnt, int id, int i, string extencao)
        {
            string nomeArquivo = id + "." + Convert.ToString(i) + "." + extencao;
            string caminhoFinal = Path.Combine(Server.MapPath("~/Digitalizacao/") + nomeArquivo);
            File.Move(Path.Combine(Server.MapPath("~/Temp/") + caminhoAnt), caminhoFinal);
            return nomeArquivo;
        }

        public void preencherForm(Documento objDoc)
        {
            IList<ItemEntidadeDocumentos> listaItemEntidadeDoc = new List<ItemEntidadeDocumentos>();
            objItemEntidadeDoc = new ItemEntidadeDocumentos(objDocumento);
            objItemEntidadeDoc._Documento._DocumentoID = objDocumento._DocumentoID;
            listaItemEntidadeDoc = objItemEntidadeDocBo.Buscar(objItemEntidadeDoc);

            if (listaItemEntidadeDoc != null)
            {
                gdwEntidade.DataSource = listaItemEntidadeDoc;
                for (int i = 0; i < listaItemEntidadeDoc.Count; i++)
                {
                    lblItemEntidadeID.Text = lblItemEntidadeID.Text + "," + Convert.ToString(listaItemEntidadeDoc[i]._ItemEntidadeDocumentosID);
                    ddlEntidade.SelectedValue = Convert.ToString(listaItemEntidadeDoc[i]._Entidade._EntidadeID);
                    addGdwEntidade();
                }
                ckbEntidade.Checked = true;
                pnlEntidade.Visible = true;
            }

            IList<ItemMembrosDocumentos> listaItemMembrosDoc = new List<ItemMembrosDocumentos>();
            objItemMembrosDoc = new ItemMembrosDocumentos(objDocumento);
            objItemMembrosDoc._Documento._DocumentoID = objDocumento._DocumentoID;
            listaItemMembrosDoc = objItemMembrosDocBo.Buscar(objItemMembrosDoc);

            if (listaItemMembrosDoc != null)
            {
                gdwMembros.DataSource = listaItemMembrosDoc;
                for (int i = 0; i < listaItemMembrosDoc.Count; i++)
                {
                    lblItemMembroID.Text = lblItemMembroID.Text + "," + Convert.ToString(listaItemMembrosDoc[i]._ItemMembrosDocumentosID);
                    ddlMembro.SelectedValue = Convert.ToString(listaItemMembrosDoc[i]._Membros._MembrosID);
                    addGdwMembro();
                }
                ckbMembro.Checked = true;
                pnlMembro.Visible = true;
            }

            lblDocumentoID.Text = Convert.ToString(objDocumento._DocumentoID);
            lblAno.Text = Convert.ToString(objDocumento._AnoDocumento);
            lblAno.Visible = true;
            txtTexto.Text = objDocumento._Texto;
            txtParagrafo.Text = objDocumento._Paragrafo;
            lblNumero.Text = Convert.ToString(objDocumento._NumeroDocumento);
            lblNumero.Visible = true;
            ddlTipo.SelectedValue = Convert.ToString(objDocumento._TipoDocumento._TipoDocumentoID);
            ddlTratamento.SelectedValue = objDocumento._Tratamento;
            if (objDocumento._Digitalizacao != "0")
            {
                rlbDoc.SelectedValue = "1";
                pnlDropzone.Visible = false;
                pnlDigitalizar.Visible = true;
                pnlArquivoDigitalizacoes.Visible = true;
                gdwDigitalizacao.Visible = true;
                txtAnoDoc.Enabled = false;
                txtAnoDoc.Text = Convert.ToString(objDocumento._AnoDocumento);
                txtNumDoc.Enabled = false;
                txtNumDoc.Text = objDocumento._NumeroDocumento;
                lblNumero.Visible = false;
                lblAno.Visible = false;
                IList<Documento> listaDig = new List<Documento>();
                string[] Digitalizacao = objDocumento._Digitalizacao.Split(',');
                for (int i = 0; i < Digitalizacao.Count(); i++)
                {
                    if (Digitalizacao[i] != "")
                    {
                        objDocumento = new Documento();
                        objDocumento._Digitalizacao = Digitalizacao[i];
                        listaDig.Add(objDocumento);
                    }
                }
                gdwDigitalizacao.DataSource = listaDig;
                gdwDigitalizacao.DataBind();
            }
            else
            {
                rlbDoc.SelectedValue = "0";
                gdwDigitalizacao.DataSource = null;
                gdwDigitalizacao.DataBind();
                pnlDropzone.Visible = false;
                pnlDigitalizar.Visible = false;
                pnlArquivoDigitalizacoes.Visible = false;
                gdwDigitalizacao.Visible = false;
            }
        }

        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                campoDigitalizar();
                carregarDropEntidade();
                carregarDropMembros();
                carregarDropTipoDoc();
                validarForm();
            }
            catch (Exception ex) { MessagePopup1(ex.Message, this); }
        }

        protected void btnBuscar_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtAno.Text != "" && txtNumero.Text != "")
                {
                    objDocumento._AnoDocumento = Convert.ToInt32(txtAno.Text);
                    objDocumento._NumeroDocumento = txtNumero.Text;
                }
                else
                {
                    if (txtAno.Text == "")
                    {
                        objDocumento._AnoDocumento = Convert.ToInt32(null);
                        objDocumento._NumeroDocumento = txtNumero.Text;
                    }
                    else if (txtNumero.Text == "")
                    {
                        objDocumento._AnoDocumento = Convert.ToInt32(txtAno.Text);
                        objDocumento._NumeroDocumento = string.Empty;
                    }
                }

                listaDoc = objDocumentoBo.Buscar(objDocumento);

                gdwBuscaDoc.DataSource = listaDoc;
                gdwBuscaDoc.DataBind();
                limparForm();
                pnlModal.Visible = false;
            }
            catch (Exception ex) { MessagePopup1(ex.Message, this); }
        }

        protected void btnSalvar_Click(object sender, EventArgs e)
        {
            try
            {
                verificarCampos();
                objDocumento._AnoDocumento = Convert.ToInt32(objVazio(lblAno.Text));
                objDocumento._NumeroDocumento = objVazio(lblNumero.Text);
                objDocumento._DocumentoID = Convert.ToInt32(objVazio(lblDocumentoID.Text));
                objDocumento._Texto = txtTexto.Text;
                objDocumento._Paragrafo = txtParagrafo.Text;
                objDocumento._TipoDocumento._TipoDocumentoID = Convert.ToInt32(ddlTipo.SelectedValue);
                objDocumento._Tratamento = ddlTratamento.SelectedValue;
                objDocumento._Digitalizacao = (string)Session["arquivo"];
                objDocumento._Departamento._DepartamentoID = ((Funcionario)Session["Funcionario"])._Departamento._DepartamentoID;

                if (objDocumento._Digitalizacao == "" || objDocumento._Digitalizacao == null)
                {
                    objDocumento._Digitalizacao = "0";
                }

                objDocumentoBo.Gravar(objDocumento);

                objDocumento = objDocumentoBo.BuscarUltimoRegistro();

                string[] caminhoAntigo = objDocumento._Digitalizacao.Split(',');
                if (caminhoAntigo[0] != "0")
                {
                    objDocumento._NumeroDocumento = txtNumDoc.Text;
                    objDocumento._AnoDocumento = Convert.ToInt32(txtAnoDoc.Text);
                    Session.Remove("arquivo");
                    for (int i = 0; i < caminhoAntigo.Count(); i++)
                    {
                        string[] extencao = caminhoAntigo[i].Split('.');
                        if (caminhoAntigo[i] != "")
                        {
                            string digitalizacao = moverArquivoDigitalizado(caminhoAntigo[i], objDocumento._DocumentoID, i, extencao[1]);
                            Session["arquivo"] = (string)Session["arquivo"] + "," + digitalizacao;
                        }
                    }
                    objDocumento._Digitalizacao = (string)Session["arquivo"];

                    objDocumentoBo.Gravar(objDocumento);
                }

                objItemEntidadeDoc = new ItemEntidadeDocumentos(objDocumento);

                if (objItemEntidadeDoc._ListaEntidade != null || gdwEntidade.Rows.Count != 0)
                {
                    for (int j = 0; j < gdwEntidade.Rows.Count; j++)
                    {
                        if (lblItemEntidadeID.Text != "")
                        {
                            string[] idItemEntidade = lblItemEntidadeID.Text.Split(',');
                            if (j < idItemEntidade.Count() - 1)
                            {
                                objItemEntidadeDoc._ItemEntidadeDocumentosID = Convert.ToInt32(idItemEntidade[j + 1]);
                            }
                            else
                            {
                                objItemEntidadeDoc._ItemEntidadeDocumentosID = 0;
                            }
                        }
                        objItemEntidadeDoc._Documento._DocumentoID = objDocumento._DocumentoID;
                        objItemEntidadeDoc._Entidade._EntidadeID = Convert.ToInt32(gdwEntidade.Rows[j].Cells[0].Text);

                        objItemEntidadeDocBo.Gravar(objItemEntidadeDoc);

                    }
                }

                objItemMembrosDoc = new ItemMembrosDocumentos(objDocumento);

                if (objItemMembrosDoc._ListaMembros.Count != 0 || gdwMembros.Rows.Count != 0)
                {
                    for (int h = 0; h < gdwMembros.Rows.Count; h++)
                    {
                        string[] idItemMembro = lblItemMembroID.Text.Split(',');
                        if (h < idItemMembro.Count() - 1)
                        {
                            objItemMembrosDoc._ItemMembrosDocumentosID = Convert.ToInt32(idItemMembro[h + 1]);
                        }
                        else
                        {
                            objItemMembrosDoc._ItemMembrosDocumentosID = 0;
                        }
                        objItemMembrosDoc._Documento._DocumentoID = objDocumento._DocumentoID;
                        objItemMembrosDoc._Membros._MembrosID = Convert.ToInt32(gdwMembros.Rows[h].Cells[0].Text);

                        objItemMembrosDocBo.Gravar(objItemMembrosDoc);
                    }
                }

                carregarGrid();
                MessagePopup1("Salvo com Sucesso!", this);

                //para imprimir documento
                Session["Documentos"] = objDocumento;
                limparForm();
                pnlModal.Visible = false;
                //objDocumento = ((Documento)Session["Documentos"]);
            }
            catch (Exception ex) { MessagePopup1(ex.Message, this); }

        }

        protected void ckbMembro_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (ckbMembro.Checked == true)
                {
                    pnlMembro.Visible = true;
                }
                else
                {
                    pnlMembro.Visible = false;
                }
            }
            catch (Exception ex) { MessagePopup1(ex.Message, this); }
        }

        protected void ckbEntidade_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (ckbEntidade.Checked == true)
                {
                    pnlEntidade.Visible = true;
                }
                else
                {
                    pnlEntidade.Visible = false;
                }
            }
            catch (Exception ex) { MessagePopup1(ex.Message, this); }
        }

        protected void rlbDoc_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (rlbDoc.SelectedValue == "0")
                {
                    pnlDigitalizar.Visible = false;
                }

                if (rlbDoc.SelectedValue == "1")
                {
                    pnlDigitalizar.Visible = true;
                    pnlDropzone.Visible = true;
                    pnlArquivoDigitalizacoes.Visible = false;
                }
            }
            catch (Exception ex) { MessagePopup1(ex.Message, this); }
        }

        protected void btnNovo_Click(object sender, EventArgs e)
        {
            try
            {
                limparForm();
            }
            catch (Exception ex) { MessagePopup1(ex.Message, this); }
        }

        protected void btnAddGdwMembros_Click(object sender, EventArgs e)
        {
            try
            {
                if (ckbMembro.Checked == true)
                {
                    if (ddlMembro.SelectedValue == "0")
                    {
                        throw new ArgumentException("Selecione um membro!");
                    }
                    else
                    {
                        addGdwMembro();
                    }
                }
            }
            catch (Exception ex) { MessagePopup1(ex.Message, this); }
        }

        protected void btnAddGdwEntidade_Click(object sender, EventArgs e)
        {
            try
            {
                if (ckbEntidade.Checked == true)
                {
                    if (ddlEntidade.SelectedValue == "0")
                    {
                        throw new ArgumentException("Selecione uma entidade!");
                    }
                    else
                    {
                        addGdwEntidade();
                    }
                }
            }
            catch (Exception ex) { MessagePopup1(ex.Message, this); }
        }

        protected void gdwBuscaDoc_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                #region DEIXAR COLUNAS INVISIVEL
                switch (e.Row.RowType)
                {
                    case DataControlRowType.Header:
                        e.Row.Cells[2].Visible = false;
                        e.Row.Cells[4].Visible = false;
                        e.Row.Cells[5].Visible = false;
                        e.Row.Cells[7].Visible = false;
                        e.Row.Cells[8].Visible = false;
                        e.Row.Cells[9].Visible = false;
                        break;
                    case DataControlRowType.DataRow:
                        e.Row.Cells[2].Visible = false;
                        e.Row.Cells[4].Visible = false;
                        e.Row.Cells[5].Visible = false;
                        e.Row.Cells[7].Visible = false;
                        e.Row.Cells[8].Visible = false;
                        e.Row.Cells[9].Visible = false;
                        break;
                    case DataControlRowType.Footer:
                        e.Row.Cells[2].Visible = false;
                        e.Row.Cells[4].Visible = false;
                        e.Row.Cells[5].Visible = false;
                        e.Row.Cells[7].Visible = false;
                        e.Row.Cells[8].Visible = false;
                        e.Row.Cells[9].Visible = false;
                        break;
                }
                #endregion
            }
            catch (Exception ex) { MessagePopup1(ex.Message, this); }
        }

        protected void gdwMembros_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                #region DEIXAR COLUNAS INVISIVEL
                switch (e.Row.RowType)
                {
                    case DataControlRowType.Header:
                        e.Row.Cells[0].Visible = false;
                        break;
                    case DataControlRowType.DataRow:
                        e.Row.Cells[0].Visible = false;
                        break;
                    case DataControlRowType.Footer:
                        e.Row.Cells[0].Visible = false;
                        break;
                }
                #endregion
            }
            catch (Exception ex) { MessagePopup1(ex.Message, this); }
        }

        protected void gdwEntidade_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                #region DEIXAR COLUNAS INVISIVEL
                switch (e.Row.RowType)
                {
                    case DataControlRowType.Header:
                        e.Row.Cells[0].Visible = false;
                        break;
                    case DataControlRowType.DataRow:
                        e.Row.Cells[0].Visible = false;
                        break;
                    case DataControlRowType.Footer:
                        e.Row.Cells[0].Visible = false;
                        break;
                }
                #endregion
            }
            catch (Exception ex) { MessagePopup1(ex.Message, this); }
        }

        protected void gdwBuscaDoc_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                int index = Convert.ToInt32(e.CommandArgument);
                GridViewRow row = gdwBuscaDoc.Rows[index];

                objDocumento = objDocumentoBo.BuscarPorId(Convert.ToInt32(row.Cells[5].Text));

                if (e.CommandName == "Editar")
                {
                    limparForm();

                    preencherForm(objDocumento);

                    pnlModal.Visible = true;
                }
                if (e.CommandName == "Excluir")
                {
                    pnlModal.Visible = false;

                    objItemEntidadeDocBo.Apagar(objDocumento);

                    objItemMembrosDocBo.Apagar(objDocumento);

                    objDocumentoBo.Apagar(objDocumento);

                    limparForm();
                    carregarGrid();
                    MessagePopup1("Excluido com Sucesso!", this);
                    pnlModal.Visible = false;
                }
                if (e.CommandName == "Imprimir")
                {
                    Session["Documentos"] = objDocumento;

                    Response.Write("<script>window.open('WFRelDoc.aspx')</script>");

                    pnlModal.Visible = false;
                }
            }
            catch (Exception ex) { MessagePopup1(ex.Message, this); }
        }

        protected void gdwEntidade_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                objItemEntidadeDoc = new ItemEntidadeDocumentos(objDocumento);
                for (int i = 0; i < gdwEntidade.Rows.Count; i++)
                {
                    objEntidade = new Entidade();
                    objEntidade._EntidadeID = Convert.ToInt32(gdwEntidade.Rows[i].Cells[0].Text);
                    objEntidade._Nome = gdwEntidade.Rows[i].Cells[1].Text;

                    objItemEntidadeDoc._ListaEntidade.Add(objEntidade);
                }
                if (objItemEntidadeDoc._ListaEntidade != null || objItemEntidadeDoc._ListaEntidade.Count != 0)
                {
                    if (objItemEntidadeDoc._ListaEntidade.Count == 1)
                    {
                        objItemEntidadeDoc._ListaEntidade.Clear();
                        gdwEntidade.DataSource = objItemEntidadeDoc._ListaEntidade;
                        gdwEntidade.DataBind();
                        gdwEntidade.Visible = false;
                    }
                    else
                    {
                        objEntidade._EntidadeID = Convert.ToInt32(gdwEntidade.SelectedRow.Cells[0].Text);
                        objEntidade._Nome = gdwEntidade.SelectedRow.Cells[1].Text;
                        objItemEntidadeDoc._ListaEntidade.Remove(objEntidade);
                        gdwEntidade.DataSource = objItemEntidadeDoc._ListaEntidade;
                        gdwEntidade.DataBind();
                        gdwEntidade.Visible = true;
                    }
                }
                else
                {
                    objItemEntidadeDoc._ListaEntidade.Clear();
                    gdwEntidade.DataSource = objItemEntidadeDoc._ListaEntidade;
                    gdwEntidade.DataBind();
                    gdwEntidade.Visible = false;
                }
            }
            catch (Exception ex) { MessagePopup1(ex.Message, this); }
        }

        protected void gdwMembros_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                objItemMembrosDoc = new ItemMembrosDocumentos(objDocumento);
                for (int i = 0; i < gdwMembros.Rows.Count; i++)
                {
                    objMembros = new Membros();
                    objMembros._MembrosID = Convert.ToInt32(gdwMembros.Rows[i].Cells[0].Text);
                    objMembros._Nome = gdwMembros.Rows[i].Cells[1].Text;

                    objItemMembrosDoc._ListaMembros.Add(objMembros);
                }
                if (objItemMembrosDoc._ListaMembros != null || objItemMembrosDoc._ListaMembros.Count != 0)
                {
                    if (objItemMembrosDoc._ListaMembros.Count == 1)
                    {
                        objItemMembrosDoc._ListaMembros.Clear();
                        gdwMembros.DataSource = objItemMembrosDoc._ListaMembros;
                        gdwMembros.DataBind();
                        gdwMembros.Visible = false;
                    }
                    else
                    {
                        objMembros._MembrosID = Convert.ToInt32(gdwMembros.SelectedRow.Cells[0].Text);
                        objMembros._Nome = gdwMembros.SelectedRow.Cells[1].Text;
                        objItemMembrosDoc._ListaMembros.Remove(objMembros);
                        gdwMembros.DataSource = objItemMembrosDoc._ListaMembros;
                        gdwMembros.DataBind();
                        gdwMembros.Visible = false;
                    }
                }
                else
                {
                    objItemMembrosDoc._ListaMembros.Clear();
                    gdwMembros.DataSource = objItemMembrosDoc._ListaMembros;
                    gdwMembros.DataBind();
                    gdwMembros.Visible = false;
                }
            }
            catch (Exception ex) { MessagePopup1(ex.Message, this); }
        }
    }
}