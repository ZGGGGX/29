using CEPCSYS.Image.Core;
using OpenCvSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using static CEPCSYS.Image.Service.ROISelector;
using Point = OpenCvSharp.Point;
using Rect = OpenCvSharp.Rect;

namespace CEPCSYS.Image.Service
{
    
        public class ROISelector : IROISelector
        {
            public async Task<Rect?> SelectROIAsync(Mat image)
            {
                if (image == null || image.Empty())
                    return null;

                try
                {
                    return await Task.Run(() =>
                    {
                        using var tempMat = image.Clone();
                        string windowName = "选择ROI区域 - 拖拽框选，松手确认 (ESC取消)";

                        Cv2.NamedWindow(windowName, WindowFlags.Normal);
                        Cv2.ResizeWindow(windowName, tempMat.Width, tempMat.Height);

                        Rect? selectedROI = new Rect();
                        bool selectionComplete = false;
                        Point startPoint = new Point();
                        bool isSelecting = false;
                        bool windowClosed = false;

                        bool IsWindowOpen(string winName)
                        {
                            try
                            {
                                var prop = Cv2.GetWindowProperty(winName, WindowPropertyFlags.Fullscreen);
                                return prop >= 0;
                            }
                            catch { return false; }
                        }

                        Cv2.SetMouseCallback(windowName, (eventType, x, y, flags, userData) =>
                        {
                            if (!IsWindowOpen(windowName)) return;
                            x = Math.Max(0, Math.Min(x, tempMat.Width - 1));
                            y = Math.Max(0, Math.Min(y, tempMat.Height - 1));

                            if (eventType == MouseEventTypes.LButtonDown)
                            {
                                isSelecting = true;
                                startPoint = new Point(x, y);
                                selectedROI = new Rect(x, y, 0, 0);
                            }
                            else if (eventType == MouseEventTypes.MouseMove && isSelecting)
                            {
                                int roiX = Math.Min(x, startPoint.X);
                                int roiY = Math.Min(y, startPoint.Y);
                                int roiWidth = Math.Abs(x - startPoint.X);
                                int roiHeight = Math.Abs(y - startPoint.Y);
                                roiWidth = Math.Min(roiWidth, tempMat.Width - roiX);
                                roiHeight = Math.Min(roiHeight, tempMat.Height - roiY);
                                selectedROI = new Rect(roiX, roiY, roiWidth, roiHeight);

                                using var displayMat = tempMat.Clone();
                                Cv2.Rectangle(displayMat, (Rect)selectedROI, new Scalar(0, 255, 0), 2);
                                Cv2.DrawMarker(displayMat, startPoint, new Scalar(255, 0, 0), MarkerTypes.Cross, 20, 2);
                                Cv2.DrawMarker(displayMat, new Point(x, y), new Scalar(0, 0, 255), MarkerTypes.Cross, 20, 2);
                                string sizeInfo = $"{selectedROI.Value.Width} x {selectedROI.Value.Height}";
                                Cv2.PutText(displayMat, sizeInfo, new Point(selectedROI.Value.X, selectedROI.Value.Y - 10),
                                    HersheyFonts.HersheySimplex, 0.7, new Scalar(0, 255, 0), 2);
                                Cv2.ImShow(windowName, displayMat);
                            }
                            else if (eventType == MouseEventTypes.LButtonUp && isSelecting)
                            {
                                isSelecting = false;
                                if (selectedROI.Value.Width > 10 && selectedROI.Value.Height > 10)
                                    selectionComplete = true;
                                else
                                {
                                    selectedROI = new Rect(0, 0, 0, 0);
                                    using var displayMat = tempMat.Clone();
                                    Cv2.ImShow(windowName, displayMat);
                                }
                            }
                        });

                        using (var displayMat = tempMat.Clone())
                            Cv2.ImShow(windowName, displayMat);

                        DateTime lastUpdate = DateTime.Now;
                        while (!selectionComplete && !windowClosed)
                        {
                            int key = Cv2.WaitKey(30);
                            if (key == 27) { selectedROI = new Rect(0, 0, 0, 0); break; }
                            if (!IsWindowOpen(windowName)) { windowClosed = true; selectedROI = new Rect(0, 0, 0, 0); break; }
                            if ((DateTime.Now - lastUpdate).TotalMilliseconds > 500)
                            {
                                if (IsWindowOpen(windowName))
                                {
                                    using var displayMat = tempMat.Clone();
                                    if (selectedROI.Value.Width > 0 && selectedROI.Value.Height > 0)
                                        Cv2.Rectangle(displayMat, (Rect)selectedROI, new Scalar(0, 255, 0), 2);
                                    Cv2.ImShow(windowName, displayMat);
                                }
                                lastUpdate = DateTime.Now;
                            }
                        }

                        try { if (IsWindowOpen(windowName)) Cv2.DestroyWindow(windowName); } catch { }

                        if (selectedROI.Value.Width > 0 && selectedROI.Value.Height > 0)
                            return selectedROI;
                        return null;
                    });
                }
                catch
                {
                    return null;
                }
            }
        }
    }

