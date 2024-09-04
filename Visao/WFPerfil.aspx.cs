using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Negocio.Model;
using Negocio.BO;
using System.Collections;
using System.Data;

namespace Visao
{
    public partial class WFPerfil : System.Web.UI.Page
    {
        Perfil objPerfil = new Perfil();
        PerfilBO objPerfilBo = new PerfilBO();
        IList<Perfil> lista = new List<Perfil>();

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
            objPerfil._Nome = "";

            lista = objPerfilBo.Buscar(objPerfil);
            gdwBuscaPerfil.DataSource = lista;
            gdwBuscaPerfil.DataBind();
        }

        public void limparForm()
        {
            lblMsg.Visible = false;
            lblID.Text = string.Empty;
            lblID.Visible = false;
            txtCargo.Text = string.Empty;
            txtDescricao.Text = string.Empty;

            depAlterar.Checked = false;
            depExcluir.Checked = false;
            depIncluir.Checked = false;
            depPesquisar.Checked = false;

            docAlterar.Checked = false;
            docExcluir.Checked = false;
            docIncluir.Checked = false;
            docPesquisar.Checked = false;

            entAlterar.Checked = false;
            entExcluir.Checked = false;
            entIncluir.Checked = false;
            entPesquisar.Checked = false;

            funAlterar.Checked = false;
            funExcluir.Checked = false;
            funIncluir.Checked = false;
            funPesquisar.Checked = false;

            memAlterar.Checked = false;
            memExcluir.Checked = false;
            memIncluir.Checked = false;
            memPesquisar.Checked = false;

            perAlterar.Checked = false;
            perExcluir.Checked = false;
            perIncluir.Checked = false;
            perPesquisar.Checked = false;

            tipDocAlterar.Checked = false;
            tipDocExcluir.Checked = false;
            tipDocIncluir.Checked = false;
            tipDocPesquisar.Checked = false;
        }

        public string preencherObjGridAcessoAlterar()
        {
            string dep = "0";
            string doc = "0";
            string ent = "0";
            string fun = "0";
            string mem = "0";
            string per = "0";
            string tiDoc = "0";

            string finalAlterar = "";


            if (depAlterar.Checked == true)
            {
                dep = "1";
            }

            if (docAlterar.Checked == true)
            {
                doc = "2";
            }

            if (entAlterar.Checked == true)
            {
                ent = "3";
            }

            if (funAlterar.Checked == true)
            {
                fun = "4";
            }

            if (memAlterar.Checked == true)
            {
                mem = "5";
            }

            if (perAlterar.Checked == true)
            {
                per = "6";
            }

            if (tipDocAlterar.Checked == true)
            {
                tiDoc = "7";
            }

            finalAlterar = dep + doc + ent + fun + mem + per + tiDoc;

            return finalAlterar;
        }

        public string preencherObjGridAcessoExcluir()
        {
            string dep = "0";
            string doc = "0";
            string ent = "0";
            string fun = "0";
            string mem = "0";
            string per = "0";
            string tiDoc = "0";

            string finalExcluir = "";

            if (depExcluir.Checked == true)
            {
                dep = "1";
            }

            if (docExcluir.Checked == true)
            {
                doc = "2";
            }

            if (entExcluir.Checked == true)
            {
                ent = "3";
            }

            if (funExcluir.Checked == true)
            {
                fun = "4";
            }

            if (memExcluir.Checked == true)
            {
                mem = "5";
            }

            if (perExcluir.Checked == true)
            {
                per = "6";
            }

            if (tipDocExcluir.Checked == true)
            {
                tiDoc = "7";
            }

            finalExcluir = dep + doc + ent + fun + mem + per + tiDoc;

            return finalExcluir;
        }

