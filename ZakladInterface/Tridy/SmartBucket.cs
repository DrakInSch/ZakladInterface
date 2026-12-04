using System;
using System.Collections.Generic;
using System.Text;

namespace ZakladInterface.Tridy
{
    public class SmartBucket : Zarizeni, IZarizeni
    {
        public override string Popis()
        {
            return "Toto je kbelík.";
        }
    }
}
