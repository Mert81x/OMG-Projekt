using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OMG_Derici
{
    internal class Controller : IController
    {
        private IModel model;
        private IView view;
        IModel IController.Model { set => model=value; }
        IView IController.View { set => view=value; }

        public Controller() { }

        void IController.gGTBestimmen(int zahl1, int zahl2)
        {
            int rest;
            int ggt;
            if(zahl1<zahl2)
            {
                int temp;
                temp = zahl1;
                zahl1=zahl2;
                zahl2=temp;
            }

            do
            {
                rest = zahl1 % zahl2;
                zahl2 = zahl1;
                zahl1 = rest;
            }while(rest!=0);

            ggt = zahl2;

            view.anzeigen(ggt);
        }
    }
}
