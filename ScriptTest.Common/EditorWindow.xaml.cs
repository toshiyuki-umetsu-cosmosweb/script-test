using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace ScriptTest.Common
{
    /// <summary>
    /// EditorWindow
    /// </summary>
    /// <remarks>面倒なので、MVVMでなくコードビハインドでサクッと実装</remarks>
    public partial class EditorWindow : Window
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public EditorWindow()
        {
            InitializeComponent();

            try
            {
                var sri = Application.GetResourceStream(
                    new Uri("pack://application:,,,/DefaultScript.txt"));
                if (sri is not null)
                {
                    using var reader = new System.IO.StreamReader(sri.Stream);
                    textBoxEditor.Text = reader.ReadToEnd();
                }
            }
            catch
            {
                Console.WriteLine("DefaultScript.txt not found on Resource.");

            }
        }

        /// <summary>
        /// スクリプトプロセッサ
        /// </summary>
        public IScriptProcessor? ScriptProcessor { get; set; }

        /// <summary>
        /// Runボタンがクリックされたときの処理を行う。
        /// </summary>
        /// <param name="sender">送信元オブジェクト</param>
        /// <param name="e">イベントデータ</param>
        private async void ButtonRun_Click(object sender, RoutedEventArgs e)
        {
            buttonRun.IsEnabled = false;
            buttonReset.IsEnabled = false;
            textBoxEditor.IsEnabled = false;
            labelExecuteTime.Content = string.Empty;

            var originalOut = Console.Out;
            var sw = new System.Diagnostics.Stopwatch();
            try
            {
                var customWriter = new CustomWriter(PrintLog);
                Console.SetOut(customWriter);
                Console.SetError(customWriter);

                var script = this.textBoxEditor.Text;
                await Task.Run(() =>
                {
                    sw.Start();
                    ScriptProcessor?.Execute(script);
                    sw.Stop();
                });
                var elapsed = sw.Elapsed;
                if (elapsed.TotalSeconds >= 1)
                {
                    labelExecuteTime.Content = $"{elapsed.TotalSeconds} secs.";
                }
                else
                {
                    labelExecuteTime.Content = $"{elapsed.Milliseconds} msecs.";
                }
            }
            catch (Exception ex)
            {
                PrintLog(ex.StackTrace);
                PrintLog(ex.Message);
            }
            Console.SetOut(originalOut);
            buttonRun.IsEnabled = true;
            buttonReset.IsEnabled = true;
            textBoxEditor.IsEnabled = true;
        }

        /// <summary>
        /// Clear Logボタンがクリックされたときの処理を行う。
        /// </summary>
        /// <param name="sender">送信元オブジェクト</param>
        /// <param name="e">イベントデータ</param>
        private void ButtonClearLog_Click(object sender, RoutedEventArgs e)
        {
            textBoxLog.Clear();
        }

        /// <summary>
        /// Resetボタンがクリックされたときの処理を行う。
        /// </summary>
        /// <param name="sender">送信元オブジェクト</param>
        /// <param name="e">イベントデータ</param>
        private void ButtonReset_Click(object? sender, RoutedEventArgs e)
        {
            ScriptProcessor?.Reset();
            textBoxLog.Clear();
            labelExecuteTime.Content = string.Empty;
        }

        /// <summary>
        /// ログを出力する
        /// </summary>
        /// <param name="log">ログメッセージ</param>
        private void PrintLog(string? log)
        {
            if (string.IsNullOrEmpty(log))
            {
                return;
            }

            if (Dispatcher.CheckAccess())
            {
                textBoxLog.AppendText(log);
            }
            else
            {
                Dispatcher.Invoke(() => textBoxLog.AppendText(log));
            }
        }
    }
}
