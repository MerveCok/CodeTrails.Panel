using CodeTrails.Entities;
using CodeTrails.Entities.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodeTrails.DataAccess.Abstract
{
    public interface ICurrencyDal
    {
       
        List<Currency> GetAll();
       
    }
}
