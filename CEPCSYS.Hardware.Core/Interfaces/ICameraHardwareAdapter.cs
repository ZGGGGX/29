
using CEPCSYS.SharedKernel.Events;


namespace CEPCSYS.Hardware.Core.Interfaces
{
    public interface ICameraHardwareAdapter:IHardwareAdapter
    {

        // 事件声明（在接口中）
        event EventHandler<FrameCapturedEventArgs> FrameCaptured;
        //event EventHandler<CameraStateChangedEventArgs> StateChanged;


        bool StartGrabbing(float exposure, float gain);
        bool StopGrabbing();

        bool StartRecording();
        bool StopRecording();

        bool SetGain(float gain);
        bool SetExposure(float exposure);
    }

    public interface IROICapable
    {
        Task<bool> SetRoi();
    }

}
