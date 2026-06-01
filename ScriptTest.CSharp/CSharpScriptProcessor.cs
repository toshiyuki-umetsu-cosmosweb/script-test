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
                scriptState = CreateScriptInstance();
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

            // 結果は task.Result 経由で取得する。
            var ret = task.Result.ReturnValue?.ToString() ?? null;
            if (!string.IsNullOrEmpty(ret))
            {
                Console.WriteLine(ret);
            }
        }

        private ScriptState<object> CreateScriptInstance()
        {
            // スクリプトに渡すオブジェクトはクラスを定義して渡す．．．みたい。
            // Dictionaryとかは使えないみたい。
#if true
            var globals = new ScriptGlobals()
            {
                X = 1,
                Y = 2,
                Msg = "Hello world!"
            };
#else
                // 以下はダメ。このやり方では渡せない。
                var globals = new Dictionary<string, object>()
                {
                    ["X"] = 1,
                    ["Y"] = 2,
                    ["Msg"] = "Hello world!"
                };
#endif
            var options = ScriptOptions.Default
                .AddImports(new[] { "System" });
            var t = CSharpScript.RunAsync("", options, globals);
            t.Wait();
            return t.Result;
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
