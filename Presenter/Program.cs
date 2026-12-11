using BussinesLogic;
using BussinesLogic.Classes;
using DataAccessLayer;
using Model;
using Ninject;
using Shared;
using System.Configuration;
using System.Data.Entity;

namespace Presenter
{
    // d, e
    //
    class Program
    {
        static IKernel ninjectKernel = new StandardKernel(new SimpleConfigModule());
        static IModel model = ninjectKernel.Get<IModel>();

        [STAThread]
        static void Main(string[] args)
        {
            string viewType = ConfigurationManager.AppSettings["ViewType"] ?? "console";

            Presenter presenter;

            switch (viewType)
            {
                case "w":
                case "winforms":
                    presenter = new Presenter(model, new View_WinForms.MainForm());
                    break;

                case "c":
                case "console":
                default:
                    presenter = new Presenter(model, new View_Console.ConsoleApp());
                    break;
            }

            presenter.Start();
        }
    }
}