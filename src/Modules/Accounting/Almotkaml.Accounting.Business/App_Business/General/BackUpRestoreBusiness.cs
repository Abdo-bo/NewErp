using Almotkaml.Accounting.Abstraction;

namespace Almotkaml.Accounting.Business.App_Business.General
{
    public sealed class BackUpRestoreBusiness : Business, IBackUpRestoreBusiness
    {
        internal BackUpRestoreBusiness(Accounting accounting)
            : base(accounting)
        {
        }

        public void Prepare()
        {

        }

        public bool BackUp(string path)
        {
            return UnitOfWork.BackUp(path);
        }

        public bool Restore(string path)
        {
            return false;

            //if (UnitOfWork.Restore(path))
            //    return "Succeed";

            //return "Failed";
        }
    }
}