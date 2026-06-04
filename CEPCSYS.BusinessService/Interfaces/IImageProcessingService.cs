using OpenCvSharp;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;

namespace CEPCSYS.BusinessService.Interfaces
{
    /// <summary>
    /// 图像处理聚合服务接口，提供所有图像处理功能。
    /// </summary>
    public interface IImageProcessingService
    {
        // ---------- ROI 选择 ----------
        Task<Rect?> SelectROIAsync(Mat image);

        // ---------- 图像预处理 ----------
        Mat ConvertToGray(Mat src);
        Mat GaussianBlur(Mat src, double sigma = 1.0);
        Mat MedianBlur(Mat src, int kernelSize = 3);
        Mat BilateralFilter(Mat src, int d = 9, double sigmaColor = 75, double sigmaSpace = 75);
        Mat ContrastEnhancement(Mat src, double contrast);
        Mat HistogramEqualization(Mat src);
        Mat AdjustBrightness(Mat src, int brightness);
        Mat GammaCorrection(Mat src, double gamma);
        Mat RotateImage(Mat src, double angle);
        Mat ScaleImage(Mat src, double scaleX, double scaleY);

        // ---------- 阈值分割 ----------
        Mat GlobalThreshold(Mat src, int threshold);
        Mat OtsuThreshold(Mat src, bool invert = false);
        Mat AdaptiveThreshold(Mat src, AdaptiveThresholdTypes method = AdaptiveThresholdTypes.MeanC, ThresholdTypes thresholdType = ThresholdTypes.Binary, int blockSize = 15, double c = 10);
        Mat CannyEdgeDetection(Mat src, double threshold1 = 50, double threshold2 = 150, int apertureSize = 3);

        // ---------- 形态学操作 ----------
        Mat Erode(Mat src, int kernelSize = 3, int iterations = 1);
        Mat Dilate(Mat src, int kernelSize = 3, int iterations = 1);
        Mat Open(Mat src, int kernelSize = 3);
        Mat Close(Mat src, int kernelSize = 3);
        Mat ConnectBrokenEdges(Mat binaryImage, int kernelSize = 3, int iterations = 2);

        // ---------- 轮廓分析 ----------
        (Point[][], HierarchyIndex[]) FindAllContours(Mat binaryImage);
        Point[][] FindExternalContours(Mat binaryImage);
        Point[][] FindMainContours(Mat binaryImage, double minArea = 100.0);
        Point[] FindLargestContour(Mat binaryImage);
        Mat FilterByArea(Mat binaryImage, int minArea);

        // ---------- 特征检测 ----------
        Point2f[] FindCorners(Mat src, int maxCorners = 100, double qualityLevel = 0.01, double minDistance = 10);
        KeyPoint[] ExtractSIFTFeatures(Mat src);
        KeyPoint[] ExtractORBFeatures(Mat src);

        // ---------- 圆形/十字检测 ----------
        CircleSegment[] HoughCircles(Mat src, double dp = 1, double minDist = 20, double param1 = 50, double param2 = 30, int minRadius = 10, int maxRadius = 50);
        Point2f? DetectCrossCenter(Mat binaryImage, double minArea = 100, double maxArea = 5000);

        // ---------- 图像格式转换 ----------
        Mat BitmapSourceToMat(BitmapSource bitmapSource);
        BitmapSource MatToBitmapSource(Mat mat);

        // ---------- 便捷组合方法 ----------
        Point2f? DetectCircleCenter(Mat src, double blurSigma = 1.5, double dp = 1, double minDist = 20, double param1 = 50, double param2 = 30, int minRadius = 10, int maxRadius = 50);
        Point2f? DetectCrossCenterFromImage(Mat src, int blockSize = 31, double c = -10, int closeSize = 3);
    }
}