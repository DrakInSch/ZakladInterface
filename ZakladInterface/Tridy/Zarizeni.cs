using System;
using System.Collections.Generic;
using System.Text;

namespace ZakladInterface.Tridy
{
    public class Zarizeni : IZarizeni
    {
        public bool JeZapnuto { get; set; }
         public void Zapni()
        {
            JeZapnuto = true;
        }
        public void Vypni()
        {
            JeZapnuto = false;
        }

        virtual public string Popis()
        {
            return "Toto je obecné zařízení.";
        }
    }
}
