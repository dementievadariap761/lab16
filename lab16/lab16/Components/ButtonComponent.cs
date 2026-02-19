using lab16.Mediator;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab16.Components
{
    public class ButtonComponent : Component
    {
        public ButtonComponent(IMediator mediator) : base(mediator)
        {
        }
    }
}
