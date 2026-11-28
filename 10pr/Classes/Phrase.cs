using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _10pr.Classes
{
    public class Phrase
    {
        public string _Phraze {  get; set; }
        public string Src { get; set; }

        public Phrase(string Phraze, string Src)
        {
            this._Phraze = Phraze;
            this.Src = Src;
        }
    }
}
