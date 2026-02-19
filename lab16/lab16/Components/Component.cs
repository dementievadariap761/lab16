using lab16.Mediator;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab16.Components
{
    public abstract class Component
    {
        protected IMediator mediator;

        public Component(IMediator mediator)
        {
            this.mediator = mediator;
        }

        public void SetMediator(IMediator mediator)
        {
            this.mediator = mediator;
        }

        public virtual void Click()
        {
            mediator.Notify(this, "click");
        }

        public virtual void KeyPress()
        {
            mediator.Notify(this, "keypress");
        }
    }
}
