using Microsoft.ML;
using MLModel1_ConsoleApp3;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FinalProjectAdv
{
    public partial class Form1 : Form


    {
        private void RetrainModel()
        {
            var mlContext = new MLContext();

            var trainingData = feedbackData.Select(fd => new MLModel1.ModelInput
            {
                Col0 = fd.Text,
                Label = float.Parse(fd.Label)
            });

            var trainDataView = mlContext.Data.LoadFromEnumerable(trainingData);

            var pipeline = mlContext.Transforms.Text.FeaturizeText("Features", nameof(MLModel1.ModelInput.Col0))
                .Append(mlContext.BinaryClassification.Trainers.SdcaLogisticRegression(labelColumnName: "Label", featureColumnName: "Features"));

            var model = pipeline.Fit(trainDataView);

            // hand off to MLModel1
            MLModel1.UpdateModel(model, mlContext);

            MessageBox.Show("Model retrained with feedback!");
        }

        public Form1()
        {

            InitializeComponent();
        }
        private List<(string Text, string Label)> feedbackData = new();

        private void button1_Click(object sender, EventArgs e)
        {
            // 1. Get text from UI
            string inputText = REVIEWINPUT.Text;
            if (string.IsNullOrWhiteSpace(inputText))
            {
                MessageBox.Show("Enter a review first.");
                return;
            }

            // 2. Build model input
            var input = new MLModel1.ModelInput()
            {
                Col0 = inputText
            };

            // 3. Get all label scores
            var scores = MLModel1.PredictAllLabels(input);

            // 4. Extract good/bad using the label names returned by ML.NET
            float goodScore = 0;
            float badScore = 0;

            foreach (var kv in scores)
            {
                if (kv.Key == "1")        // positive
                    goodScore = kv.Value * 100f;

                if (kv.Key == "0")        // negative
                    badScore = kv.Value * 100f;
            }

            // 5. Update UI labels
            GOODRESULT.Text = $"{goodScore:F2}% positive";
            BADRESULT.Text = $"{badScore:F2}% negative";
        }

        private void GOODBUTTON_CheckedChanged(object sender, EventArgs e)
        {
            if (GOODBUTTON.Checked)
            {
                feedbackData.Add((REVIEWINPUT.Text, "1")); // POSITIVE
                REVIEWDISPLAYS.Text = "Marked as GOOD and added to training data.";
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void REVIEWINPUT_TextChanged(object sender, EventArgs e)
        {

        }

        private void GOODRESULT_TextChanged(object sender, EventArgs e)
        {

        }

        private void BADRESULT_TextChanged(object sender, EventArgs e)
        {

        }

        private void NEWGOODRESULT_TextChanged(object sender, EventArgs e)
        {

        }

        private void NEWBADRESULT_TextChanged(object sender, EventArgs e)
        {

        }

        private void RETRAIN_Click(object sender, EventArgs e)
        {
            string inputText = REVIEWINPUT.Text;
            if (string.IsNullOrWhiteSpace(inputText))
            {
                MessageBox.Show("Enter a review first.");
                return;
            }

            string label = null;
            if (GOODBUTTON.Checked)
                label = "1";   // positive
            else if (BADBUTTON.Checked)
                label = "0";   // negative
            else
            {
                MessageBox.Show("Select Good or Bad before retraining.");
                return;
            }

            // Save feedback
            feedbackData.Add((inputText, label));

            // Redisplay review in REVIEWDISPLAYS
            REVIEWDISPLAYS.Text += $"{inputText} => {label}\r\n";

            // Retrain model
            RetrainModel();
        }

        private void REVIEWDISPLAYS_TextChanged(object sender, EventArgs e)
        {

        }

        private void BADBUTTON_CheckedChanged(object sender, EventArgs e)
        {
            if (BADBUTTON.Checked)
            {
                feedbackData.Add((REVIEWINPUT.Text, "0")); // NEGATIVE
                REVIEWDISPLAYS.Text = "Marked as BAD and added to training data.";
            }
        }

        private void REVIEWDISPLAYS_TextChanged_1(object sender, EventArgs e)
        {
            // Leave empty — needed only so Designer does not crash
        }
    }
}
