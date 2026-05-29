using ScriptTest.Common;
using System.Configuration;
using System.Data;
using System.Windows;

namespace ScriptTest.CSharp
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            var window = new ScriptTest.Common.EditorWindow()
            {
                Title = "ScriptTest(C#)",
                ScriptProcessor = new CSharpScriptProcessor()
            };

            window.Show();
        }
    }

}
