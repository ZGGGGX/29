using Resistor.WPF.ViewModels.Visions.Cameras;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Resistor.WPF.Services.CameraFactory
{
    public interface ICameraViewModelFactory
    {

        DynamicCameraViewModel GetOrCreateCameraViewModel(string hardwareId);
    }
}
