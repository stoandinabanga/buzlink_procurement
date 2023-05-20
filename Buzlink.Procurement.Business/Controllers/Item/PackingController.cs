using Buzlink.Common.Domain;
using Buzlink.Extensions;
using Buzlink.Procurement.Domain;
using Repository;
using System.Collections.Generic;
using System.Linq;

namespace Buzlink.Procurement.Business
{
    public  class PackingController  : IPackingController
    {
        private string CompanyId;
        private IUnitofWork service;
        public PackingController(IUnitofWork service) : base()
        {
            this.service = service;
            CompanyId = DataManager.globalInfo.user.Branch.CompanyId;
        }

        public string getCode()
        {
            var table = service.repository.GetSchema(new PackingEntity());
            var counter = service.repository.ExecuteScalar($"SELECT  COUNT(DISTINCT {nameof(PackingEntity.UnitCode)})+1 FROM {table} where CompanyId='{CompanyId}'");
            return $"{counter.ToString().PadLeft(6, '0')}";
        }

        T IValidateAndSaveEntity.ValidateAndSaveEntity<T>(T entity)
        {
            var model = entity as PackingEntity;
            model.CompanyId = DataManager.globalInfo.user.Branch.CompanyId;
            if (model.Id == "" && string.IsNullOrWhiteSpace(model.UnitCode))
            {
                model.UnitCode = getCode();
            }

            var res = new PackingValidator().Validate(model);
            if (res.Errors.Count > 0) throw new System.Exception(res.Errors[0].ErrorMessage, null);
            var findCode = FindByCode(model.UnitCode)?.FirstOrDefault();
            if (findCode != null && model.Id != findCode.Id) throw new System.Exception($"{nameof(PackingEntity.UnitCode)} is already exist.", null);

            var checkItem = service.repository.Where<PackingEntity>($"{nameof(PackingEntity.CompanyId)}!='{CompanyId}' and {nameof(PackingEntity.Id)}!='{model.Id}' and {nameof(PackingEntity.ItemId)}='{model.ItemId}' and {nameof(PackingEntity.UoM)}='{model.UoM}'", $"{nameof(PackingEntity.UoM)}", "");
            if (checkItem.Count > 0) throw new System.Exception("UoM is already exist", null);

            return service.repository.AddOrUpdate(entity);

        }
         
        public IList<PackingEntity> Where(string param, string order)
        {
            return service.repository.Where<PackingEntity>(param, "", order);
        }

        public IList<PackingEntity> FindAll()
        {
            return service.repository.Where<PackingEntity>($"{nameof(PackingEntity.CompanyId)}='{CompanyId}'", $"", "");
        }
        public IList<PackingEntity> FindAllActive()
        {
            return FindAll();
        }

        public PackingEntity FindOne(string Id)
        {
            return service.repository.FindOne<PackingEntity>(  Id, "");
        }
        public IList<PackingEntity> FindDetail(string mainId)
        {
            return service.repository.Where<PackingEntity>($"{nameof(PackingEntity.ItemId)}='{mainId}' and status='Active'", "", "");
        }
        public  void  SetIsShowFalse(string itemId)
        {
            var schema = service.repository.GetSchema(new PackingEntity());
            service.repository.ExecuteQuery($"update {schema} set {nameof(PackingEntity.IsShow)}='False' where {nameof(PackingEntity.ItemId)}='{itemId}'");
        }

        protected  internal List<PackingEntity> FindUnitCode(string code)
        {
            //called from the ItemController
            return FindByCode(code);
        }

        private List<PackingEntity> FindByCode(string code)
        {
            return service.repository.Where<PackingEntity>($"{nameof(PackingEntity.UnitCode)}='{code.Trim().RSQ()}' and {nameof(PackingEntity.CompanyId)}='{CompanyId}'", "", "");
        }
    }
}
