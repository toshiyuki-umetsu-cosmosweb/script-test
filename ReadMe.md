# script-test

C# から簡単に組み込めそうなスクリプトを試したやつ。

以下のようなのがあるらしい。

* IronPython (Python)
  [https://github.com/IronLanguages/ironpython3](https://github.com/IronLanguages/ironpython3)
* MoonSharp(Lua)  
  [https://github.com/moonsharp-devs/moonsharp](https://github.com/moonsharp-devs/moonsharp)
* Roslyn (C# Script / VB?)  
  [https://github.com/dotnet/roslyn](https://github.com/dotnet/roslyn)
  NuGetで入れるときは、Microsoft.CodeAnalysis.CSharp.Scriptingを入れる。  
  スクリプトのサンプルは下記参照  
  [https://github.com/dotnet/roslyn/blob/main/docs/wiki/Scripting-API-Samples.md](https://github.com/dotnet/roslyn/blob/main/docs/wiki/Scripting-API-Samples.md)
  v5.3.0で試してみた

* Jint (JavaScript)  
  [https://github.com/sebastienros/jint](https://github.com/sebastienros/jint)
  

## 各プロジェクトについて

### ScriptTest.Common

共通に使うクラスライブラリ。
毎回ウィンドウデザインとかやってられん。

### ScriptTestNone

自前で適当なエンジンを実装して、ScriptTest.Commonが動作するか試すプロジェクト。

## ScriptTest.CSharp

Roslyn (C# Script) を試したプロジェクト。
v.5.3.0で試した。

* 初回のインスタンス生成時は2秒ちょいかかる。
* Scriptインスタンスの生成時は500ミリ秒程度かかる。
* 何もしない空のスクリプトの場合3msec～5msec、まれに20msecを超える場合があった。
  →使い方が悪いかも。もう少し低レベルなやつ使うべき？
    機能豊富で構文解析とか大変だから、その分時間がかかってしまうのかも。

コンパイルしたインスタンスを保持して実行しているわけではないので、十分早いと思う。
Console.Outとか実行側と共有できたりしたので、何でもできるが、その場合セキュリティ的に問題が起きる。
上手いこと制限をかける必要があると思う。

## ScriptTest.Python

IronPython (Python) を試したプロジェクト。
v3.4.2で試した。

* 初回のインスタンス生成時は1秒ちょいかかる。
* リセット(Scope)の再生成はほとんど時間がかかっていない。
* 速度は思っていたより速い。空のスクリプトは1msec以下で返ってくる。


## ScriptTest.Lua

MoonSharp (Lua) を試したプロジェクト。

* 使い方はコレを見ると良い
  [https://github.com/moonsharp-devs/moonsharp/tree/master/src/Tutorial/Tutorials](https://github.com/moonsharp-devs/moonsharp/tree/master/src/Tutorial/Tutorials)
* LuaDebuggerなるものもあるらしい。
  つまり、デバッグするための環境を整えるのも比較的容易にできると言うこと。
* 早い。
* ただ、Lua言語よくわからん。使いこなすには情報収集が必要。  
  Lua公式サイト  
  [https://www.lua.org/](https://www.lua.org/)  
  公式リファレンス  
  [https://www.lua.org/manual/5.4/](https://www.lua.org/manual/5.4/)
* Msg.ToString()を呼び出すとエラーになる。オブジェクトは渡せないか、C#のstringは文字列に変換されてまうのかも。

## ScriptTest.Jint

Jint (JavaScript) を試したプロジェクト。

* 初回のインスタンス作成時のみ750ミリ秒ちょっとかかる。
  以降は空のスクリプトであれば1msec以下で返ってくる。
* logとかの標準関数はなさそう。公式サンプルでは、
  自前でlogをConsole.WriteLineにディスパッチする関数を定義して渡している。
* Execute()とEvaluate()の2種類のインターフェースがある。  
  Execute()はチェイン構造で呼び出すためのインターフェイスで、
  Evaluate()は結果を返すやつ。
  ソースを見たところ、Evaluate()はExecute()を呼び出し、
  返ってきたEngineのインスタンスの_completionValueを返している。
  _completionValueはprivateなフィールドなので、結果を使うような処理の場合、
  Evaluate()を呼び出すことになりそう。
* AllowClr()で許可されたアセンブリのみアクセスできるみたい。

