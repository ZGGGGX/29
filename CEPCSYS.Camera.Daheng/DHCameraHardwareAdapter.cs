
using CEPCSYS.Hardware.Core.Interfaces;
using CEPCSYS.SharedKernel.Events;

namespace CEPCSYS.Camera.Daheng
{
    public class DHCameraHardwareAdapter : ICameraHardwareAdapter
    {
        public event EventHandler<FrameCapturedEventArgs> FrameCaptured;
        public event EventHandler<ConnectStatusChangedEventArgs> ConnectStatusChanged;

        public string _hardwareId;
        public string _connectionString;
        public IHardwareLogger _logger;
        public DHCameraHardwareAdapter(string HardwareId, string ConnectionString, IHardwareLogger logger)
        {
            _hardwareId = HardwareId;
            _connectionString = ConnectionString;
            _logger = logger;
        }

        public Task<bool> Connect()
        {
            throw new NotImplementedException();
        }

        public Task<bool> Disconnect()
        {
            throw new NotImplementedException();
        }

        public void Dispose()
        {
            throw new NotImplementedException();
        }

        public bool StartGrabbing(float exposure, float gain)
        {
            throw new NotImplementedException();
        }

        public bool StopGrabbing()
        {
            throw new NotImplementedException();
        }

        internal bool SetExposure(float exposure)
        {
            throw new NotImplementedException();
        }

        internal bool SetGain(float gain)
        {
            throw new NotImplementedException();
        }

        public bool StartRecording()
        {
            throw new NotImplementedException();
        }

        public bool StopRecording()
        {
            throw new NotImplementedException();
        }

        bool ICameraHardwareAdapter.SetGain(float gain)
        {
            return SetGain(gain);
        }

        bool ICameraHardwareAdapter.SetExposure(float exposure)
        {
            return SetExposure(exposure);
        }
    }
}
