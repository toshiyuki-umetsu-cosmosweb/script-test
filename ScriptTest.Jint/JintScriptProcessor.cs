using System;
using System.Collections.Generic;
using System.Text;
using Jint;

namespace ScriptTest.Jint
{
    internal sealed class JintScriptProcessor : ScriptTest.Common.IScriptProcessor, IDisposable
    {
        private Engine? engine = null;

        /// <summary>
        /// ファイナライザ
        /// </summary>
        ~JintScriptProcessor() => Dispose(false);

        /// <summary>
        /// オブジェクトのリソースを破棄する
        /// </summary>
        /// <param name="disposing"></param>
        private void Dispose(bool disposing)
        {
            if (disposing)
            {
                engine?.Dispose();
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
        /// スクリプトを実行する。
        /// </summary>
        /// <param name="script">スクリプト</param>
        public void Execute(string script)
        {
            if (engine is null)
            {
                var options = new Options();
                
                engine = new Engine(options);
                engine.SetValue("log", new Action<object>(Console.WriteLine));

                engine.SetValue("X", 3);
                engine.SetValue("Y", 4);
                engine.SetValue("Msg", "Hello World!");
                engine.SetValue("PassObject",
                    new ScriptTest.Common.SampleObjectToPass("Created at out of script."));
            }

#if false
            // 結果がいらない場合
            engine.Execute(script);
#else
            // 結果を使用したい場合
            var ret = engine.Evaluate(script).ToObject()?.ToString() ?? null;
            if (!string.IsNullOrEmpty(ret))
            {
                Console.WriteLine(ret);
            }
#endif
        }

        /// <summary>
        /// リセットする
        /// </summary>
        public void Reset()
        {
            engine?.Dispose();
            engine = null;
        }
    }
}
