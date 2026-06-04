using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using tscmcnet;

namespace CEPCSYS.BusinessService.Interfaces.Hardware
{
    public interface ILaserRangerOperationService
    {
        bool StartMeasure();
        bool SetConfigPeakDetection(PeakDetection peak_Detection);
        bool GetConfigPeakDetection(ref PeakDetection peak_Detection);
        bool SetConfigPeakSelection(PeakSelection peak_Selection);
        bool GetConfigPeakSelection(ref PeakSelection peak_Selection);
        bool GetExposurePeakPosition(ref int[] peakPosBuf);
        bool DarkCalibration(ref DarkReferenceTable dark_ref_table);
        bool DownloadDarkReference(ref DarkReferenceTable dark_ref_table);
        bool SetConfigMeasurementMode(MEASUREMODE measure_mode);
        bool GetConfigMeasurementMode(ref MEASUREMODE measure_mode);
        bool SetDataOutputOn();
        bool SETDataOutputOff();
        bool GetCurrentSensorDataValue(ref double distance, ref double thinkness,
            ref double peak_height, ref double intensity, ref double exptim);
        bool ResetZero();
        bool SetConfigExternalTrigger(ExternalTrigger et);
        bool TransferAllData(ref double[] data, int maxLength);
        bool ResetTimeStamp();
    }
}