        public string preencherObjGridAcessoIncluir()
        {
            string dep = "0";
            string doc = "0";
            string ent = "0";
            string fun = "0";
            string mem = "0";
            string per = "0";
            string tiDoc = "0";

            string finalIncluir = "";

            if (depIncluir.Checked == true)
            {
                dep = "1";
            }

            if (docIncluir.Checked == true)
            {
                doc = "2";
            }

            if (entIncluir.Checked == true)
            {
                ent = "3";
            }

            if (funIncluir.Checked == true)
            {
                fun = "4";
            }

            if (memIncluir.Checked == true)
            {
                mem = "5";
            }

            if (perIncluir.Checked == true)
            {
                per = "6";
            }

            if (tipDocIncluir.Checked == true)
            {
                tiDoc = "7";
            }

            finalIncluir = dep + doc + ent + fun + mem + per + tiDoc;

            return finalIncluir;
        }

        public string preencherObjGridAcessoPesquisar()
        {
            string dep = "0";
            string doc = "0";
            string ent = "0";
            string fun = "0";
            string mem = "0";
            string per = "0";
            string tiDoc = "0";

            string finalPesquisar = "";

            if (depPesquisar.Checked == true)
            {
                dep = "1";
            }

            if (docPesquisar.Checked == true)
            {
                doc = "2";
            }

            if (entPesquisar.Checked == true)
            {
                ent = "3";
            }

            if (funPesquisar.Checked == true)
            {
                fun = "4";
            }

            if (memPesquisar.Checked == true)
            {
                mem = "5";
            }

            if (perPesquisar.Checked == true)
            {
                per = "6";
            }

            if (tipDocPesquisar.Checked == true)
            {
                tiDoc = "7";
            }

            finalPesquisar = dep + doc + ent + fun + mem + per + tiDoc;

            return finalPesquisar;
        }

