#define NO_PLOT  // comment out to enable plotting routines
using System;
using System.Windows.Forms;
using System.Globalization;

namespace SMU_UI

{
    public partial class Form1 : Form
    {
        public Form1()
        {



            InitializeComponent();
        }

        // === Button Event Handlers ===

        // Routine 1 (fixed 1 kΩ)
        private void btnRoutine1_Click(object sender, EventArgs e)
        {
            ProgramAuto.RunAuto(new string[] { "1000" });
        }

        // Routine 2 (user-entered resistor)
        private void btnRoutine2_Click(object sender, EventArgs e)
        {
            if (double.TryParse(txtResistor.Text.Trim(),
                NumberStyles.Float, CultureInfo.InvariantCulture, out double r))
            {
                // pass as string[] as RunAuto expects
                ProgramAuto.RunAuto(new string[] { r.ToString("G10", 
                    CultureInfo.InvariantCulture) });
            }
            else
            {
                MessageBox.Show("Enter a valid resistor value in ohms (e.g., 9100).",
                                "Invalid Input", MessageBoxButtons.OK, 
                                MessageBoxIcon.Warning);
            }
        }

        private void btnRoutine3_Click(object sender, EventArgs e)
        {
            ProgramAuto.RunBipolarSweep();   // -V → +V → 0
        }

        private void btnRoutine4_Click(object sender, EventArgs e)
        {
            ProgramAuto.RunPulsedSweep();    // pulsed IV
        }

        private void btnRoutine5_Click(object sender, EventArgs e)
        {
            ProgramAuto.RunDeltaResistance(); // Δ-mode resistance
        }

        private void btnRoutine6_Click(object sender, EventArgs e)
        {
            string csv = "drift.csv"; // local save
            ProgramAuto.RunDrift(csv, points: 100, intervalMs: 200);
        }

        private void btnRoutine7_Click(object sender, EventArgs e)
        {
            ProgramAuto.RunNoiseAtZeroV_Simple(points: 200, delay_s: 0.05);
        }

        private void btnRoutine8_Click(object sender, EventArgs e)
        {
            ProgramAuto.RunVoltageLog("voltage_log.csv", 
                durationSec: 5, sampleMs: 100);
        }

        private void btnRoutine9_Click(object sender, EventArgs e)
        {
#if !NO_PLOT
            ProgramAuto.RunRvsPower("R_vs_P.csv"); // extra routine
#endif

        }

        private void btnRoutine10_Click(object sender, EventArgs e)
        {
#if !NO_PLOT
            ProgramAuto.RunThresholdFinder("IV_threshold.csv"); // placeholder routine (can adapt later)
#endif
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void txtResistor_TextChanged(object sender, EventArgs e)
        {

        }

        private void toolStripStatusLabel1_Click(object sender, EventArgs e)
        {

        }
        private void btnOpenFolder_Click(object sender, EventArgs e)
        {
            try
            {
                string desktop = Environment.GetFolderPath(Environment.
                    SpecialFolder.Desktop);
                var psi = new System.Diagnostics.ProcessStartInfo
                {
                    FileName = desktop,
                    UseShellExecute = true
                };
                System.Diagnostics.Process.Start(psi);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Open Folder", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
