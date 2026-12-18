namespace Almotkaml.Accounting.Domain
{
    public interface ICloseable
    {
        void Reopen(out long? entryToRemove);
        void Close(int entryNumber);
        bool IsClosed { get; }
    }
}