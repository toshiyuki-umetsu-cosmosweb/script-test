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
        public int X;
        public int Y;
        public string Msg { get; set; } = string.Empty;
    }
}
