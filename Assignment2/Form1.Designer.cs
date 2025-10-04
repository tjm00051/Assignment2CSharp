namespace Assignment2
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblMake = new Label();
            lblYear = new Label();
            lstMake = new ListBox();
            txtYear = new TextBox();
            grpColor = new GroupBox();
            radBlue = new RadioButton();
            radWhite = new RadioButton();
            radBlack = new RadioButton();
            radRed = new RadioButton();
            grpFeat = new GroupBox();
            chk4WD = new CheckBox();
            chk12Volt = new CheckBox();
            chkCoolingSeats = new CheckBox();
            chkRemoteStart = new CheckBox();
            btnPurchase = new Button();
            lblSum = new Label();
            grpColor.SuspendLayout();
            grpFeat.SuspendLayout();
            SuspendLayout();
            // 
            // lblMake
            // 
            lblMake.AutoSize = true;
            lblMake.Location = new Point(12, 9);
            lblMake.Name = "lblMake";
            lblMake.Size = new Size(96, 15);
            lblMake.TabIndex = 0;
            lblMake.Text = "&Make and Model";
            // 
            // lblYear
            // 
            lblYear.AutoSize = true;
            lblYear.Location = new Point(153, 9);
            lblYear.Name = "lblYear";
            lblYear.Size = new Size(29, 15);
            lblYear.TabIndex = 1;
            lblYear.Text = "&Year";
            // 
            // lstMake
            // 
            lstMake.FormattingEnabled = true;
            lstMake.ItemHeight = 15;
            lstMake.Items.AddRange(new object[] { "Honda Civic", "BMW 325xi", "Subaru WRX STI", "Cheverlot Camaro SS", "McLaren 720s" });
            lstMake.Location = new Point(12, 33);
            lstMake.Name = "lstMake";
            lstMake.Size = new Size(120, 94);
            lstMake.TabIndex = 5;
            lstMake.SelectedIndexChanged += lstMake_SelectedIndexChanged;
            // 
            // txtYear
            // 
            txtYear.Location = new Point(153, 33);
            txtYear.Name = "txtYear";
            txtYear.Size = new Size(100, 23);
            txtYear.TabIndex = 6;
            txtYear.TextChanged += txtYear_TextChanged;
            // 
            // grpColor
            // 
            grpColor.Controls.Add(radBlue);
            grpColor.Controls.Add(radWhite);
            grpColor.Controls.Add(radBlack);
            grpColor.Controls.Add(radRed);
            grpColor.Location = new Point(290, 12);
            grpColor.Name = "grpColor";
            grpColor.Size = new Size(109, 136);
            grpColor.TabIndex = 7;
            grpColor.TabStop = false;
            grpColor.Text = "&Color";
            // 
            // radBlue
            // 
            radBlue.AutoSize = true;
            radBlue.Location = new Point(3, 96);
            radBlue.Name = "radBlue";
            radBlue.Size = new Size(48, 19);
            radBlue.TabIndex = 3;
            radBlue.TabStop = true;
            radBlue.Text = "Blue";
            radBlue.UseVisualStyleBackColor = true;
            radBlue.CheckedChanged += radBlue_CheckedChanged;
            // 
            // radWhite
            // 
            radWhite.AutoSize = true;
            radWhite.Location = new Point(3, 71);
            radWhite.Name = "radWhite";
            radWhite.Size = new Size(56, 19);
            radWhite.TabIndex = 2;
            radWhite.TabStop = true;
            radWhite.Text = "White";
            radWhite.UseVisualStyleBackColor = true;
            radWhite.CheckedChanged += radWhite_CheckedChanged;
            // 
            // radBlack
            // 
            radBlack.AutoSize = true;
            radBlack.Location = new Point(3, 44);
            radBlack.Name = "radBlack";
            radBlack.Size = new Size(53, 19);
            radBlack.TabIndex = 1;
            radBlack.TabStop = true;
            radBlack.Text = "Black";
            radBlack.UseVisualStyleBackColor = true;
            radBlack.CheckedChanged += radBlack_CheckedChanged;
            // 
            // radRed
            // 
            radRed.AutoSize = true;
            radRed.Location = new Point(3, 19);
            radRed.Name = "radRed";
            radRed.Size = new Size(45, 19);
            radRed.TabIndex = 0;
            radRed.TabStop = true;
            radRed.Text = "Red";
            radRed.UseVisualStyleBackColor = true;
            radRed.CheckedChanged += radRed_CheckedChanged;
            // 
            // grpFeat
            // 
            grpFeat.Controls.Add(chk4WD);
            grpFeat.Controls.Add(chk12Volt);
            grpFeat.Controls.Add(chkCoolingSeats);
            grpFeat.Controls.Add(chkRemoteStart);
            grpFeat.Location = new Point(442, 12);
            grpFeat.Name = "grpFeat";
            grpFeat.Size = new Size(109, 136);
            grpFeat.TabIndex = 8;
            grpFeat.TabStop = false;
            grpFeat.Text = "&Features";
            // 
            // chk4WD
            // 
            chk4WD.AutoSize = true;
            chk4WD.Location = new Point(13, 97);
            chk4WD.Name = "chk4WD";
            chk4WD.Size = new Size(51, 19);
            chk4WD.TabIndex = 3;
            chk4WD.Text = "4WD";
            chk4WD.UseVisualStyleBackColor = true;
            // 
            // chk12Volt
            // 
            chk12Volt.AutoSize = true;
            chk12Volt.Location = new Point(13, 71);
            chk12Volt.Name = "chk12Volt";
            chk12Volt.Size = new Size(92, 19);
            chk12Volt.TabIndex = 2;
            chk12Volt.Text = "12v Plug In's";
            chk12Volt.UseVisualStyleBackColor = true;
            // 
            // chkCoolingSeats
            // 
            chkCoolingSeats.AutoSize = true;
            chkCoolingSeats.Location = new Point(13, 47);
            chkCoolingSeats.Name = "chkCoolingSeats";
            chkCoolingSeats.Size = new Size(98, 19);
            chkCoolingSeats.TabIndex = 1;
            chkCoolingSeats.Text = "Cooling Seats";
            chkCoolingSeats.UseVisualStyleBackColor = true;
            // 
            // chkRemoteStart
            // 
            chkRemoteStart.AutoSize = true;
            chkRemoteStart.Location = new Point(13, 22);
            chkRemoteStart.Name = "chkRemoteStart";
            chkRemoteStart.Size = new Size(94, 19);
            chkRemoteStart.TabIndex = 0;
            chkRemoteStart.Text = "Remote Start";
            chkRemoteStart.UseVisualStyleBackColor = true;
            // 
            // btnPurchase
            // 
            btnPurchase.Location = new Point(57, 240);
            btnPurchase.Name = "btnPurchase";
            btnPurchase.RightToLeft = RightToLeft.No;
            btnPurchase.Size = new Size(75, 23);
            btnPurchase.TabIndex = 9;
            btnPurchase.Text = "&Purchase";
            btnPurchase.UseVisualStyleBackColor = true;
            btnPurchase.Click += btnPurchase_Click;
            // 
            // lblSum
            // 
            lblSum.AutoSize = true;
            lblSum.BorderStyle = BorderStyle.FixedSingle;
            lblSum.Location = new Point(254, 240);
            lblSum.Name = "lblSum";
            lblSum.Size = new Size(60, 17);
            lblSum.TabIndex = 10;
            lblSum.Text = "Summary";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblSum);
            Controls.Add(btnPurchase);
            Controls.Add(grpFeat);
            Controls.Add(grpColor);
            Controls.Add(txtYear);
            Controls.Add(lstMake);
            Controls.Add(lblYear);
            Controls.Add(lblMake);
            Name = "MainForm";
            Text = "Assignment 2";
            grpColor.ResumeLayout(false);
            grpColor.PerformLayout();
            grpFeat.ResumeLayout(false);
            grpFeat.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblMake;
        private Label lblYear;
        private ListBox lstMake;
        private TextBox txtYear;
        private GroupBox grpColor;
        private RadioButton radRed;
        private RadioButton radBlack;
        private RadioButton radWhite;
        private RadioButton radBlue;
        private GroupBox grpFeat;
        private CheckBox chk4WD;
        private CheckBox chk12Volt;
        private CheckBox chkCoolingSeats;
        private CheckBox chkRemoteStart;
        private Button btnPurchase;
        private Label lblSum;

    }
}
