using ScriptTest.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScriptTestNone
{
    internal class MyScriptProcessor : IScriptProcessor
    {
        /// <summary>
        /// スクリプトを実行する。
        /// </summary>
        /// <param name="source">実行するスクリプトのソース</param>
        /// <exception cref="InvalidOperationException"></exception>
        public void Execute(string source)
        {
            var lines = source.Split('\n');
            foreach (var line in lines)
            {
                var tokens = line.Split(new char[] { ' ' }, 2);
                if ((tokens.Length >= 1) && !string.IsNullOrWhiteSpace(tokens[0]))
                {
                    var cmd = tokens[0];
                    var arg = (tokens.Length >= 2) ? tokens[1] : string.Empty;
                    switch (cmd.ToLower())
                    {
                        case "print":
                            Console.WriteLine(arg);
                            break;
                        case "wait":
                            Thread.Sleep(int.Parse(arg));
                            break;
                        case "help":
                            Console.WriteLine("My script. Version.1.0.0");
                            Console.WriteLine("    command$ args...");
                            Console.WriteLine("  print text... : Print text");
                            Console.WriteLine("  wait msec : Wait");
                            Console.WriteLine("  help : Print this message.");
                            break;
                        default:
                            throw new InvalidOperationException($"Unknown command: {cmd}");
                    }
                }
            }
        }

        /// <summary>
        /// リセットする
        /// </summary>
        public void Reset() { }
    }
}
