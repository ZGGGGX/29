
using CEPCSYS.SharedKernel.DTOs.ErrorModels;
using Prism.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEPCSYS.SharedKernel.Events
{
    public class CommonErrorUpdatedEvent : PubSubEvent<LinkedList<ErrorMessage>>
    {
    }
}
