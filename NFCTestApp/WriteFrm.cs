using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NFCTestApp
{
    public partial class WriteFrm : Form
    {
        public WriteFrm()
        {
            InitializeComponent();
        }

        private void writeBtn_Click(object sender, EventArgs e)
        {
            byte[] byteData;
            if (mainTabCnt.SelectedIndex == 0)
            {
                byteData = Encoding.UTF8.GetBytes(stringTxt.Text);
            }
            else if(mainTabCnt.SelectedIndex == 1)
            {
                byteData = BitConverter.GetBytes((int)numberNum.Value);
            }
            else
            {
                byteData = Enumerable.Range(0, hexTxt.Text.Length / 2)
                        .Select(i => Convert.ToByte(hexTxt.Text.Substring(i * 2, 2), 16))
                        .ToArray();
            }
            using (var nfc = new NfcReader()) {
                var result = nfc.Connect();
                if (result.state == 0) {
                    if (pageSelectChk.Checked)
                    {
                        if (byteData.Length <= ((((int)maxNum.Value - (int)minNum.Value) + 1) * 4))
                        {
                            nfc.PageWrite(byteData, (int)minNum.Value-4);
                            MessageBox.Show(
                                "書き込みが完了しました！",
                                "システム",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);
                        }
                        else
                        {
                            MessageBox.Show(
                                "書き込み容量が大きすぎます！",
                                "エラー",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
                        }
                    }
                    else
                    {
                        if (byteData.Length <= (((125 - 0) + 1) * 4))
                        {
                            nfc.StringWrite(byteData);
                            MessageBox.Show(
                                "書き込みが完了しました！",
                                "システム",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);
                        }
                        else
                        {
                            MessageBox.Show(
                                "書き込み容量が大きすぎます！",
                                "エラー",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
                        }
                    }
                }
                else
                {
                    MessageBox.Show(
                        result.errCode,
                        "エラー",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);

                    return;
                }
            }
        }

        private void maxNum_ValueChanged(object sender, EventArgs e)
        {
            minNum.Maximum = maxNum.Value;
        }

        private void minNum_ValueChanged(object sender, EventArgs e)
        {
            maxNum.Minimum = minNum.Value;
        }
    }
}
