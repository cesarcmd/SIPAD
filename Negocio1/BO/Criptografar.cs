using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;

namespace Negocio.BO {
    /// <summary>
    /// Esta classe refere-se a criptografia de senhas de usuarios.
    /// </summary>
    public class Criptografar
    {
        private static string _chave;

        public Criptografar()
        {
        }

        public static string Chave
        {
            set
            {
                _chave = value;
            }
        }
        // <summary>
        /// Método que contém as condições para criptografa senha
        /// </summary>
        /// <param name="senhaCripto">Senha em forma de texto para criptografar</param>
        public static string CriptografaSenha(string senhaCripto)
        {
            try
            {
                return CriptografaSenha(senhaCripto, _chave);
            }
            catch (Exception ex)
            {
                return string.Format("String errada.{0}", ex.Message);
            }

        }
        // <summary>
        /// Método que contém as condições para descriptografa senha
        /// </summary>
        /// <param name="senhaCripto">Senha criptografada em forma de texto para descriptografar</param>
        public static string DescriptografaSenha(string senhaDescripto)
        {
            try
            {
                return DescriptografaSenha(senhaDescripto, _chave);
            }
            catch (Exception ex)
            {
                return string.Format("String errada.{0}", ex.Message);
            }
        }
        // <summary>
        /// Método que criptografa senha
        /// </summary>
        /// <param name="senhaCripto">Senha em forma de texto para criptografar</param>
        /// <param name="chave">Chave usada para criptografar</param>
        public static string CriptografaSenha(string senhaCripto, string chave)
        {
            try
            {
                TripleDESCryptoServiceProvider tdc = new TripleDESCryptoServiceProvider();
                MD5CryptoServiceProvider md5 = new MD5CryptoServiceProvider();

                byte[] byteHash, byteSenha;

                byteHash = md5.ComputeHash(ASCIIEncoding.ASCII.GetBytes(chave));
                byteSenha = ASCIIEncoding.ASCII.GetBytes(senhaCripto);

                md5.Clear();

                tdc.Key = byteHash;
                tdc.Mode = CipherMode.ECB;

                return Convert.ToBase64String(tdc.CreateEncryptor().TransformFinalBlock(byteSenha, 0, byteSenha.Length));
            }
            catch (Exception ex)
            {
                return string.Format("Digite os valores Corretamente : {0}", ex.Message);
            }
        }

        // <summary>
        /// Método que descriptografa senha
        /// </summary>
        /// <param name="senhaCripto">Senha criptografada em forma de texto para descriptografar</param>
        /// <param name="chave">Chave usada para descriptografar</param>
        public static string DescriptografaSenha(string senhaCripto, string chave)
        {
            try
            {
                TripleDESCryptoServiceProvider tdc = new TripleDESCryptoServiceProvider();
                MD5CryptoServiceProvider md5 = new MD5CryptoServiceProvider();

                byte[] byteHash, byteSenha;

                byteHash = md5.ComputeHash(ASCIIEncoding.ASCII.GetBytes(chave));
                byteSenha = Convert.FromBase64String(senhaCripto);

                md5.Clear();

                tdc.Key = byteHash;
                tdc.Mode = CipherMode.ECB;

                return ASCIIEncoding.ASCII.GetString(tdc.CreateDecryptor().TransformFinalBlock(byteSenha, 0, byteSenha.Length));
            }
            catch (Exception ex)
            {
                return string.Format("Digite os valores Corretamente : {0}", ex.Message);
            }
        }
        // <summary>
        /// Método que compara string
        /// </summary>
        /// <param name="num01">Primeiro texto</param>
        /// <param name="num02">Segundo texto para ser comparada com o primeiro texto</param>
        public bool compararStrings(string num01, string num02)
        {
            if (num01.Equals(num02))
                return true;
            return false;
        }
    }
}