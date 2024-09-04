using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Reporting.WebForms;
using System.IO;
using Negocio.Model;
using Negocio.BO;

namespace Visao
{
    public partial class WFRelDoc1 : System.Web.UI.Page
    {
        MembrosBO objMembrosBo = new MembrosBO();
        Membros objMembros = new Membros();
        IList<Membros> listaMembros = new List<Membros>();
        Entidade objEntidade = new Entidade();
        IList<Entidade> listaEntidade = new List<Entidade>();
        EntidadeBO objEntidadeBo = new EntidadeBO();
        Departamento objDepartamento = new Departamento();
        IList<Departamento> listaDepartamento = new List<Departamento>();
        DepartamentoBO objDepartamentoBo = new DepartamentoBO();
        ItemEntidadeDocumentoBo objItemEntidadeDocBo = new ItemEntidadeDocumentoBo();
        IList<ItemEntidadeDocumentos> listaItemEntidadeDoc = new List<ItemEntidadeDocumentos>();
        ItemEntidadeDocumentos objItemEntidadeDoc;
        ItemMembrosDocumentos objItemMembroDoc;
        ItemMembrosDocumentosBo objItemMembroDocBo = new ItemMembrosDocumentosBo();
        IList<ItemMembrosDocumentos> listaItemMembroDoc = new List<ItemMembrosDocumentos>();
        Documento objDocumento = new Documento();
        TipoDocumento objTipoDoc = new TipoDocumento();
        TipoDocumentoBO objTipoDocBo = new TipoDocumentoBO();
        IList<TipoDocumento> listaTipoDoc = new List<TipoDocumento>();

        public string formarData()
        {
            System.Globalization.CultureInfo culture = new System.Globalization.CultureInfo("pt-BR");
            System.Globalization.DateTimeFormatInfo dtfi = culture.DateTimeFormat;

            int dia = DateTime.Now.Day;
            int ano = DateTime.Now.Year;
            string mes = culture.TextInfo.ToTitleCase(dtfi.GetMonthName(DateTime.Now.Month));
            string data = dia + " de " + mes + " de " + ano;
            return data;
        }

        #region METODOS
        private static void MessagePopupRedirect(String message, String redirect, Control crtl)
        {
            ScriptManager.RegisterStartupScript(crtl, crtl.GetType(), "information", "alert('" + message + "'); window.location.href='" + redirect + "' ", true);
        }

        private static void MessagePopup1(String message, Control cntrl)
        {
            ScriptManager.RegisterStartupScript(cntrl, cntrl.GetType(), "information", "alert('" + message + "');", true);
        }

        public void verificaSessionDoc()
        {
            try
            {
                if (((Documento)Session["Documentos"])._DocumentoID == 0)
                {
                    throw new Exception("Documento não foi salvo!");
                }
            }
            catch (Exception ex) { MessagePopupRedirect(ex.Message, "WFDocumentos.aspx", this); }
        }

        public string verificaTratamento(int valorTrat)
        {
            string tratamento = "";
            if (valorTrat != 0)
            {
                switch (valorTrat)
                {
                    case 1:
                        tratamento = "Sr.";
                        break;
                    case 2:
                        tratamento = "Srª.";
                        break;
                    case 3:
                        tratamento = "V. S.ª";
                        break;
                    case 4:
                        tratamento = "V.Exª";
                        break;
                    case 5:
                        tratamento = "V. Emª";
                        break;
                    case 6:
                        tratamento = "V. A.";
                        break;
                    case 7:
                        tratamento = "V. S.";
                        break;
                    case 8:
                        tratamento = "V. Rev.m.ª";
                        break;
                    case 9:
                        tratamento = "V. P.";
                        break;
                    case 10:
                        tratamento = "V. Magª";
                        break;
                    case 11:
                        tratamento = "V. M.";
                        break;
                }
            }
            else
            {
                tratamento = " ";
            }

            return tratamento;

        }

