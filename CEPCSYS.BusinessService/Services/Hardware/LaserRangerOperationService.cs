using CEPCSYS.BusinessService.Interfaces.Hardware;
using CEPCSYS.Hardware.Core.Interfaces;
using Prism.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using tscmcnet;

namespace CEPCSYS.BusinessService.Services.Hardware
{
    public class LaserRangerOperationService : ILaserRangerOperationService
    {

        IHardwareFactory _hardwareFactory;
        public IEventAggregator _eventAggregator;
        public LaserRangerOperationService(IHardwareFactory hardwareFactory, IEventAggregator eventAggregator)
        {
            _hardwareFactory = hardwareFactory;
            _eventAggregator = eventAggregator;
        }

        public bool DarkCalibration(ref DarkReferenceTable dark_ref_table)
        {
            throw new NotImplementedException();
        }

        public bool DownloadDarkReference(ref DarkReferenceTable dark_ref_table)
        {
            throw new NotImplementedException();
        }

        public bool GetConfigMeasurementMode(ref MEASUREMODE measure_mode)
        {
            throw new NotImplementedException();
        }

        public bool GetConfigPeakDetection(ref PeakDetection peak_Detection)
        {
            throw new NotImplementedException();
        }

        public bool GetConfigPeakSelection(ref PeakSelection peak_Selection)
        {
            throw new NotImplementedException();
        }

        public bool GetCurrentSensorDataValue(ref double distance, ref double thinkness, ref double peak_height, ref double intensity, ref double exptim)
        {
            throw new NotImplementedException();
        }

        public bool GetExposurePeakPosition(ref int[] peakPosBuf)
        {
            throw new NotImplementedException();
        }

        public bool ResetTimeStamp()
        {
            throw new NotImplementedException();
        }

        public bool ResetZero()
        {
            throw new NotImplementedException();
        }

        public bool SetConfigExternalTrigger(ExternalTrigger et)
        {
            throw new NotImplementedException();
        }

        public bool SetConfigMeasurementMode(MEASUREMODE measure_mode)
        {
            throw new NotImplementedException();
        }

        public bool SetConfigPeakDetection(PeakDetection peak_Detection)
        {
            throw new NotImplementedException();
        }

        public bool SetConfigPeakSelection(PeakSelection peak_Selection)
        {
            throw new NotImplementedException();
        }

        public bool SETDataOutputOff()
        {
            throw new NotImplementedException();
        }

        public bool SetDataOutputOn()
        {
            throw new NotImplementedException();
        }

        public bool StartMeasure()
        {
            throw new NotImplementedException();
        }

        public bool TransferAllData(ref double[] data, int maxLength)
        {
            throw new NotImplementedException();
        }
    }
}
