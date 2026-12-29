using DAL;
using DAL.Json;
using DAL.Postgres;
using Model.Services;
using Ninject;
using Ninject.Modules;
using Presentation;
using Shared.DALInterfaces.UnitOfWork;
using Shared.DomainObjectInterfaces;
using Shared.Services;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using WpfView.ViewManager;
namespace StartUp
{
    public class AppNinjectModule : NinjectModule
    {
        public override void Load()
        {
            Bind<IDomainFactory>().To<DomainFactory>().InSingletonScope();
            string jsonPath = Path.Combine(AppContext.BaseDirectory, "Data", "employees.json");
            string pgConnString = "Host=localhost;Port=5432;Database=employees_db;Username=postgres;Password=6752";
            Bind<IStorageProvider>().ToMethod(ctx => new JsonStorageProvider(jsonPath, ctx.Kernel.Get<IDomainFactory>())).InSingletonScope();
            Bind<IStorageProvider>().ToMethod(ctx => new PostgresStorageProvider(pgConnString, ctx.Kernel.Get<IDomainFactory>())).InSingletonScope();
            Bind<IUnitOfWork>().To<UnitOfWork>().InSingletonScope();
            Bind<IEmployeeService>().To<EmployeeService>().InSingletonScope();
            Bind<MainViewModel>().ToSelf().InSingletonScope();
            Bind<IViewManager>().To<ViewManager>().InSingletonScope();
            Bind<ConsoleView.ConsoleView>().ToSelf().InSingletonScope();
        }
    }
}
