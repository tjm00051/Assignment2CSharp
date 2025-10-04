namespace Assignment2
{
    public partial class MainForm : Form
    {
        public enum CarColor
        {
            Red,
            Black,
            White,
            Blue
        }
        private CarColor selectedColor;
        public MainForm()
        {
            InitializeComponent();
        }

        private void lblSum_Click(object sender, EventArgs e)
        {

        }

        private void lstMake_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtYear_TextChanged(object sender, EventArgs e)
        {

        }

        private void radRed_CheckedChanged(object sender, EventArgs e)
        {
            if (radRed.Checked)
                selectedColor = CarColor.Red;
        }
        private void radBlack_CheckedChanged(object sender, EventArgs e)
        {
            if (radBlack.Checked)
                selectedColor = CarColor.Black;
        }
        private void radWhite_CheckedChanged(object sender, EventArgs e)
        {
            if (radWhite.Checked)
                selectedColor = CarColor.White;
        }
        private void radBlue_CheckedChanged(object sender, EventArgs e)
        {
            if (radBlue.Checked)
                selectedColor = CarColor.Blue;
        }

        private void btnPurchase_Click(object sender, EventArgs e)
        {
            lblSum.ForeColor = Color.Black;
            if (!int.TryParse(txtYear.Text, out int year))
            {
                lblSum.ForeColor = Color.Red;
                lblSum.Text = "Error: Please enter a valid year.";
                return;
            }
            if (lstMake.SelectedItem == null)
            {
                lblSum.ForeColor = Color.Red;
                lblSum.Text = "Error: Please select a make and model.";
                return;
            }
            string makeModel = lstMake.SelectedItem.ToString();

            
            List<string> feats = new List<string>();
            if (chkRemoteStart.Checked) feats.Add("Remote Start");
            if (chkCoolingSeats.Checked) feats.Add("Cooling Seats");
            if (chk12Volt.Checked) feats.Add("12V Plug-in");
            if (chk4WD.Checked) feats.Add("4WD");

            string featureSummary = feats.Count > 0 ? string.Join(", ", feats) : "No extra features";


            string colorText = "";
            switch (selectedColor)
            {
                case CarColor.Red: colorText = "Red"; break;
                case CarColor.Black: colorText = "Black"; break;
                case CarColor.White: colorText = "White"; break;
                case CarColor.Blue: colorText = "Blue"; break;
                default: colorText = "N/A"; break;
            }
            lblSum.Text = $"You have purchased a {colorText} {year} {makeModel} with the following features: {featureSummary}";

        }
    }
}
