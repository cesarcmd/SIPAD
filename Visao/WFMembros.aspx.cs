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
    public partial class WFBuscaMembro : System.Web.UI.Page
    {
        Membros objMembros = new Membros();
        MembrosBO objMembrosBo = new MembrosBO();
        IList<Membros> lista = new List<Membros>();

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
            lblFoto.Text = string.Empty;
            lblID.Text = string.Empty;
            lblID.Visible = false;
            txtBairro.Text = string.Empty;
            txtCep.Text = string.Empty;
            txtCidade.Text = string.Empty;
            txtConjugue.Text = string.Empty;
            txtDtCasamento.Text = string.Empty;
            txtDtNasc.Text = string.Empty;
            txtEmail.Text = string.Empty;
            txtMae.Text = string.Empty;
            txtNome.Text = string.Empty;
            txtNumero.Text = string.Empty;
            txtPai.Text = string.Empty;
            txtRua.Text = string.Empty;
            txtTelefone.Text = string.Empty;
            txtTrabalho.Text = string.Empty;
            ddlEstCivil.ClearSelection();
            ddlUf.ClearSelection();
            gdwFoto.Visible = false;
            pnlAtribuirFoto.Visible = false;
            pnlEscolherFoto.Visible = true;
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
            objMembros._Nome = "";

            lista = objMembrosBo.Buscar(objMembros);
            gdwBuscaMembro.DataSource = lista;
            gdwBuscaMembro.DataBind();
        }

        public void validarForm()
        {
            if (Session["Funcionario"] != null)
            {
                Funcionario objFunc = new FuncionarioBO().BuscarPorId(((Funcionario)Session["Funcionario"])._FuncionarioID);

                string alterar = objFunc._Perfil._Alterar;
                string alterarMem = alterar[4].ToString();
                string excluir = objFunc._Perfil._Excluir;
                string excluirMem = excluir[4].ToString();
                string incluir = objFunc._Perfil._Incluir;
                string incluirMem = incluir[4].ToString();
                string pesquisar = objFunc._Perfil._Pesquisar;
                string pesquisarMem = pesquisar[4].ToString();

                if (alterarMem == "0")
                {
                    gdwBuscaMembro.Columns[19].Visible = false;
                    btnSalvar.Enabled = false;
                    btnSalvar.Visible = false;
                }
                else if (alterarMem != "0")
                {
                    gdwBuscaMembro.Columns[19].Visible = true;
                    btnSalvar.Enabled = true;
                    btnSalvar.Visible = true;
                    carregarGrid();
                }

                if (excluirMem == "0")
                {
                    gdwBuscaMembro.Columns[20].Visible = false;
                }
                else if (excluirMem != "0")
                {
                    gdwBuscaMembro.Columns[20].Visible = true;
                    carregarGrid();
                }

                if (incluirMem == "0")
                {
                    btnNovo.Enabled = false;
                    btnNovo.Visible = false;
                }
                else if (incluirMem != "0")
                {
                    btnNovo.Enabled = true;
                    btnNovo.Visible = true;
                    btnSalvar.Enabled = true;
                    btnSalvar.Visible = true;
                }

                if (pesquisarMem == "0")
                {
                    btnBuscar.Enabled = false;
                    btnBuscar.Visible = false;
                }
                else if (pesquisarMem != "0")
                {
                    btnBuscar.Enabled = true;
                    btnBuscar.Visible = true;
                    carregarGrid();
                }
                if (alterarMem == "0" && excluirMem == "0")
                {
                    if (incluirMem == "0" && pesquisarMem == "0")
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

        public void preencherForm(Membros objMembro)
        {
            lblID.Text = Convert.ToString(objMembros._MembrosID);
            txtBairro.Text = objMembros._Bairro;
            txtCep.Text = Convert.ToString(objMembros._Cep);
            txtCidade.Text = objMembros._Cidade;
            txtConjugue.Text = objMembros._Conjugue;
            if (objMembro._DtCasamento == new DateTime(1753, 1, 1))
            {  txtDtCasamento.Text = string.Empty; }
            else { txtDtCasamento.Text = Convert.ToString(objMembros._DtCasamento); }
            if (objMembro._DtNascimento == new DateTime(1753, 1, 1))
            { txtDtNasc.Text = string.Empty; }
            else { txtDtNasc.Text = Convert.ToString(objMembros._DtNascimento); }
            txtEmail.Text = objMembros._Email;
            txtMae.Text = objMembros._Mae;
            txtNome.Text = objMembros._Nome;
            txtNumero.Text = Convert.ToString(objMembros._Numero);
            txtPai.Text = objMembros._Pai;
            txtRua.Text = objMembros._Logradouro;
            txtTelefone.Text = Convert.ToString(objMembros._Telefone);
            txtTrabalho.Text = objMembros._FirmaTrabalho;
            ddlEstCivil.SelectedValue = objMembros._EstadoCivil;
            ddlUf.SelectedValue = objMembros._Estado;

            IList<Membros> listaMemFoto = new List<Membros>();
            listaMemFoto.Add(objMembro);
            gdwFoto.DataSource = listaMemFoto;
            gdwFoto.DataBind();
            gdwFoto.Visible = true;
            pnlAtribuirFoto.Visible = true;
            pnlEscolherFoto.Visible = false;
            lblFoto.Text = objMembro._Foto;
        }

        public void verificarCampo()
        {
            if (txtNome.Text == "")
            {
                string msg = "Digite o nome do membro!";
                lblMsg.Text = "<span class='" + "glyphicon glyphicon-warning-sign" + "'></span>  " + msg;
                lblMsg.CssClass = "alert-warning";
                lblMsg.Visible = true;
                throw new ArgumentException(msg);
            }
            if (txtDtNasc.Text == "")
            {
                string msg = "Digite o data de nascimento do membro!";
                lblMsg.Text = "<span class='" + "glyphicon glyphicon-warning-sign" + "'></span>  " + msg;
                lblMsg.CssClass = "alert-warning";
                lblMsg.Visible = true;
                throw new ArgumentException(msg);
            }
            if (txtTelefone.Text == "")
            {
                string msg = "Digite o telefone do membro";
                lblMsg.Text = "<span class='" + "glyphicon glyphicon-warning-sign" + "'></span>  " + msg;
                lblMsg.CssClass = "alert-warning";
                lblMsg.Visible = true;
                throw new ArgumentException(msg);
            }
        }

        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            validarForm();
        }

        protected void btnBuscar_Click(object sender, EventArgs e)
        {
            try
            {
                objMembros._Nome = txtBuscaNome.Text;

                lista = objMembrosBo.Buscar(objMembros);
                gdwBuscaMembro.DataSource = lista;
                gdwBuscaMembro.DataBind();

                limparForm();
                pnlModal.Visible = false;
            }
            catch (Exception ex) { MessagePopup1(ex.Message, this); }
        }

        protected void btnSalvar_Click(object sender, EventArgs e)
        {
            try
            {
                verificarCampo();
                pnlModal.Visible = true;
                //preenche objeto
                objMembros._MembrosID = Convert.ToInt32(objVazio(lblID.Text));
                objMembros._Bairro = txtBairro.Text;
                objMembros._Cep = Convert.ToInt32(retirarCaracter(txtCep.Text));
                objMembros._Cidade = txtCidade.Text;
                objMembros._Conjugue = txtConjugue.Text;
                if (txtDtCasamento.Text == "") 
                { objMembros._DtCasamento = new DateTime(1753, 1, 1); }
                else { objMembros._DtCasamento = Convert.ToDateTime(txtDtCasamento.Text); }
                if (txtDtNasc.Text == "")
                { objMembros._DtNascimento = new DateTime(1753, 1, 1); }
                else { objMembros._DtNascimento = Convert.ToDateTime(txtDtNasc.Text); }
                objMembros._Email = txtEmail.Text;
                objMembros._Mae = txtMae.Text;
                objMembros._Nome = txtNome.Text;
                objMembros._Numero = Convert.ToDecimal(objVazio(txtNumero.Text));
                objMembros._Pai = txtPai.Text;
                objMembros._Logradouro = txtRua.Text;
                objMembros._Telefone = Convert.ToDecimal(retirarCaracter(txtTelefone.Text));
                objMembros._FirmaTrabalho = txtTrabalho.Text;
                objMembros._EstadoCivil = ddlEstCivil.SelectedValue;
                objMembros._Estado = ddlUf.SelectedValue;

                if (fuFoto.FileName != "")
                {
                    HttpPostedFile file = Context.Request.Files[0];
                    string nome = txtNome.Text + Path.GetExtension(file.FileName);
                    string caminho = Path.Combine(Server.MapPath("~/FotoMem/"));
                    file.SaveAs(caminho + nome);
                    objMembros._Foto = nome;
                }
                else if (gdwFoto.Rows.Count == 0)
                {
                    objMembros._Foto = "0.jpg";
                }
                else if (gdwFoto.Rows.Count != 0)
                {
                    objMembros._Foto = lblFoto.Text;
                }

                objMembrosBo.Gravar(objMembros);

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

        protected void gdwBuscaMembro_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                #region DEIXAR COLUNAS INVISIVEL
                switch (e.Row.RowType)
                {
                    case DataControlRowType.Header:
                        e.Row.Cells[13].Visible = false;
                        e.Row.Cells[17].Visible = false;
                        e.Row.Cells[15].Visible = false;
                        e.Row.Cells[4].Visible = false;
                        e.Row.Cells[10].Visible = false;
                        e.Row.Cells[16].Visible = false;
                        e.Row.Cells[8].Visible = false;
                        e.Row.Cells[0].Visible = false;
                        e.Row.Cells[12].Visible = false;
                        e.Row.Cells[6].Visible = false;
                        e.Row.Cells[14].Visible = false;
                        e.Row.Cells[7].Visible = false;
                        e.Row.Cells[9].Visible = false;
                        e.Row.Cells[11].Visible = false;
                        break;
                    case DataControlRowType.DataRow:
                        e.Row.Cells[13].Visible = false;
                        e.Row.Cells[17].Visible = false;
                        e.Row.Cells[15].Visible = false;
                        e.Row.Cells[4].Visible = false;
                        e.Row.Cells[10].Visible = false;
                        e.Row.Cells[16].Visible = false;
                        e.Row.Cells[8].Visible = false;
                        e.Row.Cells[0].Visible = false;
                        e.Row.Cells[12].Visible = false;
                        e.Row.Cells[6].Visible = false;
                        e.Row.Cells[14].Visible = false;
                        e.Row.Cells[7].Visible = false;
                        e.Row.Cells[9].Visible = false;
                        e.Row.Cells[11].Visible = false;
                        break;
                    case DataControlRowType.Footer:
                        e.Row.Cells[13].Visible = false;
                        e.Row.Cells[17].Visible = false;
                        e.Row.Cells[15].Visible = false;
                        e.Row.Cells[4].Visible = false;
                        e.Row.Cells[10].Visible = false;
                        e.Row.Cells[16].Visible = false;
                        e.Row.Cells[8].Visible = false;
                        e.Row.Cells[0].Visible = false;
                        e.Row.Cells[12].Visible = false;
                        e.Row.Cells[6].Visible = false;
                        e.Row.Cells[14].Visible = false;
                        e.Row.Cells[7].Visible = false;
                        e.Row.Cells[9].Visible = false;
                        e.Row.Cells[11].Visible = false;
                        break;
                }
                #endregion
            }
            catch (Exception ex) { MessagePopup1(ex.Message, this); }
        }

        protected void gdwBuscaMembro_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                int index = Convert.ToInt32(e.CommandArgument);
                GridViewRow row = gdwBuscaMembro.Rows[index];

                objMembros._MembrosID = Convert.ToInt32(row.Cells[0].Text);
                objMembros = objMembrosBo.BuscarPorID(objMembros._MembrosID);
                
                if (e.CommandName == "Editar")
                {
                    preencherForm(objMembros);

                    pnlModal.Visible = true;
                }
                if (e.CommandName == "Excluir")
                {
                    if (objMembros._Foto != null || objMembros._Foto != "0.jpg")
                    {
                        string caminho = @Path.Combine(Server.MapPath("~/FotoMem/" + objMembros._Foto));
                        File.Delete(caminho);
                    }

                    objMembrosBo.Apagar(objMembros);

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