        public string copiarArquivo(string nomeArquivoOrigem)
        {

            string nomeArquivoDestino = Server.MapPath("~/EmissaoDoc/") + "Documento" + formarData() + ".docx";
            Stream s1 = File.Open(@nomeArquivoOrigem, FileMode.Open);
            Stream s2 = File.Open(@nomeArquivoDestino, FileMode.Create);

            BinaryReader f1 = new BinaryReader(s1);
            BinaryWriter f2 = new BinaryWriter(s2);

            while (true)
            {
                byte[] buf = new byte[10240];
                int sz = f1.Read(buf, 0, 10240);
                if (sz <= 0)
                    break;
                f2.Write(buf, 0, sz);
                if (sz < 10240)
                    break; // fim de arquivo
            }
            f1.Close();
            f2.Close();
            return nomeArquivoDestino;

        }

        public void trocarVariavelDoc(string caminhoArq)
        {//inicio-salvarTrocarVariavelDoc
            Microsoft.Office.Interop.Word.Application word = new Microsoft.Office.Interop.Word.Application();
            Microsoft.Office.Interop.Word.Document doc = new Microsoft.Office.Interop.Word.Document();

            object missing = System.Type.Missing;

            try
            {//inicio-try
                //seta o caminho ja salvo do documento raiz
                string caminhoArquivoCopia = copiarArquivo(caminhoArq);
                object fileName = caminhoArquivoCopia;

                doc = word.Documents.Open(ref fileName,
                    ref missing, ref missing, ref missing, ref missing,
                    ref missing, ref missing, ref missing, ref missing,
                    ref missing, ref missing, ref missing, ref missing,
                    ref missing, ref missing, ref missing);

                doc.Activate();

                foreach (Microsoft.Office.Interop.Word.Range tmpRangeAno in doc.StoryRanges)
                {//inicio-foreach
                    //variveis para ser trocadas aqui
                    tmpRangeAno.Find.Text = "<ano>";
                    tmpRangeAno.Find.Replacement.Text = Convert.ToString(objDocumento._AnoDocumento);

                    tmpRangeAno.Find.Wrap = Microsoft.Office.Interop.Word.WdFindWrap.wdFindContinue;
                    object replaceAll = Microsoft.Office.Interop.Word.WdReplace.wdReplaceAll;

                    tmpRangeAno.Find.Execute(ref missing, ref missing, ref missing,
                        ref missing, ref missing, ref missing, ref missing,
                        ref missing, ref missing, ref missing, ref replaceAll,
                        ref missing, ref missing, ref missing, ref missing);
                }

                foreach (Microsoft.Office.Interop.Word.Range tmpRangeDep in doc.StoryRanges)
                {//inicio-foreach

                    //variveis para ser trocadas aqui
                    tmpRangeDep.Find.Text = "<departamento>";
                    tmpRangeDep.Find.Replacement.Text = objDocumento._Departamento._Nome;

                    tmpRangeDep.Find.Wrap = Microsoft.Office.Interop.Word.WdFindWrap.wdFindContinue;
                    object replaceAll = Microsoft.Office.Interop.Word.WdReplace.wdReplaceAll;

                    tmpRangeDep.Find.Execute(ref missing, ref missing, ref missing,
                        ref missing, ref missing, ref missing, ref missing,
                        ref missing, ref missing, ref missing, ref replaceAll,
                        ref missing, ref missing, ref missing, ref missing);
                }

                foreach (Microsoft.Office.Interop.Word.Range tmpRangeTexto in doc.StoryRanges)
                {//inicio-foreach
                    //variveis para ser trocadas aqui
                    tmpRangeTexto.Find.Text = "<texto>";
                    tmpRangeTexto.Find.Replacement.Text = objDocumento._Texto;

                    tmpRangeTexto.Find.Wrap = Microsoft.Office.Interop.Word.WdFindWrap.wdFindContinue;
                    object replaceAll = Microsoft.Office.Interop.Word.WdReplace.wdReplaceAll;

                    tmpRangeTexto.Find.Execute(ref missing, ref missing, ref missing,
                        ref missing, ref missing, ref missing, ref missing,
                        ref missing, ref missing, ref missing, ref replaceAll,
                        ref missing, ref missing, ref missing, ref missing);
                }

                foreach (Microsoft.Office.Interop.Word.Range tmpRangeParagrafo in doc.StoryRanges)
                {//inicio-foreach
                    //variveis para ser trocadas aqui
                    tmpRangeParagrafo.Find.Text = "<paragrafo>";
                    tmpRangeParagrafo.Find.Replacement.Text = objDocumento._Paragrafo;

                    tmpRangeParagrafo.Find.Wrap = Microsoft.Office.Interop.Word.WdFindWrap.wdFindContinue;
                    object replaceAll = Microsoft.Office.Interop.Word.WdReplace.wdReplaceAll;

                    tmpRangeParagrafo.Find.Execute(ref missing, ref missing, ref missing,
                        ref missing, ref missing, ref missing, ref missing,
                        ref missing, ref missing, ref missing, ref replaceAll,
                        ref missing, ref missing, ref missing, ref missing);
                }

                foreach (Microsoft.Office.Interop.Word.Range tmpRangeEnt in doc.StoryRanges)
                {//inicio-foreach
                    //preencher objEntidade
                    objItemEntidadeDoc = new ItemEntidadeDocumentos(objDocumento);
                    objItemEntidadeDoc._Documento._DocumentoID = objDocumento._DocumentoID;
                    listaItemEntidadeDoc = objItemEntidadeDocBo.Buscar(objItemEntidadeDoc);
                    string textoEnti = " ";
                    if (listaItemEntidadeDoc != null)
                    {
                        for (int j = 0; j < listaItemEntidadeDoc.Count; j++)
                        {
                            if (listaItemEntidadeDoc.Count == 1)
                            {
                                textoEnti = listaItemEntidadeDoc[j]._Entidade._Nome;
                            }
                            else
                            {
                                textoEnti = listaItemEntidadeDoc[j]._Entidade._Nome + " ," + textoEnti;
                            }
                        }
                    }

                    //variveis para ser trocadas aqui
                    tmpRangeEnt.Find.Text = "<entidade>";
                    tmpRangeEnt.Find.Replacement.Text = textoEnti;

                    tmpRangeEnt.Find.Wrap = Microsoft.Office.Interop.Word.WdFindWrap.wdFindContinue;
                    object replaceAll = Microsoft.Office.Interop.Word.WdReplace.wdReplaceAll;

                    tmpRangeEnt.Find.Execute(ref missing, ref missing, ref missing,
                        ref missing, ref missing, ref missing, ref missing,
                        ref missing, ref missing, ref missing, ref replaceAll,
                        ref missing, ref missing, ref missing, ref missing);
                }


                foreach (Microsoft.Office.Interop.Word.Range tmpRangeMem in doc.StoryRanges)
                {//inicio-foreach
                    objItemMembroDoc = new ItemMembrosDocumentos(objDocumento);
                    objItemMembroDoc._Documento._DocumentoID = objDocumento._DocumentoID;
                    listaItemMembroDoc = objItemMembroDocBo.Buscar(objItemMembroDoc);
                    string textoMemb = " ";
                    if (listaItemMembroDoc != null)
                    {
                        for (int i = 0; i < listaItemMembroDoc.Count; i++)
                        {
                            if (listaEntidade != null)
                            {
                                if (listaItemMembroDoc.Count == 1)
                                {
                                    textoMemb = listaItemMembroDoc[i]._Membros._Nome;
                                }
                                else
                                {
                                    textoMemb = objMembros._Nome + " ," + textoMemb;
                                }
                            }
                        }
                    }

                    //variveis para ser trocadas aqui
                    tmpRangeMem.Find.Text = "<membro>";
                    tmpRangeMem.Find.Replacement.Text = textoMemb;

                    tmpRangeMem.Find.Wrap = Microsoft.Office.Interop.Word.WdFindWrap.wdFindContinue;
                    object replaceAll = Microsoft.Office.Interop.Word.WdReplace.wdReplaceAll;

                    tmpRangeMem.Find.Execute(ref missing, ref missing, ref missing,
                        ref missing, ref missing, ref missing, ref missing,
                        ref missing, ref missing, ref missing, ref replaceAll,
                        ref missing, ref missing, ref missing, ref missing);
                }

                foreach (Microsoft.Office.Interop.Word.Range tmpRangeNum in doc.StoryRanges)
                {//inicio-foreach

                    //variveis para ser trocadas aqui
                    tmpRangeNum.Find.Text = "<numero>";
                    tmpRangeNum.Find.Replacement.Text = objDocumento._NumeroDocumento;

                    tmpRangeNum.Find.Wrap = Microsoft.Office.Interop.Word.WdFindWrap.wdFindContinue;
                    object replaceAll = Microsoft.Office.Interop.Word.WdReplace.wdReplaceAll;

                    tmpRangeNum.Find.Execute(ref missing, ref missing, ref missing,
                        ref missing, ref missing, ref missing, ref missing,
                        ref missing, ref missing, ref missing, ref replaceAll,
                        ref missing, ref missing, ref missing, ref missing);

                }
                foreach (Microsoft.Office.Interop.Word.Range tmpRangeTpDoc in doc.StoryRanges)
                {//inicio-foreach
                    tmpRangeTpDoc.Find.Text = "<tipo>";
                    tmpRangeTpDoc.Find.Replacement.Text = objDocumento._TipoDocumento._Nome;

                    tmpRangeTpDoc.Find.Wrap = Microsoft.Office.Interop.Word.WdFindWrap.wdFindContinue;
                    object replaceAll = Microsoft.Office.Interop.Word.WdReplace.wdReplaceAll;

                    tmpRangeTpDoc.Find.Execute(ref missing, ref missing, ref missing,
                        ref missing, ref missing, ref missing, ref missing,
                        ref missing, ref missing, ref missing, ref replaceAll,
                        ref missing, ref missing, ref missing, ref missing);
                }

                foreach (Microsoft.Office.Interop.Word.Range tmpRangeTrat in doc.StoryRanges)
                {//inicio-foreach

                    //variveis para ser trocadas aqui
                    tmpRangeTrat.Find.Text = "<tratamento>";
                    tmpRangeTrat.Find.Replacement.Text = verificaTratamento(Convert.ToInt32(objDocumento._Tratamento));

                    tmpRangeTrat.Find.Wrap = Microsoft.Office.Interop.Word.WdFindWrap.wdFindContinue;
                    object replaceAll = Microsoft.Office.Interop.Word.WdReplace.wdReplaceAll;

                    tmpRangeTrat.Find.Execute(ref missing, ref missing, ref missing,
                        ref missing, ref missing, ref missing, ref missing,
                        ref missing, ref missing, ref missing, ref replaceAll,
                        ref missing, ref missing, ref missing, ref missing);
                }

                foreach (Microsoft.Office.Interop.Word.Range tmpRangeData in doc.StoryRanges)
                {//inicio-foreach
                    //variveis para ser trocadas aqui
                    tmpRangeData.Find.Text = "<data>";
                    tmpRangeData.Find.Replacement.Text = formarData();

                    tmpRangeData.Find.Wrap = Microsoft.Office.Interop.Word.WdFindWrap.wdFindContinue;
                    object replaceAll = Microsoft.Office.Interop.Word.WdReplace.wdReplaceAll;

                    tmpRangeData.Find.Execute(ref missing, ref missing, ref missing,
                        ref missing, ref missing, ref missing, ref missing,
                        ref missing, ref missing, ref missing, ref replaceAll,
                        ref missing, ref missing, ref missing, ref missing);
                }

                foreach (Microsoft.Office.Interop.Word.Range tmpRangeFun in doc.StoryRanges)
                {//inicio-foreach

                    //variveis para ser trocadas aqui
                    tmpRangeFun.Find.Text = "<funcionario>";
                    tmpRangeFun.Find.Replacement.Text = ((Funcionario)Session["Funcionario"])._Nome;

                    tmpRangeFun.Find.Wrap = Microsoft.Office.Interop.Word.WdFindWrap.wdFindContinue;
                    object replaceAll = Microsoft.Office.Interop.Word.WdReplace.wdReplaceAll;

                    tmpRangeFun.Find.Execute(ref missing, ref missing, ref missing,
                        ref missing, ref missing, ref missing, ref missing,
                        ref missing, ref missing, ref missing, ref replaceAll,
                        ref missing, ref missing, ref missing, ref missing);
                }

                foreach (Microsoft.Office.Interop.Word.Range tmpRangeCargo in doc.StoryRanges)
                {//inicio-foreach

                    //variveis para ser trocadas aqui
                    tmpRangeCargo.Find.Text = "<cargo>";
                    tmpRangeCargo.Find.Replacement.Text = ((Funcionario)Session["Funcionario"])._Perfil._Nome;

                    tmpRangeCargo.Find.Wrap = Microsoft.Office.Interop.Word.WdFindWrap.wdFindContinue;
                    object replaceAll = Microsoft.Office.Interop.Word.WdReplace.wdReplaceAll;

                    tmpRangeCargo.Find.Execute(ref missing, ref missing, ref missing,
                        ref missing, ref missing, ref missing, ref missing,
                        ref missing, ref missing, ref missing, ref replaceAll,
                        ref missing, ref missing, ref missing, ref missing);
                }//fim-foreach

                //exporta o arquivo em pdf para a pasta Documentos
                doc.ExportAsFixedFormat(caminhoArquivoCopia + ".pdf", Microsoft.Office.Interop.Word.WdExportFormat.wdExportFormatPDF);

                doc.Close(ref missing, ref missing, ref missing);
                word.Application.Quit(ref missing, ref missing, ref missing);

                abrirRel(caminhoArquivoCopia);
            }//fim-try
            catch (Exception ex)
            {//inicio-catch
                doc.Close(ref missing, ref missing, ref missing);
                word.Application.Quit(ref missing, ref missing, ref missing);
            }//fim-catch
        }//fim-salvarTrocarVariavelDoc

