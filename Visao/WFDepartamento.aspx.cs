using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Negocio.BO;
using Negocio.Model;

namespace Visao.pages
{
    public partial class WFPerfil : System.Web.UI.Page
    {
        Departamento objDepartamento = new Departamento();
        DepartamentoBO objDepartamentoBo = new DepartamentoBO();
        IList<Departamento> lista = new List<Departamento>();

        #region METODOS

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

        public void carregarGrid()
        {
            objDepartamento._Nome = "";

            lista = objDepartamentoBo.Buscar(objDepartamento);
            gdwDepartamento.DataSource = lista;
            gdwDepartamento.DataBind();
        }

        public void limparForm()
        {
            lblMsg.Visible = false;
            lblID.Text = string.Empty;
            lblID.Visible = false;
            txtDescricao.Text = string.Empty;
            txtNome.Text = string.Empty;
        }

        public void validarForm()
        {
            if (Session["Funcionario"] != null)
            {
                Funcionario objFunc = new FuncionarioBO().BuscarPorId(((Funcionario)Session["Funcionario"])._FuncionarioID);
                string alterar = objFunc._Perfil._Alterar;
                string alterarDep = alterar[0].ToString();
                string excluir = objFunc._Perfil._Excluir;
                string excluirDep = excluir[0].ToString();
                string incluir = objFunc._Perfil._Incluir;
                string incluirDep = incluir[0].ToString();
                string pesquisar = objFunc._Perfil._Pesquisar;
                string pesquisarDep = pesquisar[0].ToString();

                if (alterarDep == "0")
                {
                    gdwDepartamento.Columns[3].Visible = false;
                    btnSalvar.Enabled = false;
                    btnSalvar.Visible = false;
                }
                else if (alterarDep != "0")
                {
                    gdwDepartamento.Columns[3].Visible = true;
                    btnSalvar.Enabled = true;
                    btnSalvar.Visible = true;
                    carregarGrid();
                }

                if (excluirDep == "0")
                {
                    gdwDepartamento.Columns[4].Visible = false;
                }
                else if (excluirDep != "0")
                {
                    gdwDepartamento.Columns[4].Visible = true;
                    carregarGrid();
                }

                if (incluirDep == "0")
                {
                    btnNovo.Enabled = false;
                    btnNovo.Visible = false;
                }
                else if (incluirDep != "0")
                {
                    btnNovo.Enabled = true;
                    btnNovo.Visible = true;
                    btnSalvar.Enabled = true;
                    btnSalvar.Visible = true;
                }

                if (pesquisarDep == "0")
                {
                    btnBuscar.Enabled = false;
                    btnBuscar.Visible = false;
                }
                else if (pesquisarDep != "0")
                {
                    btnBuscar.Enabled = true;
                    btnBuscar.Visible = true;
                    carregarGrid();
                }
                if (alterarDep == "0" && excluirDep == "0")
                {
                    if (incluirDep == "0" && pesquisarDep == "0")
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
            if (txtNome.Text == "")
            {
                string msg = "Digite o Nome!";
                lblMsg.Text = "<span class='" + "glyphicon glyphicon-warning-sign" + "'></span>  " + msg;
                lblMsg.CssClass = "alert-warning";
                lblMsg.Visible = true;
                throw new ArgumentException(msg);
            }
            if (txtDescricao.Text == "")
            {
                string msg = "Digite o Descrição!";
                lblMsg.Text = "<span class='" + "glyphicon glyphicon-warning-sign" + "'></span>  " + msg;
                lblMsg.CssClass = "alert-warning";
                lblMsg.Visible = true;
                throw new ArgumentException(msg);
            }
        }

        private static void MessagePopupRedirect(String message, String redirect, Control crtl)
        {
            ScriptManager.RegisterStartupScript(crtl, crtl.GetType(), "information", "alert('" + message + "'); window.location.href='" + redirect + "' ", true);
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

        protected void btnSalvar_Click(object sender, EventArgs e)
        {
            try
            {
                verificarCampos();
                objDepartamento._DepartamentoID = Convert.ToInt32(objVazio(lblID.Text));
                objDepartamento._Nome = txtNome.Text;
                objDepartamento._Descricao = txtDescricao.Text;

                objDepartamentoBo.Gravar(objDepartamento);
                carregarGrid();
                pnlModal.Visible = false;
            }
            catch (Exception ex) { MessagePopup1(ex.Message, this); }
        }
        
        protected void btnBuscar_Click(object sender, EventArgs e)
        {
            try
            {
                objDepartamento._Nome = txtBuscaNome.Text;

                lista = objDepartamentoBo.Buscar(objDepartamento);
                gdwDepartamento.DataSource = lista;
                gdwDepartamento.DataBind();
                limparForm();
                pnlModal.Visible = false;
            }
            catch (Exception ex) { MessagePopup1(ex.Message, this); }
        }

        protected void gdwDepartamento_RowDataBound(object sender, GridViewRowEventArgs e)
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

        protected void gdwDepartamento_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                int index = Convert.ToInt32(e.CommandArgument);
                GridViewRow row = gdwDepartamento.Rows[index];

                objDepartamento = new Departamento();
                objDepartamento._DepartamentoID = Convert.ToInt32(row.Cells[0].Text);
                objDepartamento = objDepartamentoBo.BuscarPorID(objDepartamento._DepartamentoID);

                if (e.CommandName == "Editar")
                {
                    lblID.Text = Convert.ToString(objDepartamento._DepartamentoID);
                    txtDescricao.Text = objDepartamento._Descricao;
                    txtNome.Text = objDepartamento._Nome;

                    pnlModal.Visible = true;
                }
                if (e.CommandName == "Excluir")
                {
                    objDepartamentoBo.Apagar(objDepartamento);

                    MessagePopup1("Excluido com Sucesso!", this);

                    limparForm();
                    pnlModal.Visible = false;
                    carregarGrid();
                }
            }
            catch (Exception ex) { MessagePopup1(ex.Message, this); }
        }
    }
}