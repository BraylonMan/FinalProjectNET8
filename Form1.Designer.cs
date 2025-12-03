namespace FinalProjectAdv
{
    partial class Form1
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
            EVALUATE = new Button();
            REVIEWINPUT = new TextBox();
            GOODBUTTON = new RadioButton();
            BADBUTTON = new RadioButton();
            label1 = new Label();
            label2 = new Label();
            GOODRESULT = new RichTextBox();
            BADRESULT = new RichTextBox();
            REVIEWDISPLAYS = new RichTextBox();
            RETRAIN = new Button();
            NEWBADRESULT = new RichTextBox();
            NEWGOODRESULT = new RichTextBox();
            label3 = new Label();
            SuspendLayout();
            // 
            // EVALUATE
            // 
            EVALUATE.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            EVALUATE.Location = new Point(382, 116);
            EVALUATE.Name = "EVALUATE";
            EVALUATE.Size = new Size(90, 47);
            EVALUATE.TabIndex = 0;
            EVALUATE.Text = "Evaluate";
            EVALUATE.UseVisualStyleBackColor = true;
            EVALUATE.Click += button1_Click;
            // 
            // REVIEWINPUT
            // 
            REVIEWINPUT.Location = new Point(12, 116);
            REVIEWINPUT.Multiline = true;
            REVIEWINPUT.Name = "REVIEWINPUT";
            REVIEWINPUT.Size = new Size(364, 47);
            REVIEWINPUT.TabIndex = 3;
            // 
            // GOODBUTTON
            // 
            GOODBUTTON.AutoSize = true;
            GOODBUTTON.Location = new Point(353, 487);
            GOODBUTTON.Name = "GOODBUTTON";
            GOODBUTTON.Size = new Size(73, 24);
            GOODBUTTON.TabIndex = 4;
            GOODBUTTON.TabStop = true;
            GOODBUTTON.Text = "GOOD";
            GOODBUTTON.UseVisualStyleBackColor = true;
            GOODBUTTON.CheckedChanged += GOODBUTTON_CheckedChanged;
            // 
            // BADBUTTON
            // 
            BADBUTTON.AutoSize = true;
            BADBUTTON.Location = new Point(463, 487);
            BADBUTTON.Name = "BADBUTTON";
            BADBUTTON.Size = new Size(60, 24);
            BADBUTTON.TabIndex = 5;
            BADBUTTON.TabStop = true;
            BADBUTTON.Text = "BAD";
            BADBUTTON.UseVisualStyleBackColor = true;
            BADBUTTON.CheckedChanged += BADBUTTON_CheckedChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(22, 94);
            label1.Name = "label1";
            label1.Size = new Size(94, 20);
            label1.TabIndex = 6;
            label1.Text = "Review Input";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(730, 91);
            label2.Name = "label2";
            label2.Size = new Size(84, 20);
            label2.TabIndex = 7;
            label2.Text = "Confidence";
            // 
            // GOODRESULT
            // 
            GOODRESULT.Location = new Point(718, 121);
            GOODRESULT.Name = "GOODRESULT";
            GOODRESULT.Size = new Size(146, 41);
            GOODRESULT.TabIndex = 8;
            GOODRESULT.Text = "";
            // 
            // BADRESULT
            // 
            BADRESULT.Location = new Point(717, 189);
            BADRESULT.Name = "BADRESULT";
            BADRESULT.Size = new Size(146, 47);
            BADRESULT.TabIndex = 9;
            BADRESULT.Text = "";
            // 
            // REVIEWDISPLAYS
            // 
            this.REVIEWDISPLAYS.Location = new System.Drawing.Point(205, 422);
            this.REVIEWDISPLAYS.Name = "REVIEWDISPLAYS";
            this.REVIEWDISPLAYS.Size = new System.Drawing.Size(513, 45);
            this.REVIEWDISPLAYS.TabIndex = 10;
            this.REVIEWDISPLAYS.Text = "";
            this.REVIEWDISPLAYS.TextChanged += new System.EventHandler(this.REVIEWDISPLAYS_TextChanged_1);
            // 
            // RETRAIN
            // 
            RETRAIN.Location = new Point(12, 423);
            RETRAIN.Name = "RETRAIN";
            RETRAIN.Size = new Size(187, 43);
            RETRAIN.TabIndex = 11;
            RETRAIN.Text = "Retrain";
            RETRAIN.UseVisualStyleBackColor = true;
            RETRAIN.Click += RETRAIN_Click;
            // 
            // NEWBADRESULT
            // 
            NEWBADRESULT.Location = new Point(725, 412);
            NEWBADRESULT.Name = "NEWBADRESULT";
            NEWBADRESULT.Size = new Size(146, 47);
            NEWBADRESULT.TabIndex = 14;
            NEWBADRESULT.Text = "";
            // 
            // NEWGOODRESULT
            // 
            NEWGOODRESULT.Location = new Point(725, 352);
            NEWGOODRESULT.Name = "NEWGOODRESULT";
            NEWGOODRESULT.Size = new Size(146, 41);
            NEWGOODRESULT.TabIndex = 13;
            NEWGOODRESULT.Text = "";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(775, 332);
            label3.Name = "label3";
            label3.Size = new Size(118, 20);
            label3.TabIndex = 12;
            label3.Text = "New Confidence";
            // 
            // Form1
            // 
            AllowDrop = true;
            AutoScaleMode = AutoScaleMode.None;
            ClientSize = new Size(968, 622);
            Controls.Add(NEWBADRESULT);
            Controls.Add(NEWGOODRESULT);
            Controls.Add(label3);
            Controls.Add(RETRAIN);
            Controls.Add(REVIEWDISPLAYS);
            Controls.Add(BADRESULT);
            Controls.Add(GOODRESULT);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(BADBUTTON);
            Controls.Add(GOODBUTTON);
            Controls.Add(REVIEWINPUT);
            Controls.Add(EVALUATE);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Button EVALUATE;
        private System.Windows.Forms.TextBox REVIEWINPUT;
        private System.Windows.Forms.RadioButton GOODBUTTON;
        private System.Windows.Forms.RadioButton BADBUTTON;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.RichTextBox GOODRESULT;
        private System.Windows.Forms.RichTextBox BADRESULT;
        private System.Windows.Forms.RichTextBox REVIEWDISPLAYS;
        private System.Windows.Forms.Button RETRAIN;
        private System.Windows.Forms.RichTextBox NEWGOODRESULT;
        private System.Windows.Forms.RichTextBox NEWBADRESULT;
        private System.Windows.Forms.Label label3;
    }
}
