using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PropertyChanged;

namespace BarborShop.Model
{
    [AddINotifyPropertyChangedInterface]
    public class Barbor
    {
        public BarborState State { get; set; } = BarborState.Sleeping;
        [DependsOn(nameof(State))]
        public string BarborStateStr => State.ToString();

    }

    public enum BarborState
    {
        Sleeping,
        Waiting,
        Serving
    }
}
