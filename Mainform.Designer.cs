namespace SENG160_HighLow
{
    partial class Mainform
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
		///  Required method for Designer support - do not modify
		///  the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
			BtnSubmit = new Button();
			LblInfo = new Label();
			numericUpDown1 = new NumericUpDown();
			((System.ComponentModel.ISupportInitialize)numericUpDown1).BeginInit();
			SuspendLayout();
			// 
			// BtnSubmit
			// 
			BtnSubmit.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
			BtnSubmit.BackColor = Color.FromArgb(192, 255, 192);
			BtnSubmit.FlatStyle = FlatStyle.Flat;
			BtnSubmit.Location = new Point(283, 127);
			BtnSubmit.Name = "BtnSubmit";
			BtnSubmit.Size = new Size(75, 23);
			BtnSubmit.TabIndex = 0;
			BtnSubmit.Text = "Submit";
			BtnSubmit.UseVisualStyleBackColor = false;
			BtnSubmit.Click += BtnSubmit_Click;
			// 
			// LblInfo
			// 
			LblInfo.Font = new Font("Sitka Small", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
			LblInfo.Location = new Point(12, 9);
			LblInfo.Name = "LblInfo";
			LblInfo.Size = new Size(471, 102);
			LblInfo.TabIndex = 2;
			LblInfo.Text = "Guess a number between 1 and 1000";
			LblInfo.TextAlign = ContentAlignment.MiddleCenter;
			// 
			// numericUpDown1
			// 
			numericUpDown1.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
			numericUpDown1.Location = new Point(117, 127);
			numericUpDown1.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
			numericUpDown1.Name = "numericUpDown1";
			numericUpDown1.Size = new Size(120, 23);
			numericUpDown1.TabIndex = 3;
			// 
			// Mainform
			// 
			AutoScaleDimensions = new SizeF(7F, 15F);
			AutoScaleMode = AutoScaleMode.Font;
			BackColor = Color.White;
			ClientSize = new Size(495, 162);
			Controls.Add(numericUpDown1);
			Controls.Add(LblInfo);
			Controls.Add(BtnSubmit);
			Name = "Mainform";
			Text = "Higher Lower Game";
			((System.ComponentModel.ISupportInitialize)numericUpDown1).EndInit();
			ResumeLayout(false);
		}

		#endregion

		private Button BtnSubmit;
		private Label LblInfo;
		private NumericUpDown numericUpDown1;
	}
}
