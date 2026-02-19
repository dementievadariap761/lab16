using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab16.Mediator
{
    public interface IMediator
    {
        void Notify(Components.Component sender, string ev);
    }
}
