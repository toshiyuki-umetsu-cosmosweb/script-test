using System;
using System.Collections.Generic;
using System.Printing;
using System.Text;

namespace ScriptTest.IronPython3
{
    /// <summary>
    /// IronPythonを使用してPythonスクリプトを実行するクラス
    /// </summary>
    internal sealed class IronPythonScriptProcessor : ScriptTest.Common.IScriptProcessor, IDisposable
    {
        // スクリプトエンジン
        private Microsoft.Scripting.Hosting.ScriptEngine? engine = null;
        // スクリプトスコープ
        private Microsoft.Scripting.Hosting.ScriptScope? scope = null;
        // 標準出力と標準エラー出力をコンソールにリダイレクトするためのディスパッチャー
        private readonly ScriptTest.Common.OutputStreamDispatcher outputDispatcher
            = new ScriptTest.Common.OutputStreamDispatcher((s) => Console.Write(s));

        /// <summary>
        /// ファイナライザ
        /// </summary>
        ~IronPythonScriptProcessor() => Dispose(false);

        /// <summary>
        /// オブジェクトのリソースを破棄する
        /// </summary>
        /// <param name="isDisposing">Dispose()からの呼び出しの場合にはtrue, それ以外はfalse.</param>
        private void Dispose(bool isDisposing)
        {
            if (isDisposing)
            {
                outputDispatcher?.Dispose();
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
        /// 実行する
        /// </summary>
        /// <param name="script">実行スクリプト</param>
        public void Execute(string script)
        {
            if (engine is null)
            {
                engine = IronPython.Hosting.Python.CreateEngine();
                engine.Runtime.IO.SetOutput(
                    outputDispatcher, outputDispatcher.Encoding);
                engine.Runtime.IO.SetErrorOutput(
                    outputDispatcher, outputDispatcher.Encoding);
            }
            if (scope is null)
            {
                // スクリプトに渡すオブジェクトはscope経由で渡す
                scope = engine.CreateScope();
                scope.SetVariable("X", 1);
                scope.SetVariable("Y", 3);
                scope.SetVariable("Msg", "Hello world!");
                scope.SetVariable("Log", new Action<string>(Console.WriteLine));
                scope.SetVariable("PassObject",
                    new ScriptTest.Common.SampleObjectToPass("Created in out of script."));
            }

            engine.Execute(script, scope);
            outputDispatcher.Flush();
        }

        /// <summary>
        /// スクリプト実行環境をリセットする
        /// </summary>
        public void Reset()
        {
            scope = null;
        }
    }
}
