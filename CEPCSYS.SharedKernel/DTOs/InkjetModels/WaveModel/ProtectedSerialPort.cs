using System.IO.Ports;

namespace CEPCSYS.SharedKernel.DTOs.InkjetModels.WaveModel
{
    public class ProtectedSerialPort : SerialPort
    {
        public new void Open()
        {
            try
            {
                base.Open();
                GC.SuppressFinalize(BaseStream);
            }
            catch
            {
            }
        }
        public new void Dispose()
        {
            Dispose(true);
        }

        protected override void Dispose(bool disposing)
        {

            try
            {
                GC.ReRegisterForFinalize(BaseStream);
            }
            catch
            {
            }

            base.Dispose(disposing);
        }
    }
}
