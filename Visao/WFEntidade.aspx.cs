using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Negocio.Model;
using Negocio.BO;

namespace Visao.pages
{
    public partial class WFBuscaEntidade : System.Web.UI.Page
    {
        EntidadeBO objEntidadeBo = new EntidadeBO();
        IList<Entidade> lista = new List<Entidade>();
        Entidade objEntidade = new Entidade();

        #region MÉTODOS

        private static void MessagePopupRedirect(String message, String redirect, Control crtl)
        {
            ScriptManager.RegisterStartupScript(crtl, crtl.GetType(), "information", "alert('" + message + "'); window.location.href='" + redirect + "' ", true);
        }

        private static void MessagePopup1(String message, Control cntrl)
        {
            ScriptManager.RegisterStartupScript(cntrl, cntrl.GetType(), "information", "alert('" + message + "');", true);
        }

        public void limparForm()
        {
            lblMsg.Visible = false;
            lblID.Text = string.Empty;
            lblID.Visible = false;
            txtBairro.Text = string.Empty;
            txtCep.Text = string.Empty;
            txtCidade.Text = string.Empty;
            txtCnpj.Text = string.Empty;
            txtContato.Text = string.Empty;
            txtNome.Text = string.Empty;
            txtNumero.Text = string.Empty;
            txtRua.Text = string.Empty;
            txtTelefone.Text = string.Empty;
        }

        public string objVazio(string texto)
        {
            if (texto == "" || texto == null)
            {
                texto = "0";
            }

            return texto;
        }

        public decimal retirarCaracter(string texto)
        {
            string r = objVazio(texto);
            string text = r.Replace(".", "").Replace("-", "").Replace("/", "").Replace("(", "").Replace(")", "").Replace(" ", "");
            decimal final = Convert.ToDecimal(text);
            return final;
        }

        public void carregarGrid()
        {
            Entidade objEntidade = new Entidade();
            objEntidade._Nome = "";

            lista = objEntidadeBo.Buscar(objEntidade);
            gdwBuscaEntidade.DataSource = lista;
            gdwBuscaEntidade.DataBind();
        }

