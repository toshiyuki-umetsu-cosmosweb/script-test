using System;
using System.Collections.Generic;
using System.Text;
using MoonSharp.Interpreter;

namespace ScriptTest.MoonSharp
{
    /// <summary>
    /// MoonSharpを使用してLuaスクリプトを実行するクラス
    /// </summary>
    internal sealed class MoonSharpScriptProcessor : ScriptTest.Common.IScriptProcessor, IDisposable
    {
        // スクリプトインスタンス
        private Script? scriptInstance = null;
        // 標準出力と標準エラー出力をコンソールにリダイレクトするためのディスパッチャー
        private ScriptTest.Common.OutputStreamDispatcher outputDispatcher
            = new Common.OutputStreamDispatcher((s) => Console.WriteLine(s));

        /// <summary>
        /// ファイナライザ
        /// </summary>
        ~MoonSharpScriptProcessor() => Dispose(false);

        /// <summary>
        /// オブジェクトのリソースを破棄する
        /// </summary>
        /// <param name="disposing"></param>
        private void Dispose(bool disposing)
        {
            if (disposing)
            {
                outputDispatcher.Dispose();
            }
        }

        /// <summary>
        /// オブジェクトのリソースを破棄する
        /// </summary>
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        /// <summary>
        /// 実行する。
        /// </summary>
        /// <param name="script">実行するスクリプトのソース</param>
        public void Execute(string script)
        {
            if (scriptInstance is null)
            {
                scriptInstance = new Script();
                scriptInstance.Options.DebugPrint = s => Console.WriteLine(s);
                scriptInstance.Options.Stderr = outputDispatcher;
                scriptInstance.Options.Stderr = outputDispatcher;

                // Set Global variables.
                scriptInstance.Globals["X"] = 1;
                scriptInstance.Globals["Y"] = 2;
                scriptInstance.Globals["Msg"] = "Hello World!";
            }

            var res = scriptInstance.DoString(script);
            if (!res.IsNilOrNan())
            {
                Console.WriteLine(res.ToPrintString());
            }
        }

        /// <summary>
        /// リセットする
        /// </summary>
        public void Reset()
        {
            scriptInstance = null;
        }
    }
}
