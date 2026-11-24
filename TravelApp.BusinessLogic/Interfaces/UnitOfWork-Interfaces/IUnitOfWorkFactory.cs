using System;
using System.Collections.Generic;
using System.Text;

namespace TravelApp.BusinessLogic.Interfaces.UnitOfWork_Interfaces
{
    public interface IUnitOfWorkFactory
    {
        IUnitOfWork Create();
    }
}
