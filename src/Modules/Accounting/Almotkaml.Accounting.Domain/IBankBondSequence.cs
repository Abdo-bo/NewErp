namespace Almotkaml.Accounting.Domain
{
    public interface IBankBondSequence
    {
        long BondBeginSequence { get; }
        long BondEndSequence { get; }
        void Set(long begin, long end);
    }
}