using HalconDotNet;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace 连接相机
{
    public partial class Form1 : Form
    {
        HTuple acqHandle;
        HObject acqImage;
        Boolean isLive = false;
        HTuple exposeTime = null;
        Thread thread;
        public Form1()
        {
            InitializeComponent();
        }
        private void btnConCamera_Click(object sender, EventArgs e)
        {
            if (acqHandle != null)
            {
                MessageBox.Show("相机已经连接过了不用重复连接");
                return;
            }
            HOperatorSet.OpenFramegrabber("MediaFoundation", 0, 0, 0, 0, 0, 0, "progressive", -1, "default", -1, "false", "default", "Integrated_Webcam_vid_0c45&pid_671e&mi_00#6&2d6bbb5e&0&0000", 0, -1, out acqHandle);
            MessageBox.Show("相机连接成功");
            GetExposeTime();
            AddLog(DateTime.Now.ToString(), "相机连接成功", "张三1", 0);
        }
        private void btnCloseCamera_Click(object sender, EventArgs e)
        {
            if (acqHandle != null)
            {
                HOperatorSet.CloseFramegrabber(acqHandle);
                MessageBox.Show("相机关闭连接");
                AddLog(DateTime.Now.ToString(), "相机关闭连接", "张三2", 1);
            }
            else
            {
                MessageBox.Show("相机未连接");
                AddLog(DateTime.Now.ToString(), "相机未连接", "张三3", 2);
            }
        }
        private void btnSigleAcq_Click(object sender, EventArgs e)
        {
            if (acqHandle != null)
            {
                HOperatorSet.GrabImageStart(acqHandle, -1);
                HOperatorSet.GrabImageAsync(out acqImage, acqHandle, -1);
                //方式1
                //HOperatorSet.DispObj(acqImage, this.hSmartWindowControl1.HalconWindow);
                //方式2
                //this.hSmartWindowControl1.HalconWindow.DispObj(acqImage);
                //方式3
                HImage hImage = new HImage(acqImage);
                this.hSmartWindowControl1.HalconWindow.DispImage(hImage);
            }
        }
        private void btnLive_Click(object sender, EventArgs e)
        {
            this.isLive = true;
            thread = new Thread(AcqAndDisplay);
            thread.IsBackground = true;//设置为后台线程，随主线程结束而结束
            thread.Start();
        }
        public void AcqAndDisplay()
        {
            if (acqHandle != null)
            {
                while (this.isLive)
                {
                    //当前只负责采集
                    HOperatorSet.GrabImageAsync(out acqImage, acqHandle, -1);
                    //委托方式显示图像
                    this.hSmartWindowControl1.Invoke(new Action(() =>
                    {
                        this.hSmartWindowControl1.HalconWindow.DispObj(acqImage);
                    }));
                    acqImage.Dispose();//释放图像对象
                }
            }
        }
        private void btnStopLive_Click(object sender, EventArgs e)
        {
            if (acqHandle != null)
            {
                this.isLive = false;
                thread.Join(500);
            }
        }
        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            this.isLive = false;
            thread.Join(500);//等待线程结束
        }
        private void AddLog(string time, string operatorEvent, string operatorName, int imageIndex)
        {
            ListViewItem listViewItem = new ListViewItem();
            listViewItem.Text = time;
            listViewItem.ImageIndex = imageIndex;
            listViewItem.SubItems.Add(operatorEvent);
            listViewItem.SubItems.Add(operatorName);
            this.listView1.Items.Add(listViewItem);
            this.listView1.EnsureVisible(this.listView1.Items.Count - 1);//滚动到最后一行
        }
        //获取当前曝光时间
        public void GetExposeTime()
        {
            if (acqHandle != null)
            {
                HOperatorSet.GetFramegrabberParam(acqHandle, "ExposureTime", out exposeTime);
                this.textBox1.Text = exposeTime.ToString();
                MessageBox.Show("当前曝光时间：" + exposeTime.ToString());
            }
        }
        //曝光时间滚动条事件
        private void trackBar1_Scroll(object sender, EventArgs e)
        {
            this.textBox1.Text = this.trackBar1.Value.ToString();
        }
        //设置曝光时间按钮事件
        private void button1_Click(object sender, EventArgs e)
        {
            //HOperatorSet.SetFramegrabberParam(acqHandle)
            //设置曝光时长
            if (acqHandle != null)
            {

                HOperatorSet.SetFramegrabberParam(acqHandle, "ExposureTime", this.trackBar1.Value);
                MessageBox.Show("曝光时间设置成功");
            }
            else
            {
                MessageBox.Show("相机未连接，无法设置曝光时间");

            }
        }
    }
}
