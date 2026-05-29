using System;
using System.Collections.Generic;
using System.Text;

namespace ScriptTest.Common
{
    /// <summary>
    /// スクリプト実行環境のインターフェース
    /// </summary>
    public interface IScriptProcessor
    {
        /// <summary>
        /// スクリプトを実行する。
        /// </summary>
        /// <param name="source">スクリプトのソースコード</param>
        /// <remarks>
        /// 一般的にはEvaluateScriptとかの方が適切のような気がする。
        /// あと、asyncでないところも今時のいけてるデザインじゃない。
        /// </remarks>
        void Execute(string source);

        /// <summary>
        /// エンジンをリセットする。
        /// </summary>
        void Reset();
    }
}
