using CodeTrails.Entities;
using CodeTrails.Entities.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodeTrails.DataAccess.Abstract
{
    public interface IAgencyDal
    {
        void Add(Agency agency);
        void Delete(int id);
        List<Agency> GetAgencies(bool isSupplier);
        Agency GetAgency(int id);
        AgencyViewModel GetAgencyModel(int id);
        void Update(AgencyViewModel agency);
        void SettingsAdd(Agency agency, string path);
    }
}
