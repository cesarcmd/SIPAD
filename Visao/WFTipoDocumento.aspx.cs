using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;
using Negocio.Model;
using Negocio.BO;

namespace Visao
{
    public partial class WFTipoDocumento : System.Web.UI.Page
    {
        IList<TipoDocumento> lista = new List<TipoDocumento>();
        TipoDocumento objTipoDoc = new TipoDocumento();
        TipoDocumentoBO objTipoDocBO = new TipoDocumentoBO();

        #region METODOS

        public void validarForm()
        {
            if (Session["Funcionario"] != null)
            {
                Funcionario objFunc = new FuncionarioBO().BuscarPorId(((Funcionario)Session["Funcionario"])._FuncionarioID);
                string alterar = objFunc._Perfil._Alterar;
                string alterarTiDoc = alterar[6].ToString();
                string excluir = objFunc._Perfil._Excluir;
                string excluirTiDoc = excluir[6].ToString();
                string incluir = objFunc._Perfil._Incluir;
                string incluirTiDoc = incluir[6].ToString();
                string pesquisar = objFunc._Perfil._Pesquisar;
                string pesquisarTiDoc = pesquisar[6].ToString();

                if (alterarTiDoc == "0")
                {
                    gdwTipoDocumento.Columns[3].Visible = false;
                    btnSalvar.Enabled = false;
                    btnSalvar.Visible = false;
                }
                else if (alterarTiDoc != "0")
                {
                    gdwTipoDocumento.Columns[3].Visible = true;
                    btnSalvar.Enabled = true;
                    btnSalvar.Visible = true;
                    carregarGrid();
                }

                if (excluirTiDoc == "0")
                {
                    gdwTipoDocumento.Columns[4].Visible = false;
                }
                else if (excluirTiDoc != "0")
                {
                    gdwTipoDocumento.Columns[4].Visible = true;
                    carregarGrid();
                }

                if (incluirTiDoc == "0")
                {
                    btnNovo.Enabled = false;
                    btnNovo.Visible = false;
                }
                else if (incluirTiDoc != "0")
                {
                    btnNovo.Enabled = true;
                    btnNovo.Visible = true;
                    btnSalvar.Enabled = true;
                    btnSalvar.Visible = true;
                }

                if (pesquisarTiDoc == "0")
                {
                    btnBuscar.Enabled = false;
                    btnBuscar.Visible = false;
                }
                else if (pesquisarTiDoc != "0")
                {
                    btnBuscar.Enabled = true;
                    btnBuscar.Visible = true;
                    carregarGrid();
                }
                if (alterarTiDoc == "0" && excluirTiDoc == "0")
                {
                    if (incluirTiDoc == "0" && pesquisarTiDoc == "0")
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

        private static void MessagePopupRedirect(String message, String redirect, Control crtl)
        {
            ScriptManager.RegisterStartupScript(crtl, crtl.GetType(), "information", "alert('" + message + "'); window.location.href='" + redirect + "' ", true);
        }

        private static void MessagePopup1(String message, Control cntrl)
        {
            ScriptManager.RegisterStartupScript(cntrl, cntrl.GetType(), "information", "alert('" + message + "');", true);
        }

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

        public string retirarCaracter(string texto)
        {
            string r = objVazio(texto);
            string test = r.Replace(".", "").Replace("-", "").Replace("/", "").Replace("(", "").Replace(")", "");

            return test;
        }

        public void limparForm()
        {
            try
            {
                lblMsg.Visible = false;
                lblID.Text = string.Empty;
                lblID.Visible = false;
                txtNomeDoc.Text = string.Empty;
                rblModelo.ClearSelection();
                pnlDocPadrao.Visible = false;
                pnlModeloNovo.Visible = false;
            }
            catch (Exception ex) { MessagePopup1(ex.Message, this); }
        }

        public void carregarGrid()
        {
            lista = objTipoDocBO.BuscarTodos();
            gdwTipoDocumento.DataSource = lista;
            gdwTipoDocumento.DataBind();
        }

        public void preencherForm(TipoDocumento objFuncionario)
        {
            lblID.Text = Convert.ToString(objTipoDoc._TipoDocumentoID);
            txtNomeDoc.Text = objTipoDoc._Nome;
            rblModelo.SelectedValue = objTipoDoc._Modelo;
            if (rblModelo.SelectedValue == "0")
            {
                pnlDocPadrao.Visible = true;
                pnlModeloNovo.Visible = false;
            }
            else if (rblModelo.SelectedValue == "1")
            {
                pnlModeloNovo.Visible = true;
                pnlDocPadrao.Visible = false;
            }
        }

        public void verificaCampo()
        {
            if (txtNomeDoc.Text == "")
            {
                string msg = "Digite o nome do tipo de documento!";
                lblMsg.Text = "<span class='" + "glyphicon glyphicon-warning-sign" + "'></span>  " + msg;
                lblMsg.CssClass = "alert-warning";
                lblMsg.Visible = true;
                throw new ArgumentException(msg);
            }
            if (rblModelo.SelectedValue == "")
            {
                string msg = "Selecione o tipo de documento!";
                lblMsg.Text = "<span class='" + "glyphicon glyphicon-warning-sign" + "'></span>  " + msg;
                lblMsg.CssClass = "alert-warning";
                lblMsg.Visible = true;
                throw new ArgumentException(msg);
            }
        }

        #endregion
        
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                validarForm();
            }
            catch (Exception ex) { MessagePopup1(ex.Message, this); }
        }

        protected void btnNovo_Click(object sender, EventArgs e)
        {
            try
            {
                limparForm();
                pnlModal.Visible = true;
            }
            catch (Exception ex) { MessagePopup1(ex.Message, this); }
        }

        protected void rblModelo_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (rblModelo.SelectedValue == "0")
                {
                    pnlDocPadrao.Visible = true;
                    pnlModeloNovo.Visible = false;
                }
                if (rblModelo.SelectedValue == "1")
                {
                    pnlModeloNovo.Visible = true;
                    pnlDocPadrao.Visible = false;
                }
            }
            catch (Exception ex) { MessagePopup1(ex.Message, this); }
        }

