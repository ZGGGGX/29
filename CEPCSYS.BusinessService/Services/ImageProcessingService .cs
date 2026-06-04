using CEPCSYS.BusinessService.Interfaces;
using CEPCSYS.Image.Core;
using OpenCvSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;

namespace CEPCSYS.BusinessService.Services
{
        

        /// <summary>
        /// 图像处理聚合服务，统一对外提供所有图像处理功能。
        /// 使用方式：通过 DI 注入该服务，然后调用其公开方法。
        /// </summary>
        public class ImageProcessingService : IImageProcessingService
        {
            // 注入的子服务
            private readonly IROISelector _roiSelector;
            private readonly IPreprocessor _preprocessor;
            private readonly IThresholder _thresholder;
            private readonly IMorphologyOperator _morphology;
            private readonly IContourAnalyzer _contourAnalyzer;
            private readonly IFeatureDetector _featureDetector;
            private readonly ICircleDetector _circleDetector;
            private readonly ICrossDetector _crossDetector;
            private readonly IImageConverter _imageConverter;

            public ImageProcessingService(
                IROISelector roiSelector,
                IPreprocessor preprocessor,
                IThresholder thresholder,
                IMorphologyOperator morphology,
                IContourAnalyzer contourAnalyzer,
                IFeatureDetector featureDetector,
                ICircleDetector circleDetector,
                ICrossDetector crossDetector,
                IImageConverter imageConverter)
            {
                _roiSelector = roiSelector;
                _preprocessor = preprocessor;
                _thresholder = thresholder;
                _morphology = morphology;
                _contourAnalyzer = contourAnalyzer;
                _featureDetector = featureDetector;
                _circleDetector = circleDetector;
                _crossDetector = crossDetector;
                _imageConverter = imageConverter;
            }

            // ---------- ROI 选择 ----------
            public async Task<Rect?> SelectROIAsync(Mat image) => await _roiSelector.SelectROIAsync(image);

            // ---------- 图像预处理 ----------
            public Mat ConvertToGray(Mat src) => _preprocessor.ConvertToGray(src);
            public Mat GaussianBlur(Mat src, double sigma = 1.0) => _preprocessor.GaussianBlur(src, sigma);
            public Mat MedianBlur(Mat src, int kernelSize = 3) => _preprocessor.MedianBlur(src, kernelSize);
            public Mat BilateralFilter(Mat src, int d = 9, double sigmaColor = 75, double sigmaSpace = 75) => _preprocessor.BilateralFilter(src, d, sigmaColor, sigmaSpace);
            public Mat ContrastEnhancement(Mat src, double contrast) => _preprocessor.ContrastEnhancement(src, contrast);
            public Mat HistogramEqualization(Mat src) => _preprocessor.HistogramEqualization(src);
            public Mat AdjustBrightness(Mat src, int brightness) => _preprocessor.AdjustBrightness(src, brightness);
            public Mat GammaCorrection(Mat src, double gamma) => _preprocessor.GammaCorrection(src, gamma);
            public Mat RotateImage(Mat src, double angle) => _preprocessor.RotateImage(src, angle);
            public Mat ScaleImage(Mat src, double scaleX, double scaleY) => _preprocessor.ScaleImage(src, scaleX, scaleY);

            // ---------- 阈值分割 ----------
            public Mat GlobalThreshold(Mat src, int threshold) => _thresholder.GlobalThreshold(src, threshold);
            public Mat OtsuThreshold(Mat src, bool invert = false) => _thresholder.OtsuThreshold(src, invert);
            public Mat AdaptiveThreshold(Mat src, AdaptiveThresholdTypes method = AdaptiveThresholdTypes.MeanC, ThresholdTypes thresholdType = ThresholdTypes.Binary, int blockSize = 15, double c = 10)
                => _thresholder.AdaptiveThreshold(src, method, thresholdType, blockSize, c);
            public Mat CannyEdgeDetection(Mat src, double threshold1 = 50, double threshold2 = 150, int apertureSize = 3)
                => _thresholder.CannyEdgeDetection(src, threshold1, threshold2, apertureSize);