        public void relatorio(Documento objDocumento)
        {
            try
            {
                if (!IsPostBack)
                {
                    //seta o arquivoRDLC
                    rpvDocumento.LocalReport.ReportEmbeddedResource = "Report1.rdlc";

                    //setar a data                    
                    string data = formarData();
                    string tratamento = verificaTratamento(Convert.ToInt32(objDocumento._Tratamento));


                    //preenchedo com objetos
                    objItemEntidadeDoc = new ItemEntidadeDocumentos(objDocumento);
                    objItemEntidadeDoc._Documento._DocumentoID = objDocumento._DocumentoID;
                    listaItemEntidadeDoc = objItemEntidadeDocBo.Buscar(objItemEntidadeDoc);
                    string textoEnti = " ";
                    if (listaItemEntidadeDoc != null)
                    {
                        for (int j = 0; j < listaItemEntidadeDoc.Count; j++)
                        {
                            if (listaItemEntidadeDoc.Count == 1)
                            {
                                textoEnti = listaItemEntidadeDoc[j]._Entidade._Nome;
                            }
                            else
                            {
                                textoEnti = listaItemEntidadeDoc[j]._Entidade._Nome + " ," + textoEnti;
                            }
                        }
                    }

                    objItemMembroDoc = new ItemMembrosDocumentos(objDocumento);
                    objItemMembroDoc._Documento._DocumentoID = objDocumento._DocumentoID;
                    listaItemMembroDoc = objItemMembroDocBo.Buscar(objItemMembroDoc);
                    string textoMemb = " ";
                    if (listaItemMembroDoc != null)
                    {
                        for (int i = 0; i < listaItemMembroDoc.Count; i++)
                        {
                            if (listaEntidade != null)
                            {
                                if (listaItemMembroDoc.Count == 1)
                                {
                                    textoMemb = listaItemMembroDoc[i]._Membros._Nome;
                                }
                                else
                                {
                                    textoMemb = objMembros._Nome + " ," + textoMemb;
                                }
                            }
                        }
                    }

                    string func = ((Funcionario)Session["Funcionario"])._Nome;
                    string cargo = ((Funcionario)Session["Funcionario"])._Perfil._Nome;

                    //setando os paramentros
                    List<ReportParameter> listReportParameter = new List<ReportParameter>();
                    listReportParameter.Add(new ReportParameter("ano", Convert.ToString(objDocumento._AnoDocumento)));
                    listReportParameter.Add(new ReportParameter("texto", objDocumento._Texto));
                    listReportParameter.Add(new ReportParameter("paragrafo", objDocumento._Paragrafo));
                    listReportParameter.Add(new ReportParameter("entidade", textoEnti));
                    listReportParameter.Add(new ReportParameter("membro", textoMemb));
                    listReportParameter.Add(new ReportParameter("numero", Convert.ToString(objDocumento._NumeroDocumento)));
                    listReportParameter.Add(new ReportParameter("tipo", objDocumento._TipoDocumento._Nome));
                    listReportParameter.Add(new ReportParameter("tratamento", tratamento));
                    listReportParameter.Add(new ReportParameter("departamento", objDocumento._Departamento._Nome));
                    listReportParameter.Add(new ReportParameter("funcionario", func));
                    listReportParameter.Add(new ReportParameter("cargo", cargo));
                    listReportParameter.Add(new ReportParameter("data", data));

                    rpvDocumento.LocalReport.ReportPath = @"Report1.rdlc";
                    rpvDocumento.LocalReport.SetParameters(listReportParameter);

                    //gerar e abrir em pdf
                    string mimeType;
                    string encoding;
                    string fileNameExtension;
                    Warning[] warnings;
                    string[] streamids;
                    byte[] exportBytes = rpvDocumento.LocalReport.Render("PDF", null, out mimeType, out encoding, out fileNameExtension, out streamids, out warnings);
                    HttpContext.Current.Response.Buffer = true;
                    HttpContext.Current.Response.Clear();
                    HttpContext.Current.Response.ContentType = mimeType;
                    HttpContext.Current.Response.AddHeader("content-disposition", "inline; filename=Documento." + fileNameExtension);
                    HttpContext.Current.Response.BinaryWrite(exportBytes);
                    HttpContext.Current.Response.Flush();
                    HttpContext.Current.Response.End();

                }
            }
            catch (Exception ex) { MessagePopup1(ex.Message, this); }
        }

