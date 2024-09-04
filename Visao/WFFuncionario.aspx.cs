using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Negocio.Model;
using Negocio.BO;
using System.IO;

namespace Visao.pages
{
    public partial class WFBuscaFuncionario : System.Web.UI.Page
    {
        DepartamentoBO objDepartamentoBo = new DepartamentoBO();
        Funcionario objFuncionario = new Funcionario();
        FuncionarioBO objFuncionarioBo = new FuncionarioBO();
        PerfilBO objPerfilBo = new PerfilBO();
        IList<Funcionario> lista = new List<Funcionario>();


        #region METODOS

        private static void MessagePopup1(String message, Control cntrl)
        {
            ScriptManager.RegisterStartupScript(cntrl, cntrl.GetType(), "information", "alert('" + message + "');", true);
        }

        private static void MessagePopupRedirect(String message, String redirect, Control crtl)
        {
            ScriptManager.RegisterStartupScript(crtl, crtl.GetType(), "information", "alert('" + message + "'); window.location.href='" + redirect + "' ", true);
        }

        public string objVazio(string texto)
        {
            if (texto == "" || texto == null)
            {
                texto = "0";
            }
            return texto;
        }

        public string retirarCaracter(string texto)
        {
            string r = objVazio(texto);
            string text = r.Replace(".", "").Replace("-", "").Replace("/", "").Replace("(", "").Replace(")", "").Replace(" ", "");

            return text;
        }

        public void carregarDropDepartamento()
        {
            if (!IsPostBack)
            {
                ddlDepartamento.DataTextField = "_Nome";
                ddlDepartamento.DataValueField = "_DepartamentoID";

                IList<Departamento> listaDepartamento1 = new List<Departamento>();
                listaDepartamento1 = objDepartamentoBo.BuscarTodos();

                Departamento objDep = new Departamento();
                IList<Departamento> listaDepartamento2 = new List<Departamento>();

                for (int i = 0; i <= listaDepartamento1.Count; i++)
                {
                    if (i == 0)
                    {
                        objDep._Nome = "Selecionar...";
                        objDep._DepartamentoID = 0;
                        listaDepartamento2.Add(objDep);
                    }
                    else
                    {
                        listaDepartamento2.Insert(i, listaDepartamento1[i - 1]);
                    }
                }

                ddlDepartamento.DataSource = listaDepartamento2;
                ddlDepartamento.DataBind();
            }

        }

        public void carregarDropPerfil()
        {
            if (!IsPostBack)
            {
                ddlPerfil.DataTextField = "_Nome";
                ddlPerfil.DataValueField = "_PerfilID";
                Perfil objPerfil = new Perfil();
                IList<Perfil> listaPerfil1 = new List<Perfil>();
                listaPerfil1 = objPerfilBo.BuscarTodos();

                IList<Perfil> listaPerfil2 = new List<Perfil>();

                for (int i = 0; i <= listaPerfil1.Count; i++)
                {
                    if (i == 0)
                    {
                        objPerfil._Nome = "Selecionar...";
                        objPerfil._PerfilID = 0;
                        listaPerfil2.Add(objPerfil);
                    }
                    else
                    {
                        listaPerfil2.Insert(i, listaPerfil1[i - 1]);
                    }
                }

                ddlPerfil.DataSource = listaPerfil2;
                ddlPerfil.DataBind();
            }
        }

        public void carregarGrid()
        {
            objFuncionario._Nome = string.Empty;

            lista = objFuncionarioBo.Buscar(objFuncionario);
            gdwBuscaFuncionario.DataSource = lista;
            gdwBuscaFuncionario.DataBind();
        }

        public void limparForm()
        {
            lblMsg.Visible = false;
            lblFoto.Text = string.Empty;
            lblID.Text = string.Empty;
            lblID.Visible = false;
            txtBairro.Text = string.Empty;
            txtCep.Text = string.Empty;
            txtCidade.Text = string.Empty;
            txtDtNasc.Text = string.Empty;
            txtEmail.Text = string.Empty;
            txtMae.Text = string.Empty;
            txtNome.Text = string.Empty;
            txtNumero.Text = string.Empty;
            txtPai.Text = string.Empty;
            txtRua.Text = string.Empty;
            txtSalario.Text = string.Empty;
            txtSenha.Text = string.Empty;
            txtTelefone.Text = string.Empty;
            txtUsuario.Text = string.Empty;
            ddlDepartamento.ClearSelection();
            ddlEstCivil.ClearSelection();
            ddlUf.ClearSelection();
            gdwFoto.Visible = false;
            pnlAtribuirFoto.Visible = false;
            pnlEscolherFoto.Visible = true;
        }

