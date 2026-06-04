using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using tscmcnet;

namespace CEPCSYS.Hardware.Core.Interfaces
{
    public interface ILaserRangerHardwareAdapter:IHardwareAdapter
    {

        ERRCODE SetConfigPeakDetection(PeakDetection peak_Detection);
        ERRCODE GetConfigPeakDetection(ref PeakDetection peak_Detection);
        ERRCODE SetConfigPeakSelection(PeakSelection peak_Selection);
        ERRCODE GetConfigPeakSelection(ref PeakSelection peak_Selection);
        ERRCODE GetExposurePeakPosition(ref int[] peakPosBuf);
        ERRCODE SetConfigMeasurementMode(MEASUREMODE measure_mode);
        ERRCODE GetConfigMeasurementMode(ref MEASUREMODE measure_mode);
        ERRCODE SetDataOutputOn();
        ERRCODE SETDataOutputOff();
        ERRCODE GetCurrentSensorDataValue(ref double distance, ref double thinkness, ref double peak_height, ref double intensity, ref double exptim);
        ERRCODE SetZero();
        ERRCODE SetConfigExternalTrigger(ExternalTrigger et);
        ERRCODE TransferAllData(ref double[] data, int maxLength);
        

    }
}
