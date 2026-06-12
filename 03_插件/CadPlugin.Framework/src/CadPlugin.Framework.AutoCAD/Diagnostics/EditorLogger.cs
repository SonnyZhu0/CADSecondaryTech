using Autodesk.AutoCAD.EditorInput;
using CadPlugin.Framework.Core.Diagnostics;

namespace CadPlugin.Framework.AutoCAD.Diagnostics
{
    public sealed class EditorLogger : IPluginLogger
    {
        private readonly Editor _editor;

        public EditorLogger(Editor editor)
        {
            _editor = editor;
        }

        public void Info(string message)
        {
            _editor.WriteMessage("\n[INFO] " + message);
        }

        public void Warn(string message)
        {
            _editor.WriteMessage("\n[WARN] " + message);
        }

        public void Error(string message)
        {
            _editor.WriteMessage("\n[ERROR] " + message);
        }
    }
}
