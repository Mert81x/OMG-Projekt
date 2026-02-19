using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OMG_Derici
{
    internal static class Program
    
    {
        /// <summary>
        // Der Haupteinstiegspunkt für die Anwendung.
        /// </summary>
        /// 
        private static IModel model;
        private static IView view;
        private static IController controller;
        
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            model = new Model();
            view = new View();
            controller = new Controller();

            view.Controller=controller;
            //view.Model = model;

            controller.View = view;
            //controller.Model=model;

            //model.View = view;
            //model.Controller = controller;


            Application.Run((Form)view);
        }
    }
}
