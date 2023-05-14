using Auth.Domain;
using Buzlink.Common.Domain;
using Buzlink.Extensions;
using Buzlink.Procurement.Domain;
using Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

namespace Buzlink.Procurement.Business
{
    public  class SignatoryController : IValidateAndSaveEntity
    {
        private string CompanyId;
        private IUnitofWork service;
        public SignatoryController(IUnitofWork service)
        {
            this.service = service;
            CompanyId = DataManager.globalInfo.user.Branch.CompanyId;
        } 
        T IValidateAndSaveEntity.ValidateAndSaveEntity<T>(T entity)
        {
            var model = entity as SignatoryEntity;
            model.CompanyId = CompanyId;
            var res = new SignatoryValidator().Validate(model);
            if (res.Errors.Count > 0) throw new System.Exception(res.Errors[0].ErrorMessage, null);
            
            var findName = FindByName(model);
            if (findName != null) throw new System.Exception($"Signatory is already added", null);
            
            model.User = DataManager.globalInfo.user.FullName;
            model.UserId = DataManager.globalInfo.user.Id;
            var main = service.repository.AddOrUpdate(model);
            return  main as T; 
        }

        private SignatoryEntity FindByName(SignatoryEntity  model)
        {
            return service.repository.Where<SignatoryEntity>($"{nameof(SignatoryEntity.SignatoryUserId)}='{model.SignatoryUserId}' and {nameof(SignatoryEntity.TransType)}='{model.TransType.Trim().RSQ()}' and {nameof(SignatoryEntity.CompanyId)}='{CompanyId}'", "", "").FirstOrDefault();
        }

        public IList<SignatoryEntity> Where(string param, string order)
        {
            return service.repository.Where<SignatoryEntity>(param, "", order);
        }

        public IList<SignatoryEntity> FindAll()
        {
            return service.repository.Where<SignatoryEntity>($"{nameof(SignatoryEntity.CompanyId)}='{CompanyId}'", "", $"{nameof(SignatoryEntity.FullName)} asc");
        }

        public SignatoryEntity FindOne(string Id)
        {
            return service.repository.FindOne<SignatoryEntity>(Id, "");
        }

        public List<User> GetUserSignatories(string TransType,string BranchId,bool includeCancelled )
        {
            if (includeCancelled)
            {
                var data = service.repository.Datasource($" SELECT user.* FROM `user` INNER JOIN signatory ON signatoryUserId=user.id  INNER JOIN user_branch ub ON  ub.UserId=user.id  WHERE  transType='{TransType}' AND ub.BranchId='{BranchId}'");
                return data.ToList<User>();
            }
            else
            {
                var data = service.repository.Datasource($" SELECT user.* FROM `user` INNER JOIN signatory ON signatoryUserId=user.id  INNER JOIN user_branch ub ON  ub.UserId=user.id  WHERE  transType='{TransType}' AND ub.BranchId='{BranchId}' and user.status='Active' and signatory.status='Active'");
                return data.ToList<User>();
            }
        }
        public User CanSigned(string TransType, string BranchId, string  userId)
        {
            var data = service.repository.Datasource($" SELECT user.* FROM `user` INNER JOIN signatory ON signatoryUserId=user.id  INNER JOIN user_branch ub ON  ub.UserId=user.id  WHERE  transType='{TransType}' AND ub.BranchId='{BranchId}' and user.status='Active' and signatory.status='Active' and user.id='{userId}'");
            return data.ToList<User>().FirstOrDefault();
        }
    }
}
