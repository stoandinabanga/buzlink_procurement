using Autofac;
using System.IO;
using System.Linq;
using Repository;
using Buzlink.HR.Business.Controllers;
using JDAO2;
using Buzlink.HR.InfrastructureJDAO;

namespace Buzlink.HR.UI
{
    internal  class RegisterDependencyModule:  Module
    {
        protected override void Load(ContainerBuilder builder)
        {
            // Scan an assembly for components
        
            //string filepath = Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\" + "Buzlink.HR.Business.dll";
            //var asm = System.Reflection.Assembly.LoadFile(filepath);

            //builder.RegisterAssemblyTypes(asm)
            //    .Where(x => x.Namespace.Contains("Business") && x.Name.Contains("Controller"))
            //    .AsSelf()
            //    .InstancePerDependency();
             

            //string filepath2 = Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\" + "Buzlink.HR.Infrastructure.dll";
            //var asm2 = System.Reflection.Assembly.LoadFile(filepath2);
            //builder.RegisterAssemblyTypes(asm2)
            //    .Where(x=>x.Namespace.Contains("Infrastructure") &&  x.Name.Contains("Service"))
            //    .As(x=>x.GetInterfaces().FirstOrDefault(i=>i.Name=="I" + x.Name)).InstancePerDependency();

            // builder.RegisterAssemblyTypes(typeof(Repository).Assembly)
            //.Where(t => t.Name.EndsWith("Repository"))
            //.AsImplementedInterfaces()
            //.InstancePerRequest();
            //controller=new DepartmentController(new Infrastructure.UnitofWork<Department>(new Infrastructure.UCommand()));
            //builder.RegisterBuildCallback(c => c.Resolve<UnitofWork>());
            //builder.RegisterType<GenericController>().AsSelf().InstancePerLifetimeScope();

            builder.RegisterType<UnitofWork>()   
                .As<IUnitofWork>()
                .InstancePerLifetimeScope();

            builder.RegisterType<HRContext>().AsSelf() 
                .As<MysqlContext>()
                .WithParameter(new TypedParameter(typeof(bool),  true))
                .InstancePerLifetimeScope();

             //builder.RegisterType<HRContext>().AsSelf().As<DbContext>().InstancePerLifetimeScope();
            //builder.Register<SDKHelper.DeviceLoger>(context =>
            //{
            //    var validator = context.Resolve<DeviceManager>();
            //    return validator.ShowLogs;
            //});

            //builder.RegisterSource(new AnyConcreteTypeNotAlreadyRegisteredSource());
            //builder.RegisterType<Infrastructure.Repository<Repository.IEntity>>().As<Repository.IRepository<Repository.IEntity>>();

            //builder.RegisterType<Biometric>()
            //    .As<IReader>()
            //    .Keyed<IReader>("bio"); 
            //builder.RegisterType<Facial>()
            //    .As<IReader>()
            //    .Keyed<IReader>("facial");    
            //builder.RegisterType<Database>()
            //    .As<IReader>()
            //    .Keyed<IReader>("database");


            #region "manual"
            //builder.RegisterType<AllowanceService>().As<IAllowanceService>();
            //builder.RegisterType<AllowanceController>().AsSelf();

            #endregion
            base.Load(builder);
        }
    }
}
