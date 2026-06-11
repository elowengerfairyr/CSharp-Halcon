using HalconDotNet;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

namespace 联合编程_demo1
{
    public partial class Form1 : Form
    {
        HObject ho_Image;
        //HImage image2;
        //HImage image3 = new HImage();
        HTuple width = null;
        HTuple height = null;
        HObject ho_GrayImage, ho_DarkRegions;
        HObject ho_ConnectedRegions, ho_CharCandidates, ho_SortedRegions;
        HObject ho_ObjectSelected = null;
        public Form1()
        {
            InitializeComponent();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();  
            ofd.Filter = "图片文件|*.jpg;*.png;*.bmp";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                //读取图片 1
                HOperatorSet.ReadImage(out ho_Image, ofd.FileName);
                //读取图片2 构造函数
                //image2 = new HImage(ofd.FileName);
                //读取图片3 对象.方法()
                //image3.ReadImage(ofd.FileName);
                //获取图片大小
                HOperatorSet.GetImageSize(ho_Image, out width, out height);
                //图片把窗口铺满
                HOperatorSet.SetPart(hWindowControl1.HalconWindow, 0, 0, height - 1,width -1);
                //HOperatorSet.SetWindowExtents(hWindowControl1.HalconWindow, 0, 0, width, height);
                //显示图片1
                 HOperatorSet.DispObj(ho_Image, hWindowControl1.HalconWindow);
                //显示图片2
                //this.hWindowControl1.HalconWindow.DispObj(image1);
                MessageBox.Show("HALCON图片加载成功");

            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            // Local iconic variables 

         

            // Local control variables 

            HTuple hv_OCRHandle = new HTuple(), hv_WindowHandle = new HTuple();
            HTuple hv_Number = new HTuple(), hv_i = new HTuple(), hv_Class = new HTuple();
            HTuple hv_Confidence = new HTuple(), hv_Area = new HTuple();
            HTuple hv_Row = new HTuple(), hv_Column = new HTuple();
            // Initialize local and output iconic variables 
            HOperatorSet.GenEmptyObj(out ho_Image);
            HOperatorSet.GenEmptyObj(out ho_GrayImage);
            HOperatorSet.GenEmptyObj(out ho_DarkRegions);
            HOperatorSet.GenEmptyObj(out ho_ConnectedRegions);
            HOperatorSet.GenEmptyObj(out ho_CharCandidates);
            HOperatorSet.GenEmptyObj(out ho_SortedRegions);
            HOperatorSet.GenEmptyObj(out ho_ObjectSelected);

            //1. 读取图像并转灰度
            //ho_Image.Dispose();
            //HOperatorSet.ReadImage(out ho_Image, "C:/Users/Public/Documents/MVTec/HALCON-24.05-Progress/examples/images/MyData/testWords.jpg");
            ho_GrayImage.Dispose();
            HOperatorSet.Rgb1ToGray(ho_Image, out ho_GrayImage);

            //2. 自动分割字符（深色前景）
            ho_DarkRegions.Dispose();
            HOperatorSet.Threshold(ho_GrayImage, out ho_DarkRegions, 128, 255);
            ho_ConnectedRegions.Dispose();
            HOperatorSet.Connection(ho_DarkRegions, out ho_ConnectedRegions);
            ho_CharCandidates.Dispose();
            HOperatorSet.SelectShape(ho_ConnectedRegions, out ho_CharCandidates, "area",
                "and", 500, 5000);

            //3. 按书写顺序从左到右排序
            ho_SortedRegions.Dispose();
            HOperatorSet.SortRegion(ho_CharCandidates, out ho_SortedRegions, "character",
                "true", "column");

            //4. 加载分类器并逐个识别
            hv_OCRHandle.Dispose();
            HOperatorSet.ReadOcrClassMlp("yszx.omc", out hv_OCRHandle);

            if (HDevWindowStack.IsOpen())
            {
                HOperatorSet.CloseWindow(HDevWindowStack.Pop());
            }
            //dev_open_window_fit_image (GrayImage, 0, 0, -1, -1, WindowHandle)
            if (HDevWindowStack.IsOpen())
            {
                hv_WindowHandle = HDevWindowStack.GetActive();
            }
            //set_display_font(hv_WindowHandle, 32, "mono", "true", "false");
            if (HDevWindowStack.IsOpen())
            {
                HOperatorSet.DispObj(ho_GrayImage, HDevWindowStack.GetActive());
            }

            hv_Number.Dispose();
            HOperatorSet.CountObj(ho_SortedRegions, out hv_Number);
            HTuple end_val23 = hv_Number;
            HTuple step_val23 = 1;
            for (hv_i = 1; hv_i.Continue(end_val23, step_val23); hv_i = hv_i.TupleAdd(step_val23))
            {
                ho_ObjectSelected.Dispose();
                HOperatorSet.SelectObj(ho_SortedRegions, out ho_ObjectSelected, hv_i);
                hv_Class.Dispose(); hv_Confidence.Dispose();
                HOperatorSet.DoOcrSingleClassMlp(ho_ObjectSelected, ho_GrayImage, hv_OCRHandle,
                    1, out hv_Class, out hv_Confidence);
                hv_Area.Dispose(); hv_Row.Dispose(); hv_Column.Dispose();
                HOperatorSet.AreaCenter(ho_ObjectSelected, out hv_Area, out hv_Row, out hv_Column);
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    //disp_message(hv_WindowHandle, hv_Class, "image", hv_Row - 40, hv_Column - 20, "pink",
                    //    "false");
                    this.label1.Text += $"{hv_Class}，{hv_Confidence}\n"
                    ;
                }
            }

            HOperatorSet.ClearOcrClassMlp(hv_OCRHandle);
            ho_Image.Dispose();
            ho_GrayImage.Dispose();
            ho_DarkRegions.Dispose();
            ho_ConnectedRegions.Dispose();
            ho_CharCandidates.Dispose();
            ho_SortedRegions.Dispose();
            ho_ObjectSelected.Dispose();

            hv_OCRHandle.Dispose();
            hv_WindowHandle.Dispose();
            hv_Number.Dispose();
            hv_i.Dispose();
            hv_Class.Dispose();
            hv_Confidence.Dispose();
            hv_Area.Dispose();
            hv_Row.Dispose();
            hv_Column.Dispose();

        }
    }
}
