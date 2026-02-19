namespace OMG_Derici
{
    internal interface IView
    {
        IModel Model {set;}
        IController Controller {set;}
        void anzeigen(int ggt);
    }
}