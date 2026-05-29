using System;
using System.Collections.Generic;
using System.Printing;
using System.Text;
using System.Windows.Threading;
using Microsoft.CodeAnalysis.CSharp.Scripting;
using Microsoft.CodeAnalysis.Scripting;

namespace ScriptTest.CSharp
{
    /// <summary>
    /// RoslynのC#スクリプトエンジンを使用してスクリプトを実行するクラス。
    /// </summary>
    /// <remarks>
    /// https://github.com/dotnet/roslyn/blob/main/docs/wiki/Scripting-API-Samples.md
    /// </remarks>
    internal class CSharpScriptProcessor : ScriptTest.Common.IScriptProcessor
    {
        /// <summary>
        /// スクリプトの状態
        /// </summary>
        private ScriptState<object>? scriptState = null;

        /// <summary>
        /// 新しいインスタンスを構築する
        /// </summary>
        public CSharpScriptProcessor()
        {
        }

        /// <summary>
        /// スクリプトを実行する。
        /// </summary>
        /// <param name="source">スクリプトのソースコード</param>
        /// <remarks>一般的にはEvaluateScriptとかの方が適切のような気がする。</remarks>
        public void Execute(string script)
        {
            if (scriptState is null)
            {
                // スクリプトに渡すオブジェクトはクラスを定義して渡す．．．みたい。
                // Dictionaryとかは使えないのだろうか。
                var globals = new ScriptGlobals()
                {
                    X = 1,
                    Y = 2,
                    Msg = "Hello world!"
                };
                var t = CSharpScript.RunAsync("using System;", globals: globals);
                t.Wait();
                scriptState = t.Result;
            }

            var task = scriptState.ContinueWithAsync(script);
            task.Wait();

            // Note:
            // サンプルだと、 awaitでつないでいく型で書いてあったが、
            // Wait()の場合はscirptStateにtask.Resultを渡してはいけないようだ。
            //scriptState = task.Result;
            if (scriptState.Exception is not null)
            {
                throw scriptState.Exception;
            }
            var ret = scriptState.ReturnValue?.ToString() ?? null;
            if (!string.IsNullOrEmpty(ret))
            {
                Console.WriteLine(ret);
            }
        }

        /// <summary>
        /// エンジンをリセットする。
        /// </summary>
        public void Reset()
        {
            scriptState = null;
        }


    }
}
