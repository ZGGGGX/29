using CEPCSYS.Application;
using CEPCSYS.SharedKernel.DTOs.CNCHelper;
using CEPCSYS.SharedKernel.DTOs.Machine;
using Prism.Commands;
using Prism.Mvvm;
using Prism.Regions;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;

namespace Resistor.WPF.ViewModels.CNCHelper
{
     public class CNCFileManageViewModel : BindableBase
    {
        public IRegionManager _regionManager;




        private ObservableCollection<FileItemModel> _files;
        public ObservableCollection<FileItemModel> Files
        {
            get { return _files; }
            set { SetProperty(ref _files, value); }
        }

        public DelegateCommand<FileItemModel> DownloadCommand { get; private set; }
        public DelegateCommand<FileItemModel> DeleteCommand { get; private set; }
        public DelegateCommand<FileItemModel> UploadCommand { get; private set; }
        public DelegateCommand FileDropCommand { get; private set; }

        #region 文件


        //导入


        //上传


        //删除



        #endregion

        MachineCoreService _CoreService;
        HardwareModule cncModule;
        public CNCFileManageViewModel(IRegionManager regionManager,MachineCoreService CoreService)
        {
            _regionManager = regionManager;
            _CoreService = CoreService;
            cncModule = _CoreService.GetMachineConfig().HardwareModules.FirstOrDefault(x => x.HardwareId == "CNC_001");
            // 初始化示例数据
            Files = new ObservableCollection<FileItemModel>
            {
                //new FileItemModel( "config.json" ),
                //new FileItemModel ("points_housing.csv"),
                //new FileItemModel ("waveform_preset.json" ),
                //new FileItemModel ("path_demo.gcode" ),
                //new FileItemModel ("log_20260310.txt" ),
                // new FileItemModel( "log_2026031.txt" ),
                  //new FileItemModel { FileName = "log_20260312.txt" },
                  // new FileItemModel { FileName = "log_20260313.txt" },
                  //  new FileItemModel { FileName = "log_20260314.txt" },
                  //   new FileItemModel { FileName = "log_20260315.txt" },
                  //    new FileItemModel { FileName = "log_20260316.txt" },
                  //     new FileItemModel { FileName = "log_20260317.txt" },
                  //      new FileItemModel { FileName = "log_20260319.txt" },
                  //       new FileItemModel { FileName = "log_20260319.txt" },
                  //        new FileItemModel { FileName = "log_20260320.txt" },
                  //         new FileItemModel { FileName = "log_20260330.txt" },
                  //          new FileItemModel { FileName = "log_20260340.txt" },
                  //           new FileItemModel { FileName = "log_20260350.txt" }
            };

            DownloadCommand = new DelegateCommand<FileItemModel>(ExecuteDownload);
            DeleteCommand = new DelegateCommand<FileItemModel>(ExecuteDelete);
            UploadCommand = new DelegateCommand<FileItemModel>(ExecuteUpload);
            FileDropImportCommand = new DelegateCommand<DragEventArgs>(OnFileDropImport);
            FileClickImportCommand = new DelegateCommand(OnFileClickImport);
        }

        public DelegateCommand<DragEventArgs> FileDropImportCommand { get; set; }
        public DelegateCommand FileClickImportCommand { get; set; }
        private void OnFileDropImport(DragEventArgs e)
        {
            if (!e.Data.GetDataPresent(DataFormats.FileDrop))
                return;

            string[] files = (string[])e.Data.GetData(DataFormats.FileDrop);
            if (files == null)
            {
                return;
            }

            string filePath = files[0];
            if (File.Exists(filePath))
            {
                FileItemModel fileItemModel = new FileItemModel(filePath);
                Files.Add(fileItemModel);
            }
        }
        private void OnFileClickImport()
        {
            try
            {


                System.Windows.Forms.OpenFileDialog openFileDialog = new System.Windows.Forms.OpenFileDialog();
                //openFileDialog.Filter = "打印文件文件|*.txt;*.nc;*.txt;*.dat;*.ptp|所有文件|*.*";

                openFileDialog.Title = "打开打印文件";
                openFileDialog.Multiselect = false;
                if (openFileDialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                {

                    FileInfo fileInfo = new FileInfo(openFileDialog.FileName);

                    FileItemModel fileItemModel = new FileItemModel(openFileDialog.FileName);
                    //fileItemModel.FileName = fileInfo.Name;

                    Files.Add(fileItemModel);
                }
            }
            catch (Exception)
            {

                throw;
            }
        }




        private async void ExecuteDownload(FileItemModel file)
        {
        
           
        }

        private void ExecuteDelete(FileItemModel file)
        {
            if (MessageBox.Show($"确定删除 {file.FileName} 吗？", "确认", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                Files.Remove(file);
            }
        }

        private async void ExecuteUpload(FileItemModel file)
        {
          
            file.UploadStatus = "正在上传...";
            bool res = await _CoreService._CNCOperationService.UpLoadFile(cncModule.HardwareId, file.FilePath);

            if (res)
            {

                file.UploadStatus = "上传完成";

            }
            else
            {
                file.UploadStatus = "上传失败";
            }
        }

    }
}

