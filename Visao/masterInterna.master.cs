using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Negocio.Model;
using Negocio.BO;

namespace Visao
{
    public partial class masterInterna : System.Web.UI.MasterPage
    {
        

        #region METODOS
        private static void MessagePopup(String message, Control cntrl)
        {
            ScriptManager.RegisterStartupScript(cntrl, cntrl.GetType(), "information", "alert('" + message + "');", true);
        }

        private static void MessagePopupRedirect(String message, String redirect, Control crtl)
        {
            ScriptManager.RegisterStartupScript(crtl, crtl.GetType(), "information", "alert('" + message + "'); location.href='" + redirect + "' ", true);
        }

        public bool validaPag(string alterar, string excluir, string incluir, string pesquisar)
        {
            try
            {
                bool validarAlterar;
                bool validarExcluir;
                bool validarIncluir;
                bool validarPesquisar;

                if (alterar != "0") { validarAlterar = true; }
                else { validarAlterar = false; }
                if (excluir != "0") { validarExcluir = true; }
                else { validarExcluir = false; }
                if (incluir != "0") { validarIncluir = true; }
                else { validarIncluir = false; }
                if (pesquisar != "0") { validarPesquisar = true; }
                else { validarPesquisar = false; }

                bool validaPag;
                if (validarAlterar != false || validarExcluir != false)
                {
                    validaPag = true; 
                }
                else if (validarIncluir != false || validarPesquisar != false)  {
                    validaPag = true; 
                }
                else
                {
                    validaPag = false;
                }

                return validaPag;
            }
            catch (Exception ex)
            {
                MessagePopup(ex.Message, this);
                return false;
            }
        }

        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            acessosMenu();
        }

        public void acessosMenu()
        {
            try
            {
                Funcionario objFuncionario = new FuncionarioBO().BuscarPorId(((Funcionario)Session["Funcionario"])._FuncionarioID);
                if (objFuncionario == null)
                {
                    throw new Exception("Por Favor, entre com usuário e senha");
                }

                if (objFuncionario != null || objFuncionario._FuncionarioID != 0)
                {
                    string alterar = objFuncionario._Perfil._Alterar;
                    string alterarDep = alterar[0].ToString();
                    string alterarDoc = alterar[1].ToString();
                    string alterarEnt = alterar[2].ToString();
                    string alterarFun = alterar[3].ToString();
                    string alterarMem = alterar[4].ToString();
                    string alterarPer = alterar[5].ToString();
                    string alterarTiDoc = alterar[6].ToString();

                    string excluir = objFuncionario._Perfil._Excluir;
                    string excluirDep = excluir[0].ToString();
                    string excluirDoc = excluir[1].ToString();
                    string excluirEnt = excluir[2].ToString();
                    string excluirFun = excluir[3].ToString();
                    string excluirMem = excluir[4].ToString();
                    string excluirPer = excluir[5].ToString();
                    string excluirTiDoc = excluir[6].ToString();

                    string incluir = objFuncionario._Perfil._Incluir;
                    string incluirDep = incluir[0].ToString();
                    string incluirDoc = incluir[1].ToString();
                    string incluirEnt = incluir[2].ToString();
                    string incluirFun = incluir[3].ToString();
                    string incluirMem = incluir[4].ToString();
                    string incluirPer = incluir[5].ToString();
                    string incluirTiDoc = incluir[6].ToString();

                    string pesquisar = objFuncionario._Perfil._Pesquisar;
                    string pesquisarDep = pesquisar[0].ToString();
                    string pesquisarDoc = pesquisar[1].ToString();
                    string pesquisarEnt = pesquisar[2].ToString();
                    string pesquisarFun = pesquisar[3].ToString();
                    string pesquisarMem = pesquisar[4].ToString();
                    string pesquisarPer = pesquisar[5].ToString();
                    string pesquisarTiDoc = pesquisar[6].ToString();

                    bool pagDep = validaPag(alterarDep, excluirDep, incluirDep, pesquisarDep);
                    bool pagDoc = validaPag(alterarDoc, excluirDoc, incluirDoc, pesquisarDoc);
                    bool pagEnt = validaPag(alterarEnt, excluirEnt, incluirEnt, pesquisarEnt);
                    bool pagFun = validaPag(alterarFun, excluirFun, incluirFun, pesquisarFun);
                    bool pagMem = validaPag(alterarMem, excluirMem, incluirMem, pesquisarMem);
                    bool pagPer = validaPag(alterarPer, excluirPer, incluirPer, pesquisarPer);
                    bool pagTipDoc = validaPag(alterarTiDoc, excluirTiDoc, incluirTiDoc, pesquisarTiDoc);

                    if (pagDep == false) { liDepartamento.Visible = false; }
                    else { liDepartamento.Visible = true; }

                    if (pagDoc == false) { liDocumento.Visible = false; }
                    else { liDocumento.Visible = true; }

                    if (pagEnt == false) { liEntidade.Visible = false; }
                    else { liEntidade.Visible = true; }

                    if (pagFun == false) { liFuncionario.Visible = false; }
                    else { liFuncionario.Visible = true; }

                    if (pagMem == false) { liMembros.Visible = false; }
                    else { liMembros.Visible = true; }

                    if (pagPer == false) { liPerfil.Visible = false; }
                    else { liPerfil.Visible = true; }

                    if (pagTipDoc == false) { liTipoDocumento.Visible = false; }
                    else { liTipoDocumento.Visible = true; }

                    if (pagDep == false && pagFun == false)
                    {
                        if (pagPer == false) 
                        {
                            liAdministrar.Visible = false; 
                        }
                    }
                    if (pagMem == false && pagEnt == false) 
                    {
                        liRegistrar.Visible = false; 
                    }
                    if (pagDoc == false && pagTipDoc == false) 
                    {
                        liDocumentosMenu.Visible = false; 
                    }

                }//fim-if
            }
            catch (Exception ex) { MessagePopupRedirect(ex.Message, "WFLogin.aspx", this); }
        }

    }//fim-class
}