using lab16.Mediator;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab16.Components
{
    public class TextBoxComponent : Component
    {
        public string Text { get; set; }

        public TextBoxComponent(IMediator mediator) : base(mediator)
        {
        }
    }
}
