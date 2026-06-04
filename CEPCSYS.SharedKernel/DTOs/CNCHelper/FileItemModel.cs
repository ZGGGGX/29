using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEPCSYS.SharedKernel.DTOs.CNCHelper
{
    public class FileItemModel : BindableBase
    {
        private string _fileName;
        private string _filePath;
        private string _fileSize;          // 格式化后的大小，如 "1.23 MB"
        private string _uploadStatus;       // 上传状态文本，如 "等待上传", "上传中", "已完成", "失败"
        private double _uploadProgress;      // 上传进度 0-100
        private bool _isUploading;           // 是否正在上传
        private bool _isUploaded;             // 是否上传成功（可选）

        /// <summary>
        /// 文件名（不含路径）
        /// </summary>
        public string FileName
        {
            get => _fileName;
            set => SetProperty(ref _fileName, value);
        }

        /// <summary>
        /// 本地完整路径
        /// </summary>
        public string FilePath
        {
            get => _filePath;
            set => SetProperty(ref _filePath, value);
        }

        /// <summary>
        /// 格式化后的文件大小（例如 "2.45 MB"）
        /// </summary>
        public string FileSize
        {
            get => _fileSize;
            set => SetProperty(ref _fileSize, value);
        }

        /// <summary>
        /// 当前上传状态（文本）
        /// </summary>
        public string UploadStatus
        {
            get => _uploadStatus;
            set => SetProperty(ref _uploadStatus, value);
        }

        /// <summary>
        /// 上传进度百分比（0-100）
        /// </summary>
        public double UploadProgress
        {
            get => _uploadProgress;
            set => SetProperty(ref _uploadProgress, value);
        }

        /// <summary>
        /// 是否正在上传中（可用于控制UI，如显示进度条）
        /// </summary>
        public bool IsUploading
        {
            get => _isUploading;
            set => SetProperty(ref _isUploading, value);
        }

        /// <summary>
        /// 是否已完成上传（可用于显示对勾图标等）
        /// </summary>
        public bool IsUploaded
        {
            get => _isUploaded;
            set => SetProperty(ref _isUploaded, value);
        }

        // 可选：添加一个构造函数，方便快速创建对象
        public FileItemModel(string filePath)
        {
            FilePath = filePath;
            FileName = System.IO.Path.GetFileName(filePath);
            // 计算文件大小并格式化为 MB/GB 等
            var fileInfo = new System.IO.FileInfo(filePath);
            long length = fileInfo.Length;
            if (length < 1024 * 1024)
                FileSize = $"{length / 1024.0:F2} KB";
            else if (length < 1024 * 1024 * 1024)
                FileSize = $"{length / (1024.0 * 1024.0):F2} MB";
            else
                FileSize = $"{length / (1024.0 * 1024.0 * 1024.0):F2} GB";

            UploadStatus = "等待上传";
        }
    }
}
