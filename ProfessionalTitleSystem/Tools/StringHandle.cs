using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.RegularExpressions;
using System.Web;

namespace ProfessionalTitleSystem.Tools
{
    public abstract class StringHandle
    {


        /// <summary>
        /// md5加密码
        /// </summary>
        /// <param name="str"></param>
        /// <returns>密文</returns>
        public static string md5Encrypt(string str)
        {
            MD5 md5 = MD5.Create();
            byte[] buffer = Encoding.UTF8.GetBytes(str);//将字符串转成字节数组
            byte[] byteArray = md5.ComputeHash(buffer);//调用加密方法
            StringBuilder sb = new StringBuilder();
            foreach (byte b in byteArray)//遍历字节数组
            {
                sb.Append(b.ToString("x2"));//将字节数组转成16进制的字符串。X表示16进制，2表示每个16字符占2位
            }
            return sb.ToString();
        }

        /// <summary>
        /// 字符串加密
        /// </summary>
        /// <param name="str">要加密的字符串</param>
        /// <param name="EncryptKey">要加密的密钥</param>
        /// <returns></returns>
        public static string KeyEncrypt(string str, string EncryptKey = "Happy")
        {
            DESCryptoServiceProvider desc = new DESCryptoServiceProvider();//实例化加密解密对象
            byte[] key = Encoding.Unicode.GetBytes(EncryptKey);//定义字节数组、用来存储密钥
            byte[] data = Encoding.Unicode.GetBytes(str);//定义字节数组、用来存储要解密的字符串

            MemoryStream mstream = new MemoryStream();//实例化内存流对象

            //使用内存流实例化加密流对象
            CryptoStream cstream = new CryptoStream(mstream, desc.CreateEncryptor(key, key), CryptoStreamMode.Write);
            cstream.Write(data, 0, data.Length);//想加密流中写入数据
            cstream.FlushFinalBlock();//释放加密流
            return Convert.ToBase64String(mstream.ToArray());//返回加密后的字符串

        }
        /// <summary>
        /// 字符串解密
        /// </summary>
        /// <param name="str">要解密的字符串</param>
        /// <param name="EncryptKey">要解密的密钥</param>
        /// <returns></returns>
        public static string KeyDecrypt(string str, string EncryptKey = "Happy")
        {
            DESCryptoServiceProvider desc = new DESCryptoServiceProvider();//实例化加密、解密对象
            byte[] key = Encoding.Unicode.GetBytes(EncryptKey);//定义字节数组用来存储密钥
            byte[] data = Encoding.Unicode.GetBytes(str);//定义字节数组用来存储密钥
            MemoryStream mstream = new MemoryStream();//实例化内存流对象
            //使用内存流实例化解密对象
            CryptoStream cstream = new CryptoStream(mstream, desc.CreateDecryptor(key, key), CryptoStreamMode.Write);
            cstream.Write(data, 0, data.Length);//向解密流中写入数据
            cstream.FlushFinalBlock();//释放解密流
            return Encoding.Unicode.GetString(mstream.ToArray());
        }

        /// <summary>
        /// base64编码
        /// </summary>
        /// <param name="code">加密字符串</param>
        /// <param name="code_type">字符串编码</param>
        /// <returns></returns>
        public static string EncodeBase64(string code, string code_type="utf-8")
        {
            string encode = "";
            byte[] bytes = Encoding.GetEncoding(code_type).GetBytes(code);
            try
            {
                encode = Convert.ToBase64String(bytes);
            }
            catch
            {
                encode = code;
            }
            return encode;
        }
        /// <summary>
        /// base64解码
        /// </summary>
        /// <param name="code">解密字符串</param>
        /// <param name="code_type">字符串编码</param>
        /// <returns></returns>
        public static string DecodeBase64(string code, string code_type = "utf-8")
        {
            string decode = "";
            byte[] bytes = Convert.FromBase64String(code);
            try
            {
                decode = Encoding.GetEncoding(code_type).GetString(bytes);
            }
            catch
            {
                decode = code;
            }
            return decode;
        }

        /// <summary>
        /// 清除html
        /// </summary>
        /// <param name="html"></param>
        /// <returns></returns>
        public static string clearHTML(string html)
        {
            Regex regex1 = new Regex(@"<script[\s\S]+</script *>", RegexOptions.IgnoreCase);

            Regex regex2 = new Regex(@" href *= *[\s\S]*script *:", RegexOptions.IgnoreCase);

            Regex regex3 = new Regex(@" on[\s\S]*=", RegexOptions.IgnoreCase);

            Regex regex4 = new Regex(@"<iframe[\s\S]+</iframe *>", RegexOptions.IgnoreCase);

            Regex regex5 = new Regex(@"<frameset[\s\S]+</frameset *>", RegexOptions.IgnoreCase);

            Regex regex6 = new Regex(@"\<img[^\>]+\>", RegexOptions.IgnoreCase);

            Regex regex7 = new Regex(@"</p>", RegexOptions.IgnoreCase);

            Regex regex8 = new Regex(@"<p>", RegexOptions.IgnoreCase);

            Regex regex9 = new Regex(@"<[^>]*>", RegexOptions.IgnoreCase);

            html = regex1.Replace(html, ""); //过滤<script></script>标记

            html = regex2.Replace(html, ""); //过滤href=javascript: (<A>) 属性

            html = regex3.Replace(html, " _disibledevent="); //过滤其它控件的on...事件

            html = regex4.Replace(html, ""); //过滤iframe

            html = regex5.Replace(html, ""); //过滤frameset

            html = regex6.Replace(html, ""); //过滤frameset

            html = regex7.Replace(html, ""); //过滤frameset

            html = regex8.Replace(html, ""); //过滤frameset

            html = regex9.Replace(html, "");

            html = html.Replace(" ", "");

            html = html.Replace("</strong>", "");

            html = html.Replace("<strong>", "");

            return html;

        }

        //去除html标签
        public static string NoHTML(string Htmlstring)
        {
            if (string.IsNullOrEmpty(Htmlstring))
                return string.Empty;

            // 正则表达式匹配所有HTML标签
            var regex = new Regex("<.*?>", RegexOptions.Compiled);
            return regex.Replace(Htmlstring, string.Empty);
        }



    }
}