namespace NFCTestApp
{
    partial class WriteFrm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.pageSelectChk = new System.Windows.Forms.CheckBox();
            this.writeBtn = new System.Windows.Forms.Button();
            this.maxNum = new System.Windows.Forms.NumericUpDown();
            this.mainTabCnt = new System.Windows.Forms.TabControl();
            this.stringTab = new System.Windows.Forms.TabPage();
            this.stringTxt = new System.Windows.Forms.TextBox();
            this.numberTab = new System.Windows.Forms.TabPage();
            this.numberNum = new System.Windows.Forms.NumericUpDown();
            this.hexTab = new System.Windows.Forms.TabPage();
            this.hexTxt = new System.Windows.Forms.TextBox();
            this.minNum = new System.Windows.Forms.NumericUpDown();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.maxNum)).BeginInit();
            this.mainTabCnt.SuspendLayout();
            this.stringTab.SuspendLayout();
            this.numberTab.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numberNum)).BeginInit();
            this.hexTab.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.minNum)).BeginInit();
            this.SuspendLayout();
            // 
            // pageSelectChk
            // 
            this.pageSelectChk.AutoSize = true;
            this.pageSelectChk.Location = new System.Drawing.Point(325, 204);
            this.pageSelectChk.Name = "pageSelectChk";
            this.pageSelectChk.Size = new System.Drawing.Size(161, 16);
            this.pageSelectChk.TabIndex = 0;
            this.pageSelectChk.Text = "ページ数を指定して書き込み";
            this.pageSelectChk.UseVisualStyleBackColor = true;
            // 
            // writeBtn
            // 
            this.writeBtn.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.writeBtn.Location = new System.Drawing.Point(709, 200);
            this.writeBtn.Name = "writeBtn";
            this.writeBtn.Size = new System.Drawing.Size(75, 23);
            this.writeBtn.TabIndex = 1;
            this.writeBtn.Text = "書き込み";
            this.writeBtn.UseVisualStyleBackColor = true;
            this.writeBtn.Click += new System.EventHandler(this.writeBtn_Click);
            // 
            // maxNum
            // 
            this.maxNum.Location = new System.Drawing.Point(626, 203);
            this.maxNum.Maximum = new decimal(new int[] {
            129,
            0,
            0,
            0});
            this.maxNum.Minimum = new decimal(new int[] {
            4,
            0,
            0,
            0});
            this.maxNum.Name = "maxNum";
            this.maxNum.Size = new System.Drawing.Size(77, 19);
            this.maxNum.TabIndex = 2;
            this.maxNum.Value = new decimal(new int[] {
            4,
            0,
            0,
            0});
            this.maxNum.ValueChanged += new System.EventHandler(this.maxNum_ValueChanged);
            // 
            // mainTabCnt
            // 
            this.mainTabCnt.Controls.Add(this.stringTab);
            this.mainTabCnt.Controls.Add(this.numberTab);
            this.mainTabCnt.Controls.Add(this.hexTab);
            this.mainTabCnt.Location = new System.Drawing.Point(12, 12);
            this.mainTabCnt.Name = "mainTabCnt";
            this.mainTabCnt.SelectedIndex = 0;
            this.mainTabCnt.Size = new System.Drawing.Size(776, 182);
            this.mainTabCnt.TabIndex = 7;
            // 
            // stringTab
            // 
            this.stringTab.Controls.Add(this.stringTxt);
            this.stringTab.Location = new System.Drawing.Point(4, 22);
            this.stringTab.Name = "stringTab";
            this.stringTab.Padding = new System.Windows.Forms.Padding(3);
            this.stringTab.Size = new System.Drawing.Size(768, 156);
            this.stringTab.TabIndex = 0;
            this.stringTab.Text = "文字列で書き込み";
            this.stringTab.UseVisualStyleBackColor = true;
            // 
            // stringTxt
            // 
            this.stringTxt.Font = new System.Drawing.Font("MS UI Gothic", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.stringTxt.Location = new System.Drawing.Point(6, 6);
            this.stringTxt.Multiline = true;
            this.stringTxt.Name = "stringTxt";
            this.stringTxt.Size = new System.Drawing.Size(756, 144);
            this.stringTxt.TabIndex = 0;
            // 
            // numberTab
            // 
            this.numberTab.Controls.Add(this.numberNum);
            this.numberTab.Location = new System.Drawing.Point(4, 22);
            this.numberTab.Name = "numberTab";
            this.numberTab.Padding = new System.Windows.Forms.Padding(3);
            this.numberTab.Size = new System.Drawing.Size(768, 156);
            this.numberTab.TabIndex = 1;
            this.numberTab.Text = "10進数を書き込み";
            this.numberTab.UseVisualStyleBackColor = true;
            // 
            // numberNum
            // 
            this.numberNum.Font = new System.Drawing.Font("MS UI Gothic", 72F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.numberNum.Increment = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.numberNum.Location = new System.Drawing.Point(6, 6);
            this.numberNum.Maximum = new decimal(new int[] {
            276447231,
            23283,
            0,
            0});
            this.numberNum.Minimum = new decimal(new int[] {
            276447231,
            23283,
            0,
            -2147483648});
            this.numberNum.Name = "numberNum";
            this.numberNum.Size = new System.Drawing.Size(756, 103);
            this.numberNum.TabIndex = 0;
            // 
            // hexTab
            // 
            this.hexTab.Controls.Add(this.hexTxt);
            this.hexTab.Location = new System.Drawing.Point(4, 22);
            this.hexTab.Name = "hexTab";
            this.hexTab.Size = new System.Drawing.Size(768, 156);
            this.hexTab.TabIndex = 2;
            this.hexTab.Text = "16進数を書き込み";
            this.hexTab.UseVisualStyleBackColor = true;
            // 
            // hexTxt
            // 
            this.hexTxt.Font = new System.Drawing.Font("MS UI Gothic", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.hexTxt.Location = new System.Drawing.Point(6, 6);
            this.hexTxt.Multiline = true;
            this.hexTxt.Name = "hexTxt";
            this.hexTxt.Size = new System.Drawing.Size(756, 144);
            this.hexTxt.TabIndex = 1;
            // 
            // minNum
            // 
            this.minNum.Location = new System.Drawing.Point(514, 203);
            this.minNum.Maximum = new decimal(new int[] {
            125,
            0,
            0,
            0});
            this.minNum.Minimum = new decimal(new int[] {
            4,
            0,
            0,
            0});
            this.minNum.Name = "minNum";
            this.minNum.Size = new System.Drawing.Size(77, 19);
            this.minNum.TabIndex = 6;
            this.minNum.Value = new decimal(new int[] {
            4,
            0,
            0,
            0});
            this.minNum.ValueChanged += new System.EventHandler(this.minNum_ValueChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(597, 208);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(23, 12);
            this.label1.TabIndex = 8;
            this.label1.Text = "から";
            // 
            // WriteFrm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 234);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.mainTabCnt);
            this.Controls.Add(this.minNum);
            this.Controls.Add(this.maxNum);
            this.Controls.Add(this.writeBtn);
            this.Controls.Add(this.pageSelectChk);
            this.Name = "WriteFrm";
            this.Text = "WriteFrm";
            ((System.ComponentModel.ISupportInitialize)(this.maxNum)).EndInit();
            this.mainTabCnt.ResumeLayout(false);
            this.stringTab.ResumeLayout(false);
            this.stringTab.PerformLayout();
            this.numberTab.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.numberNum)).EndInit();
            this.hexTab.ResumeLayout(false);
            this.hexTab.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.minNum)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.CheckBox pageSelectChk;
        private System.Windows.Forms.Button writeBtn;
        private System.Windows.Forms.NumericUpDown maxNum;
        private System.Windows.Forms.TabControl mainTabCnt;
        private System.Windows.Forms.TabPage stringTab;
        private System.Windows.Forms.TabPage numberTab;
        private System.Windows.Forms.NumericUpDown minNum;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TabPage hexTab;
        private System.Windows.Forms.TextBox stringTxt;
        private System.Windows.Forms.NumericUpDown numberNum;
        private System.Windows.Forms.TextBox hexTxt;
    }
}