            // ---------- 形态学操作 ----------
            public Mat Erode(Mat src, int kernelSize = 3, int iterations = 1) => _morphology.Erode(src, kernelSize, iterations);
            public Mat Dilate(Mat src, int kernelSize = 3, int iterations = 1) => _morphology.Dilate(src, kernelSize, iterations);
            public Mat Open(Mat src, int kernelSize = 3) => _morphology.Open(src, kernelSize);
            public Mat Close(Mat src, int kernelSize = 3) => _morphology.Close(src, kernelSize);
            public Mat ConnectBrokenEdges(Mat binaryImage, int kernelSize = 3, int iterations = 2) => _morphology.ConnectBrokenEdges(binaryImage, kernelSize, iterations);

            // ---------- 轮廓分析 ----------
            public (Point[][], HierarchyIndex[]) FindAllContours(Mat binaryImage) => _contourAnalyzer.FindAllContours(binaryImage);
            public Point[][] FindExternalContours(Mat binaryImage) => _contourAnalyzer.FindExternalContours(binaryImage);
            public Point[][] FindMainContours(Mat binaryImage, double minArea = 100.0) => _contourAnalyzer.FindMainContours(binaryImage, minArea);
            public Point[] FindLargestContour(Mat binaryImage) => _contourAnalyzer.FindLargestContour(binaryImage);
            public Mat FilterByArea(Mat binaryImage, int minArea) => _contourAnalyzer.FilterByArea(binaryImage, minArea);

            // ---------- 特征检测 ----------
            public Point2f[] FindCorners(Mat src, int maxCorners = 100, double qualityLevel = 0.01, double minDistance = 10)
                => _featureDetector.FindCorners(src, maxCorners, qualityLevel, minDistance);
            public KeyPoint[] ExtractSIFTFeatures(Mat src) => _featureDetector.ExtractSIFTFeatures(src);
            public KeyPoint[] ExtractORBFeatures(Mat src) => _featureDetector.ExtractORBFeatures(src);

            // ---------- 圆形/十字检测 ----------
            public CircleSegment[] HoughCircles(Mat src, double dp = 1, double minDist = 20, double param1 = 50, double param2 = 30, int minRadius = 10, int maxRadius = 50)
                => _circleDetector.HoughCircles(src, dp, minDist, param1, param2, minRadius, maxRadius);
            public Point2f? DetectCrossCenter(Mat binaryImage, double minArea = 100, double maxArea = 5000)
                => _crossDetector.DetectCrossCenter(binaryImage, minArea, maxArea);

            // ---------- 图像格式转换 ----------
            public Mat BitmapSourceToMat(BitmapSource bitmapSource) => _imageConverter.BitmapSourceToMat(bitmapSource);
            public BitmapSource MatToBitmapSource(Mat mat) => _imageConverter.MatToBitmapSource(mat);

            // ---------- 便捷组合方法 ----------
            /// <summary>
            /// 检测图像中的圆形中心（一步完成预处理+检测）
            /// </summary>
            public Point2f? DetectCircleCenter(Mat src, double blurSigma = 1.5, double dp = 1, double minDist = 20, double param1 = 50, double param2 = 30, int minRadius = 10, int maxRadius = 50)
            {
                var gray = ConvertToGray(src);
                var blurred = GaussianBlur(gray, blurSigma);
                var circles = HoughCircles(blurred, dp, minDist, param1, param2, minRadius, maxRadius);
                if (circles.Length == 0) return null;
                return new Point2f(circles[0].Center.X, circles[0].Center.Y);
            }

            /// <summary>
            /// 检测图像中的十字中心（一步完成二值化+形态学+检测）
            /// </summary>
            public Point2f? DetectCrossCenterFromImage(Mat src, int blockSize = 31, double c = -10, int closeSize = 3)
            {
                var gray = ConvertToGray(src);
                var binary = AdaptiveThreshold(gray, AdaptiveThresholdTypes.MeanC, ThresholdTypes.BinaryInv, blockSize, c);
                var closed = Close(binary, closeSize);
                return DetectCrossCenter(closed);
            }
        }
    }


