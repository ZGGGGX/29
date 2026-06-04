

using Prism.Events;
using Prism.Ioc;
using CEPCSYS.SharedKernel.DTOs.ErrorModels;
using CEPCSYS.Data.Core.Interfaces;
using NLog;


namespace CEPCSYS.Data.Service.Services
{
   
    public class CNLog:ICNLog
    {
        //IErrorManagerService _ErrorManagerService { get; set; }
        IEventAggregator _eventAggregator;
        IContainerProvider _containerProvider;
        private static readonly Logger logger = LogManager.GetCurrentClassLogger();
        public CNLog(IContainerProvider containerProvider, IEventAggregator eventAggregator/*, IErrorManagerService _errorManagerService*/) {
            _containerProvider = containerProvider;
            _eventAggregator = eventAggregator;
            //_ErrorManagerService = _errorManagerService;

        }  

        public void Info(string  Message)
        {
            //Console.WriteLine(Message);
            logger.Info(Message);
        }
        public void Debug(string Message)
        {
            Console.WriteLine(Message);
            logger.Debug(Message);
        }
        public void Error(string Message)
        {
            Console.WriteLine(Message);
            logger.Error(Message);
        }

        public void Error(Exception ex)
        {
            //Console.WriteLine(ex.Message.ToString());
            logger.Error(ex.Message);
        }
        public void Error(ErrorMessage error)
        {
            //Console.WriteLine(error.ToString());

            logger.Error(error.Message);
            ////º”»Î¥ÌŒÛ¡¥±Ì
            //_ErrorManagerService.AddSoftErrorToList(error);
            ////_eventAggregator.GetEvent<SoftErrorUpdateEvent>().Publish();
        }

        public void Warn(string Message)
        {
            Console.WriteLine(Message.ToString());
            logger.Warn(Message);
        }

        public void Fatal(string Message)
        {
            Console.WriteLine(Message.ToString());
            logger.Fatal(Message);
        }
    }

}
