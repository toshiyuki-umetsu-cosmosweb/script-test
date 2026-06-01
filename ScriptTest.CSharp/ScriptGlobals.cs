using ScriptTest.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScriptTest.CSharp
{
    /// <summary>
    /// スクリプトに渡すグローバル変数を定義するクラス。
    /// </summary>
    /// <remarks>
    /// おそらくスクリプトにインスタンスを渡した際に、
    /// 型とメンバーを分析しているので、publicアクセスにしておく必要がある。
    /// さもないと例外で飛ぶ。
    /// </remarks>
    public class ScriptGlobals
    {
        /// <summary>
        /// X
        /// </summary>
        public int X;
        /// <summary>
        /// Y
        /// </summary>
        public int Y;
        /// <summary>
        /// Msg
        /// </summary>
        public string Msg { get; set; } = string.Empty;
        /// <summary>
        /// 自前のオブジェクト
        /// </summary>
        public SampleObjectToPass PassObject { get; set; } = new SampleObjectToPass("Created in out of script.");
        /// <summary>
        /// 外部定義したデリゲート
        /// </summary>
        public Action<string> Log = Console.WriteLine;
    }
}