        public void validarForm()
        {
            if (Session["Funcionario"] != null)
            {
                Funcionario objFunc = new FuncionarioBO().BuscarPorId(((Funcionario)Session["Funcionario"])._FuncionarioID);
                string alterar = objFunc._Perfil._Alterar;
                string alterarFun = alterar[3].ToString();
                string excluir = objFunc._Perfil._Excluir;
                string excluirFun = excluir[3].ToString();
                string incluir = objFunc._Perfil._Incluir;
                string incluirFun = incluir[3].ToString();
                string pesquisar = objFunc._Perfil._Pesquisar;
                string pesquisarFun = pesquisar[3].ToString();

                if (alterarFun == "0")
                {
                    gdwBuscaFuncionario.Columns[19].Visible = false;
                    btnSalvar.Enabled = false;
                    btnSalvar.Visible = false;
                }
                else if (alterarFun != "0")
                {
                    gdwBuscaFuncionario.Columns[19].Visible = true;
                    btnSalvar.Enabled = true;
                    btnSalvar.Visible = true;
                    carregarGrid();
                }

                if (excluirFun == "0")
                {
                    gdwBuscaFuncionario.Columns[20].Visible = false;
                }
                else if (excluirFun != "0")
                {
                    gdwBuscaFuncionario.Columns[20].Visible = true;
                    carregarGrid();
                }

                if (incluirFun == "0")
                {
                    btnNovo.Enabled = false;
                    btnNovo.Visible = false;
                }
                else if (incluirFun != "0")
                {
                    btnNovo.Enabled = true;
                    btnNovo.Visible = true;
                    btnSalvar.Enabled = true;
                    btnSalvar.Visible = true;
                }

                if (pesquisarFun == "0")
                {
                    btnBuscar.Enabled = false;
                    btnBuscar.Visible = false;
                }
                else if (pesquisarFun != "0")
                {
                    btnBuscar.Enabled = true;
                    btnBuscar.Visible = true;
                    carregarGrid();
                }
                if (alterarFun == "0" && excluirFun == "0")
                {
                    if (incluirFun == "0" && pesquisarFun == "0")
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

        public void preencherForm(Funcionario objFuncionario)
        {
            lblID.Text = Convert.ToString(objFuncionario._FuncionarioID);
            lblID.Visible = false;
            txtBairro.Text = objFuncionario._Bairro;
            txtCep.Text = Convert.ToString(objFuncionario._Cep);
            txtCidade.Text = objFuncionario._Cidade;
            if (objFuncionario._DtNascimento == new DateTime(1753, 1, 1)) { txtDtNasc.Text = string.Empty; }
            else { txtDtNasc.Text = Convert.ToString(objFuncionario._DtNascimento); }
            txtEmail.Text = objFuncionario._Email;
            txtMae.Text = objFuncionario._Mae;
            txtNome.Text = objFuncionario._Nome;
            txtNumero.Text = Convert.ToString(objFuncionario._Numero);
            txtPai.Text = objFuncionario._Pai;
            txtRua.Text = objFuncionario._Logradouro;
            txtSalario.Text = Convert.ToString(objFuncionario._Salario);
            txtSenha.Text = objFuncionario._Senha;
            txtTelefone.Text = Convert.ToString(objFuncionario._Telefone);
            txtUsuario.Text = objFuncionario._Usuario;
            ddlDepartamento.SelectedValue = Convert.ToString(objFuncionario._Departamento._DepartamentoID);
            ddlEstCivil.SelectedValue = objFuncionario._EstadoCivil;
            ddlPerfil.SelectedValue = Convert.ToString(objFuncionario._Perfil._PerfilID);
            ddlUf.SelectedValue = objFuncionario._Estado;

            IList<Funcionario> listaFuncFoto = new List<Funcionario>();
            listaFuncFoto.Add(objFuncionario);
            gdwFoto.DataSource = listaFuncFoto;
            gdwFoto.DataBind();
            gdwFoto.Visible = true;
            pnlAtribuirFoto.Visible = true;
            pnlEscolherFoto.Visible = false;
            lblFoto.Text = objFuncionario._Foto;

        }

        public void verificarCampo()
        {
            if (txtNome.Text == "")
            {
                string msg = "Digite o nome do funcionário!";
                lblMsg.Text = "<span class='" + "glyphicon glyphicon-warning-sign" + "'></span>  " + msg;
                lblMsg.CssClass = "alert-warning";
                lblMsg.Visible = true;
                throw new ArgumentException(msg);
            }
            if (txtSenha.Text == "")
            {
                string msg = "Digite a senha de acesso do funcionário!";
                lblMsg.Text = "<span class='" + "glyphicon glyphicon-warning-sign" + "'></span>  " + msg;
                lblMsg.CssClass = "alert-warning";
                lblMsg.Visible = true;
                throw new ArgumentException(msg);
            }
            if (txtUsuario.Text == "")
            {
                string msg = "Digite a usuario de acesso do funcionário!";
                lblMsg.Text = "<span class='" + "glyphicon glyphicon-warning-sign" + "'></span>  " + msg;
                lblMsg.CssClass = "alert-warning";
                lblMsg.Visible = true;
                throw new ArgumentException(msg);
            }
            if (ddlDepartamento.SelectedValue == "0")
            {
                string msg = "Selecione o Departamento do funcionário!";
                lblMsg.Text = "<span class='" + "glyphicon glyphicon-warning-sign" + "'></span>  " + msg;
                lblMsg.CssClass = "alert-warning";
                lblMsg.Visible = true;
                throw new ArgumentException(msg);
            }
            if (ddlPerfil.SelectedValue == "0")
            {
                string msg = "Selecione o perfil de acesso do funcionário!";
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
                carregarDropDepartamento();
                carregarDropPerfil();
                validarForm();
            }
            catch (Exception ex) { MessagePopup1(ex.Message, this); }
        }

        protected void btnBuscar_Click(object sender, EventArgs e)
        {
            try
            {
                objFuncionario._Nome = txtBuscaNome.Text;

                lista = objFuncionarioBo.Buscar(objFuncionario);
                gdwBuscaFuncionario.DataSource = lista;
                gdwBuscaFuncionario.DataBind();

                limparForm();
                pnlModal.Visible = false;
            }
            catch (Exception ex) { MessagePopup1(ex.Message, this); }
        }

        protected void btnSalvar_Click(object sender, EventArgs e)
        {
            try
            {
                objFuncionario._FuncionarioID = Convert.ToInt32(objVazio(lblID.Text));
                objFuncionario._Bairro = txtBairro.Text;
                objFuncionario._Cep = Convert.ToInt32(retirarCaracter(txtCep.Text));
                objFuncionario._Cidade = txtCidade.Text;
                if (txtDtNasc.Text == "") { objFuncionario._DtNascimento = new DateTime(1753, 1, 1); }
                else { objFuncionario._DtNascimento = Convert.ToDateTime(txtDtNasc.Text); }
                objFuncionario._Email = txtEmail.Text;
                objFuncionario._Mae = txtMae.Text;
                objFuncionario._Nome = txtNome.Text;
                objFuncionario._Numero = Convert.ToDecimal(objVazio(txtNumero.Text));
                objFuncionario._Pai = txtPai.Text;
                objFuncionario._Logradouro = txtRua.Text;
                objFuncionario._Salario = Convert.ToDouble(objVazio(txtSalario.Text));
                objFuncionario._Senha = txtSenha.Text;
                objFuncionario._Telefone = Convert.ToDecimal(retirarCaracter(txtTelefone.Text));
                objFuncionario._Usuario = txtUsuario.Text;
                objFuncionario._Departamento._DepartamentoID = Convert.ToInt32(ddlDepartamento.SelectedValue);
                objFuncionario._EstadoCivil = ddlEstCivil.SelectedValue;
                objFuncionario._Estado = ddlUf.SelectedValue;
                objFuncionario._Perfil._PerfilID = Convert.ToInt32(ddlPerfil.SelectedValue);

                if (fuFoto.FileName != "")
                {
                    HttpPostedFile file = Context.Request.Files[0];
                    string nome = txtNome.Text + Path.GetExtension(file.FileName);
                    string caminho = Path.Combine(Server.MapPath("~/FotoFunc/"));
                    file.SaveAs(caminho + nome);
                    objFuncionario._Foto = nome;
                }
                else if (gdwFoto.Rows.Count == 0)
                {
                    objFuncionario._Foto = "0.jpg";
                }
                else if (gdwFoto.Rows.Count != 0)
                {
                    objFuncionario._Foto = lblFoto.Text;
                }
                objFuncionarioBo.Gravar(objFuncionario);

                carregarGrid();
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

        protected void gdwBuscaFuncionario_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                #region DEIXAR COLUNAS INVISIVEL
                switch (e.Row.RowType)
                {
                    case DataControlRowType.Header:
                        e.Row.Cells[11].Visible = false;
                        e.Row.Cells[15].Visible = false;
                        e.Row.Cells[13].Visible = false;
                        e.Row.Cells[8].Visible = false;
                        e.Row.Cells[4].Visible = false;
                        e.Row.Cells[14].Visible = false;
                        e.Row.Cells[5].Visible = false;
                        e.Row.Cells[0].Visible = false;
                        e.Row.Cells[10].Visible = false;
                        e.Row.Cells[6].Visible = false;
                        e.Row.Cells[12].Visible = false;
                        e.Row.Cells[7].Visible = false;
                        e.Row.Cells[17].Visible = false;
                        e.Row.Cells[9].Visible = false;
                        e.Row.Cells[16].Visible = false;
                        break;
                    case DataControlRowType.DataRow:
                        e.Row.Cells[11].Visible = false;
                        e.Row.Cells[15].Visible = false;
                        e.Row.Cells[13].Visible = false;
                        e.Row.Cells[8].Visible = false;
                        e.Row.Cells[4].Visible = false;
                        e.Row.Cells[14].Visible = false;
                        e.Row.Cells[5].Visible = false;
                        e.Row.Cells[0].Visible = false;
                        e.Row.Cells[10].Visible = false;
                        e.Row.Cells[6].Visible = false;
                        e.Row.Cells[12].Visible = false;
                        e.Row.Cells[7].Visible = false;
                        e.Row.Cells[17].Visible = false;
                        e.Row.Cells[9].Visible = false;
                        e.Row.Cells[16].Visible = false;
                        break;
                    case DataControlRowType.Footer:
                        e.Row.Cells[11].Visible = false;
                        e.Row.Cells[15].Visible = false;
                        e.Row.Cells[13].Visible = false;
                        e.Row.Cells[8].Visible = false;
                        e.Row.Cells[4].Visible = false;
                        e.Row.Cells[14].Visible = false;
                        e.Row.Cells[5].Visible = false;
                        e.Row.Cells[0].Visible = false;
                        e.Row.Cells[10].Visible = false;
                        e.Row.Cells[6].Visible = false;
                        e.Row.Cells[12].Visible = false;
                        e.Row.Cells[7].Visible = false;
                        e.Row.Cells[17].Visible = false;
                        e.Row.Cells[9].Visible = false;
                        e.Row.Cells[16].Visible = false;
                        break;
                }
                #endregion
            }
            catch (Exception ex) { MessagePopup1(ex.Message, this); }
        }

        protected void gdwBuscaFuncionario_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                int index = Convert.ToInt32(e.CommandArgument);
                GridViewRow row = gdwBuscaFuncionario.Rows[index];

                objFuncionario = new Funcionario();
                objFuncionario._FuncionarioID = Convert.ToInt32(row.Cells[0].Text);

                objFuncionario = objFuncionarioBo.BuscarPorId(objFuncionario._FuncionarioID);
                if (e.CommandName == "Editar")
                {
                    preencherForm(objFuncionario);

                    pnlModal.Visible = true;
                }
                if (e.CommandName == "Excluir")
                {
                    objFuncionarioBo.Apagar(objFuncionario);

                    if (objFuncionario._Foto != null || objFuncionario._Foto != "0.jpg")
                    {
                        string caminho = @Path.Combine(Server.MapPath("~/FotoFunc/" + objFuncionario._Foto));
                        File.Delete(caminho);
                    }

                    MessagePopup1("Excluido com Sucesso!", this);

                    carregarGrid();

                    limparForm();

                    pnlModal.Visible = false;
                }
            }
            catch (Exception ex) { MessagePopup1(ex.Message, this); }
        }

        protected void btnAlterarFoto_Click(object sender, EventArgs e)
        {
            gdwFoto.Visible = false;
            pnlAtribuirFoto.Visible = false;
            pnlEscolherFoto.Visible = true;
            lblFoto.Text = "0.jpg";
        }

    }
}