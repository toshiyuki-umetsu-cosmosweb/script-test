using System;
using System.Collections.Generic;
using System.Text;

namespace ScriptTest.Common
{
    /// <summary>
    /// スクリプトに渡すオブジェクトのクラス。
    /// </summary>
    public class SampleObjectToPass(string name)
    {
        /// <summary>
        /// 名前
        /// </summary>
        public string Name { get; } = name;

        /// <summary>
        /// 名前を出力する
        /// </summary>
        public void Print()
        {
            Console.WriteLine(Name);
        }
    }
}
