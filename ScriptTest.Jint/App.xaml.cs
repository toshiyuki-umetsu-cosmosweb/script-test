using System.Configuration;
using System.Data;
using System.Windows;

namespace ScriptTest.Jint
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
                ScriptProcessor = new JintScriptProcessor()
            };
            window.Closed += (s, e) =>
            {
                if (window.ScriptProcessor is JintScriptProcessor processor)
                {
                    processor.Dispose();
                }
            };
            window.Show();
        }
    }
}