        public void abrirRel(string caminho)
        {
            //caminho do arquivo
            string FilePath = caminho + ".pdf";

            System.Net.WebClient User = new System.Net.WebClient();
            Byte[] FileBuffer = User.DownloadData(FilePath);
            if (FileBuffer != null)
            {
                Response.ContentType = "application/pdf";
                Response.AddHeader("content-length", FileBuffer.Length.ToString());
                Response.BinaryWrite(FileBuffer);
            }

            objDocumento = (Documento)Session["Documentos"];
            objTipoDoc._TipoDocumentoID = objDocumento._TipoDocumento._TipoDocumentoID;
            listaTipoDoc = objTipoDocBo.Buscar(objTipoDoc);
            if (listaTipoDoc.Count != 0)
            {
                if (File.Exists(caminho))
                { File.Delete(caminho); }
            }
        }

        public void abrirImg()
        {
            if (objDocumento._Digitalizacao != "0")
            {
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
                gdwDigitalizacao.DataSource = null;
                gdwDigitalizacao.DataBind();
                gdwDigitalizacao.Visible = false;
            }
        }

        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            verificaSessionDoc();
            selecionarRelatorio();
        }

        protected void selecionarRelatorio()
        {
            DocumentoBO objDocumentoBo = new DocumentoBO();
            int id = ((Documento)Session["Documentos"])._DocumentoID;
            objDocumento = objDocumentoBo.BuscarPorId(id);
            if (objDocumento._Digitalizacao == "0")
            {
                if (objDocumento._TipoDocumento._Modelo == "0")
                {
                    relatorio(objDocumento);
                    pnlDocumento.Visible = true;
                    pnlDigitalizacao.Visible = false;
                }
                else if (objDocumento._TipoDocumento._Modelo != "0")
                {
                    string caminho = Server.MapPath("~/ModeloDoc/") + objDocumento._TipoDocumento._Modelo;
                    trocarVariavelDoc(caminho);
                }
            }
            else if (objDocumento._Digitalizacao != "0")
            {
                abrirImg();
                pnlDigitalizacao.Visible = true;
                pnlDocumento.Visible = false;
            }
            else
            {
                MessagePopupRedirect("Problema com documento, Contate o administrador!", "WFDocumento.aspx", this);
            }
        }
    }
}