        public void validarForm()
        {
            if (Session["Funcionario"] != null)
            {
                Funcionario objFunc = new FuncionarioBO().BuscarPorId(((Funcionario)Session["Funcionario"])._FuncionarioID);

                string alterar = objFunc._Perfil._Alterar;
                string alterarPer = alterar[5].ToString();
                string excluir = objFunc._Perfil._Excluir;
                string excluirPer = excluir[5].ToString();
                string incluir = objFunc._Perfil._Incluir;
                string incluirPer = incluir[5].ToString();
                string pesquisar = objFunc._Perfil._Pesquisar;
                string pesquisarPer = pesquisar[5].ToString();

                if (alterarPer == "0")
                {
                    gdwBuscaPerfil.Columns[3].Visible = false;
                    btnSalvar.Enabled = false;
                    btnSalvar.Visible = false;
                }
                else if (alterarPer != "0")
                {
                    gdwBuscaPerfil.Columns[3].Visible = true;
                    btnSalvar.Enabled = true;
                    btnSalvar.Visible = true;
                    carregarGrid();
                }

                if (excluirPer == "0")
                {
                    gdwBuscaPerfil.Columns[4].Visible = true;
                }
                else if (excluirPer != "0")
                {
                    gdwBuscaPerfil.Columns[4].Visible = true;
                    carregarGrid();
                }

                if (incluirPer == "0")
                {
                    btnNovo.Enabled = false;
                    btnNovo.Visible = false;
                }
                else if (incluirPer != "0")
                {
                    btnNovo.Enabled = true;
                    btnNovo.Visible = true;
                    btnSalvar.Enabled = true;
                    btnSalvar.Visible = true;
                }

                if (pesquisarPer == "0")
                {
                    btnBuscar.Enabled = false;
                    btnBuscar.Visible = false;
                }
                else if (pesquisarPer != "0")
                {
                    btnBuscar.Enabled = true;
                    btnBuscar.Visible = true;
                    carregarGrid();
                }
                if (alterarPer == "0" && excluirPer == "0")
                {
                    if (incluirPer == "0" && pesquisarPer == "0")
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

        public void selecionarCheckBox(int idPerfil)
        {
            objPerfil = objPerfilBo.BuscaPorId(idPerfil);

            if (objPerfil != null)
            {

                string alterar = objPerfil._Alterar;
                string alterarDep = alterar[0].ToString();
                string alterarDoc = alterar[1].ToString();
                string alterarEnt = alterar[2].ToString();
                string alterarFun = alterar[3].ToString();
                string alterarMem = alterar[4].ToString();
                string alterarPer = alterar[5].ToString();
                string alterarTiDoc = alterar[6].ToString();

                if (alterarDep != "0") { depAlterar.Checked = true; }
                else { depAlterar.Checked = false; }

                if (alterarDoc != "0") { docAlterar.Checked = true; }
                else { docAlterar.Checked = false; }

                if (alterarEnt != "0") { entAlterar.Checked = true; }
                else { entAlterar.Checked = false; }

                if (alterarFun != "0") { funAlterar.Checked = true; }
                else { funAlterar.Checked = false; }

                if (alterarMem != "0") { memAlterar.Checked = true; }
                else { memAlterar.Checked = false; }

                if (alterarPer != "0") { perAlterar.Checked = true; }
                else { perAlterar.Checked = false; }

                if (alterarTiDoc != "0") { tipDocAlterar.Checked = true; }
                else { tipDocAlterar.Checked = false; }

                string excluir = objPerfil._Excluir;
                string excluirDep = excluir[0].ToString();
                string excluirDoc = excluir[1].ToString();
                string excluirEnt = excluir[2].ToString();
                string excluirFun = excluir[3].ToString();
                string excluirMem = excluir[4].ToString();
                string excluirPer = excluir[5].ToString();
                string excluirTiDoc = excluir[6].ToString();

                if (excluirDep != "0") { depExcluir.Checked = true; }
                else { depExcluir.Checked = false; }

                if (excluirDoc != "0") { docExcluir.Checked = true; }
                else { docExcluir.Checked = false; }

                if (excluirEnt != "0") { entExcluir.Checked = true; }
                else { entExcluir.Checked = false; }

                if (excluirFun != "0") { funExcluir.Checked = true; }
                else { funExcluir.Checked = false; }

                if (excluirMem != "0") { memExcluir.Checked = true; }
                else { memExcluir.Checked = false; }

                if (excluirPer != "0") { perExcluir.Checked = true; }
                else { perExcluir.Checked = false; }

                if (excluirTiDoc != "0") { tipDocExcluir.Checked = true; }
                else { tipDocExcluir.Checked = false; }

                string incluir = objPerfil._Incluir;
                string incluirDep = incluir[0].ToString();
                string incluirDoc = incluir[1].ToString();
                string incluirEnt = incluir[2].ToString();
                string incluirFun = incluir[3].ToString();
                string incluirMem = incluir[4].ToString();
                string incluirPer = incluir[5].ToString();
                string incluirTiDoc = incluir[6].ToString();

                if (incluirDep != "0") { depIncluir.Checked = true; }
                else { depIncluir.Checked = false; }

                if (incluirDoc != "0") { docIncluir.Checked = true; }
                else { docIncluir.Checked = false; }

                if (incluirEnt != "0") { entIncluir.Checked = true; }
                else { entIncluir.Checked = false; }

                if (incluirFun != "0") { funIncluir.Checked = true; }
                else { funIncluir.Checked = false; }

                if (incluirMem != "0") { memIncluir.Checked = true; }
                else { memIncluir.Checked = false; }

                if (incluirPer != "0") { perIncluir.Checked = true; }
                else { perIncluir.Checked = false; }

                if (incluirTiDoc != "0") { tipDocIncluir.Checked = true; }
                else { tipDocIncluir.Checked = false; }

                string pesquisar = objPerfil._Pesquisar;
                string pesquisarDep = pesquisar[0].ToString();
                string pesquisarDoc = pesquisar[1].ToString();
                string pesquisarEnt = pesquisar[2].ToString();
                string pesquisarFun = pesquisar[3].ToString();
                string pesquisarMem = pesquisar[4].ToString();
                string pesquisarPer = pesquisar[5].ToString();
                string pesquisarTiDoc = pesquisar[6].ToString();

                if (pesquisarDep != "0") { depPesquisar.Checked = true; }
                else { depPesquisar.Checked = false; }

                if (pesquisarDoc != "0") { docPesquisar.Checked = true; }
                else { docPesquisar.Checked = false; }

                if (pesquisarEnt != "0") { entPesquisar.Checked = true; }
                else { entPesquisar.Checked = false; }

                if (pesquisarFun != "0") { funPesquisar.Checked = true; }
                else { funPesquisar.Checked = false; }

                if (pesquisarMem != "0") { memPesquisar.Checked = true; }
                else { memPesquisar.Checked = false; }

                if (pesquisarPer != "0") { perPesquisar.Checked = true; }
                else { perPesquisar.Checked = false; }

                if (pesquisarTiDoc != "0") { tipDocPesquisar.Checked = true; }
                else { tipDocPesquisar.Checked = false; }
            }

        }

        public void preencherForm(Perfil objPerfil)
        {

            lblID.Text = Convert.ToString(objPerfil._PerfilID);
            lblID.Visible = false;
            txtDescricao.Text = objPerfil._Descricao;
            txtCargo.Text = objPerfil._Nome;

            selecionarCheckBox(objPerfil._PerfilID);
        }

        public void verificarCampo()
        {
            if (txtCargo.Text == "")
            {
                string msg = "Digite o nome do perfil!";
                lblMsg.Text = "<span class='" + "glyphicon glyphicon-warning-sign" + "'></span>  " + msg;
                lblMsg.CssClass = "alert-warning";
                lblMsg.Visible = true;
                throw new ArgumentException(msg);
            }
            if (txtDescricao.Text == "")
            {
                string msg = "Digite a descrição do perfil!";
                lblMsg.Text = "<span class='" + "glyphicon glyphicon-warning-sign" + "'></span>  " + msg;
                lblMsg.CssClass = "alert-warning";
                lblMsg.Visible = true;
                throw new ArgumentException(msg);
            }
        }

        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            carregarGrid();
            validarForm();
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
                objPerfil = new Perfil();
                objPerfil._PerfilID = Convert.ToInt32(objVazio(lblID.Text));
                objPerfil._Nome = txtCargo.Text;
                objPerfil._Descricao = txtDescricao.Text;

                objPerfil._Alterar = preencherObjGridAcessoAlterar();
                objPerfil._Excluir = preencherObjGridAcessoExcluir();
                objPerfil._Incluir = preencherObjGridAcessoIncluir();
                objPerfil._Pesquisar = preencherObjGridAcessoPesquisar();

                objPerfilBo.Gravar(objPerfil);

                carregarGrid();
                pnlModal.Visible = false;
            }
            catch (Exception ex) { MessagePopup1(ex.Message, this); }
        }

        protected void btnBuscar_Click(object sender, EventArgs e)
        {
            try
            {
                objPerfil._Nome = txtBuscaNome.Text;

                lista = objPerfilBo.Buscar(objPerfil);
                gdwBuscaPerfil.DataSource = lista;
                gdwBuscaPerfil.DataBind();
                limparForm();
                pnlModal.Visible = false;
            }
            catch (Exception ex) { MessagePopup1(ex.Message, this); }
        }

        #region METODOS-SELECIONAR-TODOS-GRID-ACESSO

        protected void btnTodosDep_Click(object sender, EventArgs e)
        {
            try
            {
                depAlterar.Checked = true;
                depExcluir.Checked = true;
                depIncluir.Checked = true;
                depPesquisar.Checked = true;
            }
            catch (Exception ex) { MessagePopup1(ex.Message, this); }
        }

        protected void btnTodosDoc_Click(object sender, EventArgs e)
        {
            try
            {
                docAlterar.Checked = true;
                docExcluir.Checked = true;
                docIncluir.Checked = true;
                docPesquisar.Checked = true;
            }
            catch (Exception ex) { MessagePopup1(ex.Message, this); }
        }

        protected void btnTodosEnt_Click(object sender, EventArgs e)
        {
            try
            {
                entAlterar.Checked = true;
                entExcluir.Checked = true;
                entIncluir.Checked = true;
                entPesquisar.Checked = true;
            }
            catch (Exception ex) { MessagePopup1(ex.Message, this); }
        }

        protected void btnTodosFun_Click(object sender, EventArgs e)
        {
            try
            {
                funAlterar.Checked = true;
                funExcluir.Checked = true;
                funIncluir.Checked = true;
                funPesquisar.Checked = true;
            }
            catch (Exception ex) { MessagePopup1(ex.Message, this); }
        }

        protected void btnTodosMem_Click(object sender, EventArgs e)
        {
            try
            {
                memAlterar.Checked = true;
                memExcluir.Checked = true;
                memIncluir.Checked = true;
                memPesquisar.Checked = true;
            }
            catch (Exception ex) { MessagePopup1(ex.Message, this); }
        }

        protected void btnTodosPer_Click(object sender, EventArgs e)
        {
            try
            {
                perAlterar.Checked = true;
                perExcluir.Checked = true;
                perIncluir.Checked = true;
                perPesquisar.Checked = true;
            }
            catch (Exception ex) { MessagePopup1(ex.Message, this); }
        }

        protected void btnTodostipDoc_Click(object sender, EventArgs e)
        {
            try
            {
                tipDocAlterar.Checked = true;
                tipDocExcluir.Checked = true;
                tipDocIncluir.Checked = true;
                tipDocPesquisar.Checked = true;
            }
            catch (Exception ex) { MessagePopup1(ex.Message, this); }
        }

        #endregion

        #region METODOS-LIMPAR-GRID-ACESSO

        protected void btnLimparDep_Click(object sender, EventArgs e)
        {
            try
            {
                depAlterar.Checked = false;
                depExcluir.Checked = false;
                depIncluir.Checked = false;
                depPesquisar.Checked = false;
            }
            catch (Exception ex) { MessagePopup1(ex.Message, this); }
        }

        protected void btnLimparDoc_Click(object sender, EventArgs e)
        {
            try
            {
                docAlterar.Checked = false;
                docExcluir.Checked = false;
                docIncluir.Checked = false;
                docPesquisar.Checked = false;
            }
            catch (Exception ex) { MessagePopup1(ex.Message, this); }
        }

        protected void btnLimparEnt_Click(object sender, EventArgs e)
        {
            try
            {
                entAlterar.Checked = false;
                entExcluir.Checked = false;
                entIncluir.Checked = false;
                entPesquisar.Checked = false;
            }
            catch (Exception ex) { MessagePopup1(ex.Message, this); }
        }

        protected void btnLimparFun_Click(object sender, EventArgs e)
        {
            try
            {
                funAlterar.Checked = false;
                funExcluir.Checked = false;
                funIncluir.Checked = false;
                funPesquisar.Checked = false;
            }
            catch (Exception ex) { MessagePopup1(ex.Message, this); }
        }

        protected void btnLimparMem_Click(object sender, EventArgs e)
        {
            try
            {
                memAlterar.Checked = false;
                memExcluir.Checked = false;
                memIncluir.Checked = false;
                memPesquisar.Checked = false;
            }
            catch (Exception ex) { MessagePopup1(ex.Message, this); }
        }

        protected void btnLimparPer_Click(object sender, EventArgs e)
        {
            try
            {
                perAlterar.Checked = false;
                perExcluir.Checked = false;
                perIncluir.Checked = false;
                perPesquisar.Checked = false;
            }
            catch (Exception ex) { MessagePopup1(ex.Message, this); }
        }

        protected void btnLimpartipDoc_Click(object sender, EventArgs e)
        {
            try
            {
                tipDocAlterar.Checked = false;
                tipDocExcluir.Checked = false;
                tipDocIncluir.Checked = false;
                tipDocPesquisar.Checked = false;
            }
            catch (Exception ex) { MessagePopup1(ex.Message, this); }
        }
        #endregion

        protected void gdwBuscaPerfil_RowDataBound(object sender, GridViewRowEventArgs e)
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

        protected void gdwBuscaPerfil_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                int index = Convert.ToInt32(e.CommandArgument);
                GridViewRow row = gdwBuscaPerfil.Rows[index];

                objPerfil._PerfilID = Convert.ToInt32(row.Cells[0].Text);

                objPerfil = objPerfilBo.BuscaPorId(objPerfil._PerfilID);

                if (e.CommandName == "Editar")
                {
                    preencherForm(objPerfil);

                    pnlModal.Visible = true;
                }
                if (e.CommandName == "Excluir")
                {
                    objPerfilBo.Apagar(objPerfil);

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