using System.IO;
using System.Text;
namespace DoomInc.Prototype
{
    public sealed class PrototypeSaveFileAccess : IPrototypeSaveFileAccess
    {
        public bool Exists(string path) => File.Exists(path);
        public string Read(string path) => File.ReadAllText(path, Encoding.UTF8);
        public void CreateDirectory(string path) => Directory.CreateDirectory(path);
        public void WriteDurable(string path, string text)
        {
            byte[] bytes = new UTF8Encoding(false).GetBytes(text);
            using (var stream = new FileStream(path, FileMode.Create, FileAccess.Write, FileShare.None)) { stream.Write(bytes, 0, bytes.Length); stream.Flush(true); }
        }
        public void Commit(string pending, string current, string backup)
        { if (File.Exists(current)) File.Replace(pending, current, backup); else File.Move(pending, current); }
    }
}
