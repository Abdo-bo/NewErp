using Almotkaml.Business;
using Almotkaml.HR.Models;
using System.Collections.Generic;
using Almotkaml.HR.Resources;

namespace Almotkaml.HR.Abstraction
{
    public interface IAjaxBusiness //: ISimpleBusiness<AjaxModel, int>
    {
        AjaxModel Create();
    }
}