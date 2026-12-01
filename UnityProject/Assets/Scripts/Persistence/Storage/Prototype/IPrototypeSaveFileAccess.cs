namespace DoomInc.Prototype
{
    public interface IPrototypeSaveFileAccess
    {
        bool Exists(string path);
        string Read(string path);
        void CreateDirectory(string path);
        void WriteDurable(string path, string text);
        void Commit(string pending, string current, string backup);
    }
}
