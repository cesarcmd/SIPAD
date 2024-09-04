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
    public partial class WFLogin : System.Web.UI.Page
    {
        FuncionarioBO objFuncionarioBo = new FuncionarioBO();
        Funcionario objFuncionario = new Funcionario();
        IList<Funcionario> listaFun = new List<Funcionario>();

        PerfilBO objPerfilBo = new PerfilBO();
        Perfil objPerfil = new Perfil();
        IList<Perfil> listaPerfil = new List<Perfil>();

        private static void MessagePopup1(String message, Control cntrl)
        {
            ScriptManager.RegisterStartupScript(cntrl, cntrl.GetType(), "information", "alert('" + message + "');", true);
        }

        public void limpaSession()
        {
            Session.Remove("Funcionario");
            Session.Remove("Documentos");
        }
        
        protected void Page_Load(object sender, EventArgs e)
        {
            limpaSession();
        }

        protected void btnEntrar_Click(object sender, EventArgs e)
        {
            try
            {
                objFuncionario._Usuario = txtLogin.Text;
                objFuncionario._Senha = txtSenha.Text;

                objFuncionario = objFuncionarioBo.ValidaUsuario(objFuncionario._Usuario, objFuncionario._Senha);

                if (objFuncionario != null)
                {
                    Session["Funcionario"] = objFuncionario;
                    Response.Redirect("WFIndex.aspx");
                }
                else
                {
                    lblAlerta.Text = "<span class='" + "glyphicon glyphicon-warning-sign" + "'></span>  Usuário ou senha incorreto! Tente novamente!";
                    lblAlerta.CssClass = "alert alert-warning";
                    lblAlerta.Visible = true;
                }
            }
            catch (Exception ex) { MessagePopup1(ex.Message, this); }
        }
    }
}