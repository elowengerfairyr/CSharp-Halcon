namespace 车辆识别项目
{
    partial class Form1
    {
        /// <summary>
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows 窗体设计器生成的代码

        /// <summary>
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnNext = new System.Windows.Forms.Button();
            this.btnPrevious = new System.Windows.Forms.Button();
            this.btnCarIdentify = new System.Windows.Forms.Button();
            this.btnPicExpose = new System.Windows.Forms.Button();
            this.btnLoadPic = new System.Windows.Forms.Button();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.hSmartWindowControl1 = new HalconDotNet.HSmartWindowControl();
            this.车辆识别结果区域 = new System.Windows.Forms.GroupBox();
            this.hSmartWindowControl3 = new HalconDotNet.HSmartWindowControl();
            this.label2 = new System.Windows.Forms.Label();
            this.hSmartWindowControl2 = new HalconDotNet.HSmartWindowControl();
            this.label1 = new System.Windows.Forms.Label();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.车辆识别结果区域.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnNext);
            this.groupBox1.Controls.Add(this.btnPrevious);
            this.groupBox1.Controls.Add(this.btnCarIdentify);
            this.groupBox1.Controls.Add(this.btnPicExpose);
            this.groupBox1.Controls.Add(this.btnLoadPic);
            this.groupBox1.Location = new System.Drawing.Point(22, 29);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(403, 374);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "系统功能区域";
            // 
            // btnNext
            // 
            this.btnNext.Location = new System.Drawing.Point(224, 292);
            this.btnNext.Name = "btnNext";
            this.btnNext.Size = new System.Drawing.Size(117, 35);
            this.btnNext.TabIndex = 4;
            this.btnNext.Text = "下一张";
            this.btnNext.UseVisualStyleBackColor = true;
            this.btnNext.Click += new System.EventHandler(this.btnNext_Click);
            // 
            // btnPrevious
            // 
            this.btnPrevious.Location = new System.Drawing.Point(52, 292);
            this.btnPrevious.Name = "btnPrevious";
            this.btnPrevious.Size = new System.Drawing.Size(117, 35);
            this.btnPrevious.TabIndex = 3;
            this.btnPrevious.Text = "上一张";
            this.btnPrevious.UseVisualStyleBackColor = true;
            this.btnPrevious.Click += new System.EventHandler(this.btnPrevious_Click);
            // 
            // btnCarIdentify
            // 
            this.btnCarIdentify.Location = new System.Drawing.Point(102, 214);
            this.btnCarIdentify.Name = "btnCarIdentify";
            this.btnCarIdentify.Size = new System.Drawing.Size(117, 35);
            this.btnCarIdentify.TabIndex = 2;
            this.btnCarIdentify.Text = "车辆识别";
            this.btnCarIdentify.UseVisualStyleBackColor = true;
            this.btnCarIdentify.Click += new System.EventHandler(this.btnCarIdentify_Click);
            // 
            // btnPicExpose
            // 
            this.btnPicExpose.Location = new System.Drawing.Point(102, 143);
            this.btnPicExpose.Name = "btnPicExpose";
            this.btnPicExpose.Size = new System.Drawing.Size(117, 35);
            this.btnPicExpose.TabIndex = 1;
            this.btnPicExpose.Text = "图像处理";
            this.btnPicExpose.UseVisualStyleBackColor = true;
            this.btnPicExpose.Click += new System.EventHandler(this.btnPicExpose_Click);
            // 
            // btnLoadPic
            // 
            this.btnLoadPic.Location = new System.Drawing.Point(102, 72);
            this.btnLoadPic.Name = "btnLoadPic";
            this.btnLoadPic.Size = new System.Drawing.Size(117, 35);
            this.btnLoadPic.TabIndex = 0;
            this.btnLoadPic.Text = "加载图像";
            this.btnLoadPic.UseVisualStyleBackColor = true;
            this.btnLoadPic.Click += new System.EventHandler(this.btnLoadPic_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.hSmartWindowControl1);
            this.groupBox2.Location = new System.Drawing.Point(445, 38);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(691, 365);
            this.groupBox2.TabIndex = 1;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "车辆检测区域";
            // 
            // hSmartWindowControl1
            // 
            this.hSmartWindowControl1.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.hSmartWindowControl1.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
            this.hSmartWindowControl1.HDoubleClickToFitContent = true;
            this.hSmartWindowControl1.HDrawingObjectsModifier = HalconDotNet.HSmartWindowControl.DrawingObjectsModifier.None;
            this.hSmartWindowControl1.HImagePart = new System.Drawing.Rectangle(0, 0, 640, 480);
            this.hSmartWindowControl1.HKeepAspectRatio = true;
            this.hSmartWindowControl1.HMoveContent = true;
            this.hSmartWindowControl1.HZoomContent = HalconDotNet.HSmartWindowControl.ZoomContent.WheelForwardZoomsIn;
            this.hSmartWindowControl1.Location = new System.Drawing.Point(20, 21);
            this.hSmartWindowControl1.Margin = new System.Windows.Forms.Padding(0);
            this.hSmartWindowControl1.Name = "hSmartWindowControl1";
            this.hSmartWindowControl1.Size = new System.Drawing.Size(654, 325);
            this.hSmartWindowControl1.TabIndex = 0;
            this.hSmartWindowControl1.WindowSize = new System.Drawing.Size(654, 325);
            // 
            // 车辆识别结果区域
            // 
            this.车辆识别结果区域.Controls.Add(this.hSmartWindowControl3);
            this.车辆识别结果区域.Controls.Add(this.label2);
            this.车辆识别结果区域.Controls.Add(this.hSmartWindowControl2);
            this.车辆识别结果区域.Controls.Add(this.label1);
            this.车辆识别结果区域.Location = new System.Drawing.Point(22, 428);
            this.车辆识别结果区域.Name = "车辆识别结果区域";
            this.车辆识别结果区域.Size = new System.Drawing.Size(1114, 240);
            this.车辆识别结果区域.TabIndex = 2;
            this.车辆识别结果区域.TabStop = false;
            this.车辆识别结果区域.Text = "车辆识别结果区域";
            // 
            // hSmartWindowControl3
            // 
            this.hSmartWindowControl3.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.hSmartWindowControl3.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
            this.hSmartWindowControl3.HDoubleClickToFitContent = true;
            this.hSmartWindowControl3.HDrawingObjectsModifier = HalconDotNet.HSmartWindowControl.DrawingObjectsModifier.None;
            this.hSmartWindowControl3.HImagePart = new System.Drawing.Rectangle(0, 0, 640, 480);
            this.hSmartWindowControl3.HKeepAspectRatio = true;
            this.hSmartWindowControl3.HMoveContent = true;
            this.hSmartWindowControl3.HZoomContent = HalconDotNet.HSmartWindowControl.ZoomContent.WheelForwardZoomsIn;
            this.hSmartWindowControl3.Location = new System.Drawing.Point(712, 67);
            this.hSmartWindowControl3.Margin = new System.Windows.Forms.Padding(0);
            this.hSmartWindowControl3.Name = "hSmartWindowControl3";
            this.hSmartWindowControl3.Size = new System.Drawing.Size(374, 128);
            this.hSmartWindowControl3.TabIndex = 3;
            this.hSmartWindowControl3.WindowSize = new System.Drawing.Size(374, 128);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(574, 115);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(135, 15);
            this.label2.TabIndex = 2;
            this.label2.Tag = "";
            this.label2.Text = "识别后的车牌号码:";
            // 
            // hSmartWindowControl2
            // 
            this.hSmartWindowControl2.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.hSmartWindowControl2.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
            this.hSmartWindowControl2.HDoubleClickToFitContent = true;
            this.hSmartWindowControl2.HDrawingObjectsModifier = HalconDotNet.HSmartWindowControl.DrawingObjectsModifier.None;
            this.hSmartWindowControl2.HImagePart = new System.Drawing.Rectangle(0, 0, 640, 480);
            this.hSmartWindowControl2.HKeepAspectRatio = true;
            this.hSmartWindowControl2.HMoveContent = true;
            this.hSmartWindowControl2.HZoomContent = HalconDotNet.HSmartWindowControl.ZoomContent.WheelForwardZoomsIn;
            this.hSmartWindowControl2.Location = new System.Drawing.Point(129, 67);
            this.hSmartWindowControl2.Margin = new System.Windows.Forms.Padding(0);
            this.hSmartWindowControl2.Name = "hSmartWindowControl2";
            this.hSmartWindowControl2.Size = new System.Drawing.Size(374, 128);
            this.hSmartWindowControl2.TabIndex = 1;
            this.hSmartWindowControl2.WindowSize = new System.Drawing.Size(374, 128);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(21, 99);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(105, 15);
            this.label1.TabIndex = 0;
            this.label1.Tag = "";
            this.label1.Text = "定位车牌区域:";
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(61, 4);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1162, 680);
            this.Controls.Add(this.车辆识别结果区域);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.groupBox1.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.车辆识别结果区域.ResumeLayout(false);
            this.车辆识别结果区域.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btnLoadPic;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button btnCarIdentify;
        private System.Windows.Forms.Button btnPicExpose;
        private HalconDotNet.HSmartWindowControl hSmartWindowControl1;
        private System.Windows.Forms.GroupBox 车辆识别结果区域;
        private System.Windows.Forms.Label label2;
        private HalconDotNet.HSmartWindowControl hSmartWindowControl2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private HalconDotNet.HSmartWindowControl hSmartWindowControl3;
        private System.Windows.Forms.Button btnNext;
        private System.Windows.Forms.Button btnPrevious;
    }
}

