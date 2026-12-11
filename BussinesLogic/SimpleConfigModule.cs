using BussinesLogic.Classes;
using BussinesLogic.Interfaces;
using DataAccessLayer;
using Model;
using Ninject;
using Ninject.Modules;
using Shared;
using System.Configuration;

namespace BussinesLogic
{
    /// <summary>
    /// IoC container? config for Ninject
    /// </summary>
    public class SimpleConfigModule : NinjectModule
    {
        public static string RepositoryType;
        public override void Load()
        {
            // Repository bind
            string repositoryType = ConfigurationManager.AppSettings["RepositoryType"] ?? "dapper";
            switch (repositoryType.ToLower().Trim())
            {
                case "d":
                case "dapper":
                    Bind<IRepository<MinecraftMod>>().To<DapperRepository>().InSingletonScope();
                    RepositoryType = "DapperRepository";
                    break;

                case "e":
                case "entity":
                default:
                    RepositoryType = "EntityRepository";
                    Bind<IRepository<MinecraftMod>>().To<EntityRepository>().InSingletonScope();
                    break;
            }

            // ModDatabase bind
            Bind<IBasicModDatabase>().To<BasicModDatabase>().InSingletonScope();
            Bind<IModDatabaseBanManager>().To<ModDatabaseBanManager>().InSingletonScope();
            Bind<IModDatabaseCRUDManager>().To<ModDatabaseCRUDManager>().InSingletonScope();
            Bind<IModDatabaseMinecraftVersionManager>().To<ModDatabaseMinecraftVersionManager>().InSingletonScope();
            Bind<IModDatabaseModListManager>().To<ModDatabaseModListManager>().InSingletonScope();
            Bind<IModDatabaseTagManager>().To<ModDatabaseTagManager>().InSingletonScope();
            Bind<IModDatabase>().To<ModDatabase>().InSingletonScope();

            // MVP bind
            Bind <IModel>().To<ModModel>().InSingletonScope();
        }
    }
}
