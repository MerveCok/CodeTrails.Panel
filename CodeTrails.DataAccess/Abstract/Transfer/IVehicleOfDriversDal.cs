using CodeTrails.Entities.Models;
using CodeTrails.Entities.TransferEntities;
using CodeTrails.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;
using Core.DataAccess;

namespace CodeTrails.DataAccess.Abstract.Transfer
{
    public interface IVehicleOfDriversDal : IEntityRepository<VehicleOfDrivers>
    {
        IQueryable<DriversType> GetTypes(int languageId);
    }
}
