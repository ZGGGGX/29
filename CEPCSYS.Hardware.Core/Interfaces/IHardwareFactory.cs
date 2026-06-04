using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEPCSYS.Hardware.Core.Interfaces
{
    public interface IHardwareFactory
    {
        IHardwareAdapter CreateAdapter(string HardwareType, string HardwareId, string ConnectionString);
        IHardwareAdapter GetAdapterById(string hardwareId);
        T GetAdapter<T>(string hardwareId) where T : class, IHardwareAdapter;
        Dictionary<string, IHardwareAdapter> GetHardwareAdapterDict();

        ICameraHardwareAdapter GetCamera(string hardwareId);
        IPLCHardwareAdapter GetPLC(string hardwareId);
        ISensorHardwareAdapter GetSensor(string hardwareId);
        ILaserRangerHardwareAdapter GetLaserRanger(string hardwareId);
        ILedLightHardwareAdapter GetLedLight(string hardwareId);
        IPiezoValveHardwareAdapter GetPiezoValve(string hardwareId);
        ICNCHardwareAdapter GetCNC(string hardwareId);
        IHeatHardwareAdapter GetHeat(string hardwareId);
        IInkjetHardwareAdapter GetInkjet(string hardwareId);
        IUVLightHardwareAdapter GetUVLight(string hardwareId);
        IAmplifierHardwareAdapter GetAmplifier(string hardwareId);
        IGeneratorHardwareAdapter GetGenerator(string hardwareId);
        IAlicatHardwaraAdapter GetAlicat(string hardwareId);
        IOmegaHardwareAdapter GetOmega(string hardwareId);
    }
}
