using System;
using System.Collections.Generic;
using System.Text;

namespace ScriptTest.Common
{
    /// <summary>
    /// カスタムライター
    /// </summary>
    /// <param name="outputProc">出力処理</param>
    internal class CustomWriter(Action<string> outputProc) : System.IO.TextWriter
    {
        /// <summary>
        /// エンコーディング
        /// </summary>
        public override Encoding Encoding => Encoding.UTF8;

        /// <summary>
        /// 文字を書き出す
        /// </summary>
        /// <param name="value">文字</param>
        public override void Write(char value)
        {
            outputProc(value.ToString());
        }
        /// <summary>
        /// 文字列を書き出す
        /// </summary>
        /// <param name="value">文字列</param>
        public override void Write(string? value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return;
            }
            outputProc(value);
        }
    }
}
