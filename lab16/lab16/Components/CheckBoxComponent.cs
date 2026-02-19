using lab16.Mediator;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab16.Components
{
    public class CheckBoxComponent : Component
    {
        public bool Checked { get; set; }

        public CheckBoxComponent(IMediator mediator) : base(mediator)
        {
        }

        public void Check()
        {
            Checked = !Checked;
            mediator.Notify(this, "check");
        }
    }
}
