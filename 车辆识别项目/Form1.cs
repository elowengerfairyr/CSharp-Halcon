using HalconDotNet;
using System;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace 车辆识别项目
{
    public partial class Form1 : Form
    {
        private static readonly string[] ImageExtensions =
        {
            ".bmp", ".jpg", ".jpeg", ".png", ".tif", ".tiff", ".gif", ".jp2"
        };

        private HObject image = null;
        private HTuple width = new HTuple();
        private HTuple height = new HTuple();
        private string[] imageFiles = new string[0];
        private int imageIndex = 0;

        public Form1()
        {
            InitializeComponent();
        }

        // 加载图片文件夹
        private void btnLoadPic_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog())
            {
                if (folderBrowserDialog.ShowDialog() != DialogResult.OK)
                {
                    return;
                }

                try
                {
                    imageFiles = Directory.GetFiles(folderBrowserDialog.SelectedPath)
                        .Where(IsImageFile)
                        .OrderBy(file => file)
                        .ToArray();

                    if (imageFiles.Length == 0)
                    {
                        MessageBox.Show("该文件夹中没有找到图片文件");
                        return;
                    }

                    imageIndex = 0;
                    ShowImage(imageFiles[imageIndex]);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("加载图片文件夹失败：" + ex.Message);
                }
            }
        }

        private bool IsImageFile(string fileName)
        {
            string extension = Path.GetExtension(fileName);
            return ImageExtensions.Contains(extension, StringComparer.OrdinalIgnoreCase);
        }

        private void ShowImage(string fileName)
        {
            image?.Dispose();
            HOperatorSet.ReadImage(out image, fileName);
            HOperatorSet.GetImageSize(image, out width, out height);

            DisplayImage(hSmartWindowControl1, image);
            ClearWindow(hSmartWindowControl2);
            ClearWindow(hSmartWindowControl3);
            label2.Text = "识别后的车牌号码:";
            Text = $"Form1 - {Path.GetFileName(fileName)}  ({imageIndex + 1}/{imageFiles.Length})";
        }

        // 图像处理
        private void btnPicExpose_Click(object sender, EventArgs e)
        {
            if (!EnsureImageLoaded())
            {
                return;
            }

            HObject grayImage = null;
            HObject processedImage = null;
            HTuple channels = new HTuple();

            try
            {
                HOperatorSet.CountChannels(image, out channels);
                if ((int)channels == 3)
                {
                    HOperatorSet.Rgb1ToGray(image, out grayImage);
                }
                else
                {
                    HOperatorSet.CopyImage(image, out grayImage);
                }

                HOperatorSet.Emphasize(grayImage, out processedImage, 7, 7, 1);
                DisplayImage(hSmartWindowControl1, processedImage);
            }
            catch (Exception ex)
            {
                MessageBox.Show("图像处理失败：" + ex.Message);
            }
            finally
            {
                grayImage?.Dispose();
                processedImage?.Dispose();
                channels.Dispose();
            }
        }

        // 车辆识别
        private void btnCarIdentify_Click(object sender, EventArgs e)
        {
            if (!EnsureImageLoaded())
            {
                return;
            }

            try
            {
                string plateNumber = RecognizePlate(image);
                ShowPlateText(string.IsNullOrWhiteSpace(plateNumber) ? "未识别到车牌" : plateNumber);
            }
            catch (Exception ex)
            {
                MessageBox.Show("车辆识别失败：" + ex.Message);
            }
        }

        private string RecognizePlate(HObject sourceImage)
        {
            HObject imageRotate = null;
            HObject imageEmphasize = null;
            HObject imageMedian = null;
            HObject r = null;
            HObject g = null;
            HObject b = null;
            HObject h = null;
            HObject s = null;
            HObject v = null;
            HObject region = null;
            HObject regionOpening = null;
            HObject connectedRegions = null;
            HObject selectedRegions = null;
            HObject regionDilation1 = null;
            HObject regionFillUp1 = null;
            HObject regionUnion1 = null;
            HObject connectedRegions2 = null;
            HObject regionTrans2 = null;
            HObject roi = null;
            HObject objectSelected = null;
            HObject plateRoi = null;
            HObject regionErosion = null;
            HObject imageReduced = null;
            HObject plateImage = null;
            HObject charRegion = null;
            HObject connectedCharRegions = null;
            HObject selectedCharRegions = null;
            HObject regionDilation = null;
            HObject regionUnion = null;
            HObject connectedRegions3 = null;
            HObject regionIntersection = null;
            HObject sortedRegions = null;

            HTuple imageWidth = new HTuple();
            HTuple imageHeight = new HTuple();
            HTuple orientationAngle = new HTuple();
            HTuple usedThreshold = new HTuple();
            HTuple channels = new HTuple();
            HTuple candidateCount = new HTuple();
            HTuple i = new HTuple();
            HTuple len1 = new HTuple();
            HTuple len2 = new HTuple();
            HTuple ratio = new HTuple();
            HTuple plateCount = new HTuple();
            HTuple usedThreshold1 = new HTuple();
            HTuple ocrHandle = new HTuple();
            HTuple plateClass = new HTuple();
            HTuple confidence = new HTuple();

            try
            {
                HOperatorSet.GetImageSize(sourceImage, out imageWidth, out imageHeight);
                HOperatorSet.TextLineOrientation(sourceImage, sourceImage, 50,
                    (new HTuple(-50)).TupleRad(), (new HTuple(50)).TupleRad(), out orientationAngle);
                HOperatorSet.RotateImage(sourceImage, out imageRotate,
                    ((-orientationAngle) / ((new HTuple(180)).TupleRad())) * 180, "constant");

                HOperatorSet.Emphasize(imageRotate, out imageEmphasize, 7, 7, 1);
                HOperatorSet.MedianImage(imageRotate, out imageMedian, "circle", 5.5, "mirrored");

                HOperatorSet.CountChannels(imageEmphasize, out channels);
                if ((int)channels == 3)
                {
                    HOperatorSet.Decompose3(imageEmphasize, out r, out g, out b);
                    HOperatorSet.TransFromRgb(r, g, b, out h, out s, out v, "hsv");
                }
                else
                {
                    HOperatorSet.CopyImage(imageEmphasize, out s);
                }

                HOperatorSet.BinaryThreshold(s, out region, "max_separability", "light", out usedThreshold);
                HOperatorSet.OpeningCircle(region, out regionOpening, 2);
                HOperatorSet.Connection(regionOpening, out connectedRegions);
                HOperatorSet.SelectShape(connectedRegions, out selectedRegions,
                    ((new HTuple("area")).TupleConcat("rectangularity")).TupleConcat("row"),
                    "and",
                    ((new HTuple(32000)).TupleConcat(0.4)).TupleConcat(0),
                    ((new HTuple(350000)).TupleConcat(1)).TupleConcat(2780));

                HOperatorSet.DilationCircle(selectedRegions, out regionDilation1, 8);
                HOperatorSet.FillUp(regionDilation1, out regionFillUp1);
                HOperatorSet.Union1(regionFillUp1, out regionUnion1);
                HOperatorSet.Connection(regionUnion1, out connectedRegions2);
                HOperatorSet.ShapeTrans(connectedRegions2, out regionTrans2, "rectangle2");

                HOperatorSet.CountObj(regionTrans2, out candidateCount);
                HOperatorSet.GenEmptyObj(out roi);
                for (i = 1; i.Continue(candidateCount, 1); i = i.TupleAdd(1))
                {
                    objectSelected?.Dispose();
                    HOperatorSet.SelectObj(regionTrans2, out objectSelected, i);
                    HOperatorSet.RegionFeatures(objectSelected, "rect2_len1", out len1);
                    HOperatorSet.RegionFeatures(objectSelected, "rect2_len2", out len2);
                    ratio = len1 / len2;

                    if ((int)((new HTuple(ratio.TupleGreater(2.8))).TupleAnd(new HTuple(ratio.TupleLess(4.3)))) != 0)
                    {
                        HObject tmp;
                        HOperatorSet.ConcatObj(roi, objectSelected, out tmp);
                        roi.Dispose();
                        roi = tmp;
                    }
                }

                HOperatorSet.CountObj(roi, out plateCount);
                if ((int)plateCount == 0)
                {
                    DisplayImage(hSmartWindowControl1, imageRotate);
                    ClearWindow(hSmartWindowControl2);
                    return string.Empty;
                }

                if ((int)plateCount == 1)
                {
                    HOperatorSet.CopyObj(roi, out plateRoi, 1, 1);
                    HOperatorSet.ErosionRectangle1(plateRoi, out regionErosion, 80, 80);
                }
                else
                {
                    HObject areaFiltered = null;
                    HTuple areaFilteredCount = new HTuple();
                    try
                    {
                        HOperatorSet.SelectShape(roi, out areaFiltered, "area", "and", 110000, 340000);
                        HOperatorSet.CountObj(areaFiltered, out areaFilteredCount);
                        if ((int)areaFilteredCount > 0)
                        {
                            HOperatorSet.CopyObj(areaFiltered, out plateRoi, 1, 1);
                            HOperatorSet.ErosionRectangle1(plateRoi, out regionErosion, 80, 120);
                        }
                        else
                        {
                            HOperatorSet.CopyObj(roi, out plateRoi, 1, 1);
                            HOperatorSet.ErosionRectangle1(plateRoi, out regionErosion, 80, 80);
                        }
                    }
                    finally
                    {
                        areaFiltered?.Dispose();
                        areaFilteredCount.Dispose();
                    }
                }

                HOperatorSet.ReduceDomain(imageMedian, regionErosion, out imageReduced);
                HOperatorSet.CropDomain(imageReduced, out plateImage);
                HOperatorSet.BinaryThreshold(imageReduced, out charRegion, "max_separability", "light", out usedThreshold1);
                HOperatorSet.Connection(charRegion, out connectedCharRegions);
                HOperatorSet.SelectShape(connectedCharRegions, out selectedCharRegions,
                    (new HTuple("contlength")).TupleConcat("area"), "and",
                    (new HTuple(105)).TupleConcat(500),
                    (new HTuple(150000)).TupleConcat(100000));
                HOperatorSet.DilationCircle(selectedCharRegions, out regionDilation, 8);
                HOperatorSet.Union1(regionDilation, out regionUnion);
                HOperatorSet.Connection(regionUnion, out connectedRegions3);
                HOperatorSet.Intersection(connectedRegions3, selectedCharRegions, out regionIntersection);
                HOperatorSet.SortRegion(regionIntersection, out sortedRegions, "character", "true", "row");

                string ocrFile = GetOcrFilePath();
                HOperatorSet.ReadOcrClassMlp(ocrFile, out ocrHandle);
                HOperatorSet.DoOcrMultiClassMlp(sortedRegions, imageReduced, ocrHandle, out plateClass, out confidence);

                DisplayImage(hSmartWindowControl1, imageRotate);
                hSmartWindowControl1.HalconWindow.SetColor("red");
                hSmartWindowControl1.HalconWindow.SetDraw("margin");
                hSmartWindowControl1.HalconWindow.SetLineWidth(3);
                HOperatorSet.DispObj(plateRoi, hSmartWindowControl1.HalconWindow);

                DisplayImage(hSmartWindowControl2, plateImage);
                label2.Text = "识别后的车牌号码:" + FormatPlateNumber(plateClass);

                return FormatPlateNumber(plateClass);
            }
            finally
            {
                if (ocrHandle.Length > 0)
                {
                    HOperatorSet.ClearOcrClassMlp(ocrHandle);
                }

                imageRotate?.Dispose();
                imageEmphasize?.Dispose();
                imageMedian?.Dispose();
                r?.Dispose();
                g?.Dispose();
                b?.Dispose();
                h?.Dispose();
                s?.Dispose();
                v?.Dispose();
                region?.Dispose();
                regionOpening?.Dispose();
                connectedRegions?.Dispose();
                selectedRegions?.Dispose();
                regionDilation1?.Dispose();
                regionFillUp1?.Dispose();
                regionUnion1?.Dispose();
                connectedRegions2?.Dispose();
                regionTrans2?.Dispose();
                roi?.Dispose();
                objectSelected?.Dispose();
                plateRoi?.Dispose();
                regionErosion?.Dispose();
                imageReduced?.Dispose();
                plateImage?.Dispose();
                charRegion?.Dispose();
                connectedCharRegions?.Dispose();
                selectedCharRegions?.Dispose();
                regionDilation?.Dispose();
                regionUnion?.Dispose();
                connectedRegions3?.Dispose();
                regionIntersection?.Dispose();
                sortedRegions?.Dispose();

                imageWidth.Dispose();
                imageHeight.Dispose();
                orientationAngle.Dispose();
                usedThreshold.Dispose();
                channels.Dispose();
                candidateCount.Dispose();
                i.Dispose();
                len1.Dispose();
                len2.Dispose();
                ratio.Dispose();
                plateCount.Dispose();
                usedThreshold1.Dispose();
                ocrHandle.Dispose();
                plateClass.Dispose();
                confidence.Dispose();
            }
        }

        private string GetOcrFilePath()
        {
            string baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
            string[] candidates =
            {
                Path.Combine(baseDirectory, "charact.omc"),
                Path.GetFullPath(Path.Combine(baseDirectory, "..", "Debug", "charact.omc")),
                Path.GetFullPath(Path.Combine(baseDirectory, "..", "Release", "charact.omc")),
                Path.GetFullPath(Path.Combine(baseDirectory, "..", "..", "charact.omc")),
                Path.Combine(Application.StartupPath, "charact.omc")
            };

            foreach (string file in candidates.Distinct(StringComparer.OrdinalIgnoreCase))
            {
                if (File.Exists(file))
                {
                    return file;
                }
            }

            throw new FileNotFoundException("未找到 OCR 分类器文件 charact.omc，请把它放到程序输出目录。");
        }

        private string FormatPlateNumber(HTuple plateClass)
        {
            string[] chars = plateClass.ToSArr();
            return string.Join("", chars).Trim();
        }

        private bool EnsureImageLoaded()
        {
            if (image != null)
            {
                return true;
            }

            MessageBox.Show("请先点击“加载图像”选择图片文件夹");
            return false;
        }

        private void DisplayImage(HSmartWindowControl control, HObject imageToDisplay)
        {
            HTuple imageWidth = new HTuple();
            HTuple imageHeight = new HTuple();

            try
            {
                HOperatorSet.GetImageSize(imageToDisplay, out imageWidth, out imageHeight);
                HOperatorSet.SetPart(control.HalconWindow, 0, 0, imageHeight - 1, imageWidth - 1);
                control.HalconWindow.ClearWindow();
                HOperatorSet.DispObj(imageToDisplay, control.HalconWindow);
            }
            finally
            {
                imageWidth.Dispose();
                imageHeight.Dispose();
            }
        }

        private void ShowPlateText(string text)
        {
            ClearWindow(hSmartWindowControl3);
            label2.Text = "识别后的车牌号码:" + text;
            TrySetWindowFont(hSmartWindowControl3, 32);
            hSmartWindowControl3.HalconWindow.DispText(text, "window", 38, 35, "red",
                (new HTuple("box")).TupleConcat("shadow"),
                (new HTuple("false")).TupleConcat("false"));
        }

        private void TrySetWindowFont(HSmartWindowControl control, int size)
        {
            string[] fontCandidates =
            {
                "Consolas-" + size,
                "Microsoft YaHei UI-" + size,
                "Microsoft YaHei-" + size,
                "Arial-" + size
            };

            foreach (string font in fontCandidates)
            {
                try
                {
                    control.HalconWindow.SetFont(font);
                    return;
                }
                catch
                {
                }
            }
        }

        private void ClearWindow(HSmartWindowControl control)
        {
            control.HalconWindow.ClearWindow();
        }

        // 上一张
        private void btnPrevious_Click(object sender, EventArgs e)
        {
            if (imageFiles.Length == 0)
            {
                MessageBox.Show("请先点击“加载图像”选择图片文件夹");
                return;
            }

            imageIndex--;
            if (imageIndex < 0)
            {
                imageIndex = imageFiles.Length - 1;
            }

            ShowImage(imageFiles[imageIndex]);
        }

        // 下一张
        private void btnNext_Click(object sender, EventArgs e)
        {
            if (imageFiles.Length == 0)
            {
                MessageBox.Show("请先点击“加载图像”选择图片文件夹");
                return;
            }

            imageIndex++;
            if (imageIndex >= imageFiles.Length)
            {
                imageIndex = 0;
            }

            ShowImage(imageFiles[imageIndex]);
        }
    }
}
