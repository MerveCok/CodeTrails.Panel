using CodeTrails.Business.Abstract;
using CodeTrails.Core.Utilities.Results;
using CodeTrails.DataAccess.Abstract;
using CodeTrails.Entities;
using System.Collections.Generic;

namespace CodeTrails.Business.Concrete
{
    public class SettingManager : ISettingService
    {
        ISettingDal _settingDal;
        public SettingManager(ISettingDal settingDal)
        {
            _settingDal = settingDal;
        }
        public IDataResult<List<Settings>> GetAll()
        {
            return new SuccessDataResult<List<Settings>>(_settingDal.GetAll());
        }
        public IDataResult<Settings> GetById(string section, string key)
        {
            return new SuccessDataResult<Settings>(_settingDal.Get(x => x.Section.Equals(section) && x.Key.Equals(key)));
        }

        public IResult Update(Settings setting)
        {
            _settingDal.Update(setting);
            return new SuccessResult();
        }
        public IResult Add(Settings setting)
        {
            _settingDal.Add(setting);
            return new SuccessResult();
        }

        public IResult Delete(Settings setting)
        {
            _settingDal.Delete(setting);
            return new SuccessResult();
        }

    }
}
