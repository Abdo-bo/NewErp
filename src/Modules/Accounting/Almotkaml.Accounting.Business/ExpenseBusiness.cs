using Almotkaml.Accounting.Models;
using Almotkaml.Accounting.Repository;

namespace Almotkaml.Accounting.Business
{
    public sealed class ExpenseBusiness : Business, IExpenseBusiness
    {
        public ExpenseBusiness(IUnitOfWork unitOfWork)
        {
            throw new System.NotImplementedException();
        }

        public ExpenseIndexModel Index()
        {
            throw new System.NotImplementedException();
        }

        public void Refresh(ref ExpenseFormModel model)
        {
            throw new System.NotImplementedException();
        }

        public ExpenseFormModel Prepare()
        {
            throw new System.NotImplementedException();
        }

        public bool Create(ref ExpenseFormModel model)
        {
            throw new System.NotImplementedException();
        }

        public ExpenseFormModel Find(long id)
        {
            throw new System.NotImplementedException();
        }

        public bool Edit(long id, ref ExpenseFormModel model)
        {
            throw new System.NotImplementedException();
        }

        public void Delete(long id)
        {
            throw new System.NotImplementedException();
        }
    }
}