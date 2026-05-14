using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace NFCTestApp
{
    public partial class MainFrm : Form
    {
        private List<byte[]> matByte = null;

        private readonly string[] spIndexStr =
        {
            "UID/BCC",
            "UID",
            "UID/Internal",
            "LOCK/OTP",
            "PWD/PACK",
            "PWD/PACK",
            "SETTING",
            "SETTING",
            "SETTING",
            "LOCK CONFIG"
        };

        // ===== キャッシュ =====

        private readonly List<Label> byteLabels =
            new List<Label>();

        private readonly Font pageFont =
            new Font("ＭＳ 明朝", 12F);

        private readonly Font indexFont =
            new Font("ＭＳ 明朝",8F);
        // ====================

        public MainFrm()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            CreatePagePanels();
        }

        // =========================
        // 初回のみPanel生成
        // =========================

        private void CreatePagePanels()
        {
            allPagesPanel.SuspendLayout();

            allPagesPanel.Controls.Clear();

            int spIndex = 0;

            for (int i = 0; i <= 135; i++)
            {
                bool lockFlag = false;

                string pageName = $"PAGE {i}";

                if (i < 4 || i > 129)
                {
                    pageName += $"[{spIndexStr[spIndex]}]";
                    spIndex++;
                    lockFlag = true;
                }
                else
                {
                    pageName += "[Free Area]";
                }

                FlowLayoutPanel pagePanel =
                    new FlowLayoutPanel();

                pagePanel.Size = new Size(142, 66);
                pagePanel.BorderStyle =
                    BorderStyle.FixedSingle;

                pagePanel.Padding = new Padding(0);

                pagePanel.BackColor =
                    lockFlag
                    ? SystemColors.AppWorkspace
                    : SystemColors.ActiveCaption;

                // ===== index label =====

                Label indexLbl = new Label();

                indexLbl.Size = new Size(134, 20);

                indexLbl.BackColor =
                    SystemColors.ButtonFace;

                indexLbl.BorderStyle =
                    BorderStyle.FixedSingle;

                indexLbl.TextAlign =
                    ContentAlignment.MiddleCenter;

                indexLbl.Margin =
                    new Padding(3, 3, 3, 0);

                indexLbl.Text = pageName;

                indexLbl.Font = indexFont;
                // ===== byte label =====

                Label byteLbl = new Label();

                byteLbl.Size = new Size(134, 35);

                byteLbl.BackColor =
                    SystemColors.ControlLight;

                byteLbl.BorderStyle =
                    BorderStyle.Fixed3D;

                byteLbl.TextAlign =
                    ContentAlignment.MiddleCenter;

                byteLbl.Margin = new Padding(3);

                byteLbl.Font = pageFont;

                byteLbl.Text = "00-00-00-00";

                // ======================

                pagePanel.Controls.Add(indexLbl);
                pagePanel.Controls.Add(byteLbl);

                allPagesPanel.Controls.Add(pagePanel);

                byteLabels.Add(byteLbl);
            }

            allPagesPanel.AutoScrollMinSize =
                new Size(0, ((136 / 5) * (66 + 6) + 6));

            allPagesPanel.ResumeLayout();
        }

        // =========================
        // テキスト更新だけ
        // =========================

        private void PageUpdate(List<byte[]> newData)
        {
            matByte = newData;

            int count =
                Math.Min(matByte.Count, byteLabels.Count);

            for (int i = 0; i < count; i++)
            {
                byteLabels[i].Text =
                    BitConverter.ToString(matByte[i]);
            }
        }

        private void updateBtn_Click(
            object sender,
            EventArgs e)
        {
            try
            {
                using (var nfc = new NfcReader())
                {
                    var result = nfc.Connect();

                    if (result.state != 0)
                    {
                        MessageBox.Show(
                            result.errCode,
                            "エラー",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);

                        return;
                    }

                    PageUpdate(
                        nfc.ReadSystemMatrix());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "例外",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void timerReadTrigger_Tick(
            object sender,
            EventArgs e)
        {
            if (!spReadTrigger.Checked)
            {
                return;
            }

            try
            {
                using (var nfc = new NfcReader())
                {
                    var result = nfc.Connect();

                    if (result.state != 0)
                    {
                        return;
                    }

                    // 初回
                    if (matByte == null)
                    {
                        PageUpdate(
                            nfc.ReadSystemMatrix());

                        return;
                    }

                    byte[] current =
                        matByte
                        .SelectMany(x => x)
                        .ToArray();

                    byte[] latest =
                        nfc.ReadAllPages();

                    if (!current.SequenceEqual(latest))
                    {
                        PageUpdate(
                            nfc.ReadSystemMatrix());
                    }
                }
            }
            catch
            {
                // タイマー暴走防止
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form frm = new WriteFrm();
            frm.Show();
        }
    }
}