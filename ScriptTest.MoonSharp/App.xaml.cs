
using System.Configuration;
using System.Data;
using System.Windows;

namespace ScriptTest.MoonSharp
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
                ScriptProcessor = new MoonSharpScriptProcessor()
            };
            window.Closed += (s, e) =>
            {
                if (window.ScriptProcessor is MoonSharpScriptProcessor processor)
                {
                    processor.Dispose();
                }
            };
            window.Show();
        }
    }

}