        protected void btnSalvar_Click(object sender, EventArgs e)
        {
            try
            {
                verificaCampo();
                objTipoDoc._Nome = txtNomeDoc.Text;
                objTipoDoc._TipoDocumentoID = Convert.ToInt32(objVazio(lblID.Text));
                if (rblModelo.SelectedValue != "0")
                {
                    HttpPostedFile file = Context.Request.Files[0];
                    string nome = txtNomeDoc.Text + Path.GetExtension(file.FileName);
                    if (Path.GetExtension(file.FileName) != ".docx")
                    {
                        throw new Exception("Formato do documento não valido!");
                    }
                    string caminho = Path.Combine(Server.MapPath("~/ModeloDoc/"));
                    file.SaveAs(caminho + nome);
                    objTipoDoc._Modelo = nome;
                }
                else if (rblModelo.SelectedValue == "0")
                {
                    objTipoDoc._Modelo = Convert.ToString(rblModelo.SelectedValue);
                }

                objTipoDocBO.Gravar(objTipoDoc);

                carregarGrid();
                MessagePopup1("Salvo com sucesso!", this);
                pnlModal.Visible = false;
                limparForm();
            }
            catch (Exception ex) { MessagePopup1(ex.Message, this); }
        }

        protected void btnBuscar_Click(object sender, EventArgs e)
        {
            try
            {
                objTipoDoc._Nome = txtBuscaNome.Text;

                lista = objTipoDocBO.Buscar(objTipoDoc);
                gdwTipoDocumento.DataSource = lista;
                gdwTipoDocumento.DataBind();

                limparForm();
                pnlModal.Visible = false;
            }
            catch (Exception ex) { MessagePopup1(ex.Message, this); }
        }

        protected void gdwTipoDocumento_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                #region DEIXAR COLUNAS INVISIVEL
                switch (e.Row.RowType)
                {
                    case DataControlRowType.Header:
                        e.Row.Cells[0].Visible = false;
                        e.Row.Cells[2].Visible = false;
                        break;
                    case DataControlRowType.DataRow:
                        e.Row.Cells[0].Visible = false;
                        e.Row.Cells[2].Visible = false;
                        break;
                    case DataControlRowType.Footer:
                        e.Row.Cells[0].Visible = false;
                        e.Row.Cells[2].Visible = false;
                        break;
                }
                #endregion
            }
            catch (Exception ex) { MessagePopup1(ex.Message, this); }
        }

        protected void gdwTipoDocumento_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                int index = Convert.ToInt32(e.CommandArgument);
                GridViewRow row = gdwTipoDocumento.Rows[index];

                objTipoDoc._TipoDocumentoID = Convert.ToInt32(row.Cells[0].Text);
                objTipoDoc = objTipoDocBO.BuscarPorId(objTipoDoc._TipoDocumentoID);

                if (e.CommandName == "Editar")
                {
                    preencherForm(objTipoDoc);

                    pnlModal.Visible = true;
                }
                if (e.CommandName == "Excluir")
                {
                    objTipoDocBO.Apagar(objTipoDoc);

                    if (objTipoDoc._Modelo != "0")
                    {
                        File.Delete(Path.Combine(Server.MapPath("~/ModeloDoc/" + objTipoDoc._Modelo)));
                    }

                    MessagePopup1("Excluido com Sucesso!", this);

                    carregarGrid();

                    limparForm();

                    pnlModal.Visible = false;
                }
            }
            catch (Exception ex) { MessagePopup1(ex.Message, this); }
        }
    }
}