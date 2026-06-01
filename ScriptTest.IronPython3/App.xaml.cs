using System.Configuration;
using System.Data;
using System.Windows;

namespace ScriptTest.IronPython3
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
                Title = "ScriptTest(IronPython)",
                ScriptProcessor = new IronPythonScriptProcessor()
            };
            window.Closed += (s, e) =>
            {
                if (window.ScriptProcessor is IronPythonScriptProcessor processor)
                {
                    processor.Dispose();
                }
            };

            window.Show();
        }
    }

}
