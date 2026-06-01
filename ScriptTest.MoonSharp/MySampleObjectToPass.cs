using MoonSharp.Interpreter;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScriptTest.MoonSharp
{
    /// <summary>
    /// スクリプトに渡すオブジェクト
    /// </summary>
    public class MySampleObjectToPass(string name)
    {
        public string Name { get; } = name;

        public void Print()
        {
            Console.WriteLine(Name);
        }
    }
}
