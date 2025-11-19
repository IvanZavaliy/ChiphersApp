using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CiphersApp
{
    public partial class Form1 : Form
    {
        bool expandLan = false;
        bool expandCipher = false;

        public Form1()
        {
            InitializeComponent();
        }

        private void ExitButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void SellectLanTimer_Tick(object sender, EventArgs e)
        {
            if (expandLan == false)
            {
                LanDropDownContainer.Height += 15;
                if (LanDropDownContainer.Height >= LanDropDownContainer.MaximumSize.Height)
                {
                    SellectLanTimer.Stop();
                    expandLan = true;
                }
            }
            else
            {
                LanDropDownContainer.Height -= 15;
                if (LanDropDownContainer.Height <= LanDropDownContainer.MinimumSize.Height)
                {
                    SellectLanTimer.Stop();
                    expandLan = false;
                }
            }
        }

        private void SelectLanButton_Click(object sender, EventArgs e)
        {
            SellectLanTimer.Start();
        }

        private void EnButton_Click(object sender, EventArgs e)
        {
            Program.alphabet = Program.EN;
            LanDropDownContainer.Height = 40;
            expandLan = false;
            SelectLanButton.Text = "EN";
        }

        private void UaButton_Click(object sender, EventArgs e)
        {
            Program.alphabet = Program.UA;
            LanDropDownContainer.Height = 40;
            expandLan = false;
            SelectLanButton.Text = "UA";
        }

        private void RuButton_Click(object sender, EventArgs e)
        {
            Program.alphabet = Program.RU;
            LanDropDownContainer.Height = 40;
            expandLan = false;
            SelectLanButton.Text = "RU";
        }

        private void SellectCipherButton_Click(object sender, EventArgs e)
        {
            SellectCipherTimer.Start();
        }

        private void SellectCipherTimer_Tick(object sender, EventArgs e)
        {
            if (expandCipher == false)
            {
                CipherDropDownContainer.Height += 15;
                if (CipherDropDownContainer.Height >= CipherDropDownContainer.MaximumSize.Height)
                {
                    SellectCipherTimer.Stop();
                    expandCipher = true;
                }
            }
            else
            {
                CipherDropDownContainer.Height -= 15;
                if (CipherDropDownContainer.Height <= CipherDropDownContainer.MinimumSize.Height)
                {
                    SellectCipherTimer.Stop();
                    expandCipher = false;
                }
            }
        }

        private void CaesarCipherButton_Click(object sender, EventArgs e)
        {
            CaesarCipherContainer.Visible = true;
            ShiftCipherContainer.Visible = false;
            PalisadeCipherContainer.Visible = false;
            VigenereCipherContainer.Visible = false;
            MetricCipherContainer.Visible = false;
            CipherDropDownContainer.Height = 40;
            expandCipher = false;
            SellectCipherButton.Text = "Caesar cipher";
        }

        private void ShiftCipherButton_Click(object sender, EventArgs e)
        {
            ShiftCipherContainer.Visible = true;
            CaesarCipherContainer.Visible = false;
            PalisadeCipherContainer.Visible = false;
            VigenereCipherContainer.Visible = false;
            MetricCipherContainer.Visible = false;
            CipherDropDownContainer.Height = 40;
            expandCipher = false;
            SellectCipherButton.Text = "Shift cipher";
        }

        private void PalisadeCipherButton_Click(object sender, EventArgs e)
        {
            PalisadeCipherContainer.Visible = true;
            CaesarCipherContainer.Visible = false;
            ShiftCipherContainer.Visible = false;
            VigenereCipherContainer.Visible = false;
            MetricCipherContainer.Visible = false;
            CipherDropDownContainer.Height = 40;
            expandCipher = false;
            SellectCipherButton.Text = "Palisade cipher";
        }

        private void VigenereCipherButton_Click(object sender, EventArgs e)
        {
            VigenereCipherContainer.Visible = true;
            PalisadeCipherContainer.Visible = false;
            CaesarCipherContainer.Visible = false;
            ShiftCipherContainer.Visible = false;
            MetricCipherContainer.Visible = false;
            CipherDropDownContainer.Height = 40;
            expandCipher = false;
            SellectCipherButton.Text = "Vigenere cipher";
        }
        private void MetricCipherButton_Click(object sender, EventArgs e)
        {
            MetricCipherContainer.Visible = true;
            VigenereCipherContainer.Visible = false;
            PalisadeCipherContainer.Visible = false;
            CaesarCipherContainer.Visible = false;
            ShiftCipherContainer.Visible = false;
            CipherDropDownContainer.Height = 40;
            expandCipher = false;
            SellectCipherButton.Text = "Metric cipher";
        }

        private void CaesarCipherEncryptButton_Click(object sender, EventArgs e)
        {
            CaesarCipherResult.Text = Program.CaesarCipher(CaesarCipherInput.Text.ToUpper());
        }

        private void ShiftCipherEncryptButton_Click(object sender, EventArgs e) // wyfsi
        {
            bool dir;

            if (ShiftCipherCheckBox.SelectedIndex == 0)
            {
                dir = true;
            }
            else
            {
                dir = false;
            }

            ShiftCipherOutput.Text = Program.ShiftCipher(ShiftCipherInput.Text.ToUpper(), Convert.ToInt32(ShiftCipherOffsetInput.Text), dir);
        }

        private void ShiftCipherCheckBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            int index = ShiftCipherCheckBox.SelectedIndex;
            int count = ShiftCipherCheckBox.Items.Count;

            for (int i = 0; i < count; i++)
            {
                if (index != i)
                {
                    ShiftCipherCheckBox.SetItemChecked(i, false);
                }
            }
        }

        private void PalisadeCipherEncryptButton_Click(object sender, EventArgs e)
        {
            PalisadeCipherOutput.Text = Program.PalisadeCipher(PalisadeCipherInput.Text.ToUpper(), Convert.ToInt32(PalisadeCipherHeight.Text));
        }

        private void VigenereCipherEncryptButton_Click(object sender, EventArgs e)
        {
            switch (VigenereCipherCheckBox.SelectedIndex)
            {
                case 0:
                    VigenereCipherOutput.Text = Program.VigenereCipher(VigenereCipherInput.Text.ToUpper(), VigenereCipherKeyInput.Text.ToUpper());
                    break;
                case 1:
                    VigenereCipherOutput.Text = Program.ModifiedVigenereCipher(VigenereCipherInput.Text.ToUpper(), VigenereCipherKeyInput.Text.ToUpper());
                    break;
                case 2:
                    VigenereCipherOutput.Text = Program.AutoKeyCipher(VigenereCipherInput.Text.ToUpper(), VigenereCipherKeyInput.Text.ToUpper());
                    break;
            }
        }
        private void VigenereCipherCheckBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            int index = VigenereCipherCheckBox.SelectedIndex;
            int count = VigenereCipherCheckBox.Items.Count;

            for (int i = 0; i < count; i++)
            {
                if (index != i)
                {
                    VigenereCipherCheckBox.SetItemChecked(i, false);
                }
            }
        }

        private void MetricCipherEncryptButton_Click(object sender, EventArgs e)
        {
            MetricCipherOutput.Text = Program.MetricCipher(MetricCipherInput.Text.ToUpper(), MetricCipherKeyInput.Text.ToUpper());
        }
    }
}