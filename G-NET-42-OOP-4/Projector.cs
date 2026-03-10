using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_42_OOP_4
{
    internal class Projector
    {
        public bool IsOn { get; private set; }
        public void Start() => IsOn = true;
        public void Stop() => IsOn = false;
    }
}
