using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kitap_Listele
{
    internal class Kitap
    {
        int id;
        string yazar;
        string ad;

        public int ID
        {
            get { return id; }
            set { id = value; }
        }
        public string ADI
        {
            get { return ad; }
            set {  ad = value; }
        }
        public string YAZAR
        {
            get { return yazar; }
            set { yazar = value; }
        }
    }
}
