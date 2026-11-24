using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using TravelApp.BusinessLogic.Interfaces;
using TravelApp.BusinessLogic.Interfaces.UnitOfWork_Interfaces;
using TravelApp.DataAccess.Data;

namespace TravelApp.DataAccess.UnitOfWork
{
    public class UnitOfWorkFactory : IUnitOfWorkFactory
    {
        private readonly IDbContextFactory<TravelDbContext> _contextFactory;

        public UnitOfWorkFactory(IDbContextFactory<TravelDbContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        public IUnitOfWork Create()
        {
            return new SqlUnitOfWork(_contextFactory);
        }
    }
}