        public void validarForm()
        {
            if (Session["Funcionario"] != null)
            {
                Funcionario objFunc = new FuncionarioBO().BuscarPorId(((Funcionario)Session["Funcionario"])._FuncionarioID);
                string alterar = objFunc._Perfil._Alterar;
                string alterarEnt = alterar[2].ToString();
                string excluir = objFunc._Perfil._Excluir;
                string excluirEnt = excluir[2].ToString();
                string incluir = objFunc._Perfil._Incluir;
                string incluirEnt = incluir[2].ToString();
                string pesquisar = objFunc._Perfil._Pesquisar;
                string pesquisarEnt = pesquisar[2].ToString();

                if (alterarEnt == "0")
                {
                    gdwBuscaEntidade.Columns[11].Visible = false;
                    btnSalvar.Enabled = false;
                    btnSalvar.Visible = false;
                }
                else if (alterarEnt != "0")
                {
                    gdwBuscaEntidade.Columns[11].Visible = true;
                    btnSalvar.Enabled = true;
                    btnSalvar.Visible = true;
                    carregarGrid();
                }

                if (excluirEnt == "0")
                {
                    gdwBuscaEntidade.Columns[12].Visible = false;
                }
                else if (excluirEnt != "0")
                {
                    gdwBuscaEntidade.Columns[12].Visible = true;
                    carregarGrid();
                }

                if (incluirEnt == "0")
                {
                    btnNovo.Enabled = false;
                    btnNovo.Visible = false;
                }
                else if (incluirEnt != "0")
                {
                    btnNovo.Enabled = true;
                    btnNovo.Visible = true;
                    btnSalvar.Enabled = true;
                    btnSalvar.Visible = true;
                }

                if (pesquisarEnt == "0")
                {
                    btnBuscar.Enabled = false;
                    btnBuscar.Visible = false;
                }
                else if (pesquisarEnt != "0")
                {
                    btnBuscar.Enabled = true;
                    btnBuscar.Visible = true;
                    carregarGrid();
                }
                if (alterarEnt == "0" && excluirEnt == "0")
                {
                    if (incluirEnt == "0" && pesquisarEnt == "0")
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

        public void preencherForm(Entidade objEntidade)
        {
            //atribui obj no form
            lblID.Text = Convert.ToString(objEntidade._EntidadeID);
            lblID.Visible = false;
            txtBairro.Text = objEntidade._Bairro;
            txtCep.Text = Convert.ToString(objEntidade._Cep);
            txtCidade.Text = objEntidade._Cidade;
            txtCnpj.Text = Convert.ToString(objEntidade._Cnpj);
            txtContato.Text = objEntidade._Contato;
            ddlUf.SelectedValue = objEntidade._Estado;
            txtNome.Text = objEntidade._Nome;
            txtNumero.Text = Convert.ToString(objEntidade._Numero);
            txtRua.Text = objEntidade._Logradouro;
            txtTelefone.Text = Convert.ToString(objEntidade._Telefone);
        }

        public void verificarCampo()
        {
            if (txtNome.Text == "")
            {
                string msg = "Digite o Nome!";
                lblMsg.Text = "<span class='" + "glyphicon glyphicon-warning-sign" + "'></span>  " + msg;
                lblMsg.CssClass = "alert-warning";
                lblMsg.Visible = true;
                throw new ArgumentException(msg);
            }
            if (txtContato.Text == "")
            {
                string msg = "Digite o nome do contato!";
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

        protected void btnBuscar_Click(object sender, EventArgs e)
        {
            try
            {
                Entidade objEntidade = new Entidade();
                objEntidade._Nome = txtBuscaNome.Text;

                lista = objEntidadeBo.Buscar(objEntidade);
                gdwBuscaEntidade.DataSource = lista;
                gdwBuscaEntidade.DataBind();

                limparForm();
                pnlModal.Visible = false;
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

        protected void btnSalvar_Click(object sender, EventArgs e)
        {
            try
            {
                verificarCampo();
                //preencher obj
                objEntidade._EntidadeID = Convert.ToInt32(objVazio(lblID.Text));
                objEntidade._Bairro = txtBairro.Text;
                objEntidade._Cep = Convert.ToInt32(retirarCaracter(txtCep.Text));
                objEntidade._Cidade = txtCidade.Text;
                objEntidade._Cnpj = Convert.ToDecimal(retirarCaracter(txtCnpj.Text));
                objEntidade._Contato = txtContato.Text;
                objEntidade._Nome = txtNome.Text;
                objEntidade._Numero = Convert.ToDecimal(objVazio(txtNumero.Text));
                objEntidade._Logradouro = txtRua.Text;
                objEntidade._Telefone = Convert.ToDecimal(retirarCaracter(txtTelefone.Text));
                objEntidade._Estado = ddlUf.SelectedValue;

                objEntidadeBo.Gravar(objEntidade);

                carregarGrid();
                pnlModal.Visible = false;
            }
            catch (Exception ex) { MessagePopup1(ex.Message, this); }
        }

        protected void gdwBuscaEntidade_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                #region DEIXAR COLUNAS INVISIVEL
                switch (e.Row.RowType)
                {
                    case DataControlRowType.Header:
                        e.Row.Cells[6].Visible = false;
                        e.Row.Cells[10].Visible = false;
                        e.Row.Cells[8].Visible = false;
                        e.Row.Cells[4].Visible = false;
                        e.Row.Cells[9].Visible = false;
                        e.Row.Cells[5].Visible = false;
                        e.Row.Cells[7].Visible = false;
                        e.Row.Cells[0].Visible = false;
                        break;
                    case DataControlRowType.DataRow:
                        e.Row.Cells[6].Visible = false;
                        e.Row.Cells[10].Visible = false;
                        e.Row.Cells[8].Visible = false;
                        e.Row.Cells[4].Visible = false;
                        e.Row.Cells[9].Visible = false;
                        e.Row.Cells[5].Visible = false;
                        e.Row.Cells[7].Visible = false;
                        e.Row.Cells[0].Visible = false;
                        break;
                    case DataControlRowType.Footer:
                        e.Row.Cells[6].Visible = false;
                        e.Row.Cells[10].Visible = false;
                        e.Row.Cells[8].Visible = false;
                        e.Row.Cells[4].Visible = false;
                        e.Row.Cells[9].Visible = false;
                        e.Row.Cells[5].Visible = false;
                        e.Row.Cells[7].Visible = false;
                        e.Row.Cells[0].Visible = false;
                        break;
                }
                #endregion
            }
            catch (Exception ex) { MessagePopup1(ex.Message, this); }
        }

        protected void gdwBuscaEntidade_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                int index = Convert.ToInt32(e.CommandArgument);
                GridViewRow row = gdwBuscaEntidade.Rows[index];
                
                objEntidade._EntidadeID = Convert.ToInt32(row.Cells[0].Text);

                objEntidade = objEntidadeBo.BuscarPorID(objEntidade._EntidadeID);

                if (e.CommandName == "Editar")
                {
                    preencherForm(objEntidade);

                    pnlModal.Visible = true;
                }

                if (e.CommandName == "Excluir")
                {
                    objEntidadeBo.Apagar(objEntidade);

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