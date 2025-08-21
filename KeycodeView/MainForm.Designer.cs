namespace KeycodeView
{
    partial class MainForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            richTextBox1 = new RichTextBox();
            ClearButton = new Button();
            HookStartButton = new Button();
            HookEndButton = new Button();
            SuspendLayout();
            // 
            // richTextBox1
            // 
            richTextBox1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            richTextBox1.Font = new Font("Yu Gothic UI", 12F);
            richTextBox1.HideSelection = false;
            richTextBox1.Location = new Point(12, 39);
            richTextBox1.Name = "richTextBox1";
            richTextBox1.Size = new Size(380, 390);
            richTextBox1.TabIndex = 0;
            richTextBox1.Text = "";
            // 
            // ClearButton
            // 
            ClearButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            ClearButton.Location = new Point(316, 12);
            ClearButton.Name = "ClearButton";
            ClearButton.Size = new Size(75, 23);
            ClearButton.TabIndex = 1;
            ClearButton.Text = "Clear";
            ClearButton.UseVisualStyleBackColor = true;
            ClearButton.Click += ClearButton_Click;
            // 
            // HookStartButton
            // 
            HookStartButton.Location = new Point(12, 12);
            HookStartButton.Name = "HookStartButton";
            HookStartButton.Size = new Size(75, 23);
            HookStartButton.TabIndex = 2;
            HookStartButton.Text = "Hook Start";
            HookStartButton.UseVisualStyleBackColor = true;
            HookStartButton.Click += HookStartButton_Click;
            // 
            // HookEndButton
            // 
            HookEndButton.Location = new Point(93, 12);
            HookEndButton.Name = "HookEndButton";
            HookEndButton.Size = new Size(75, 23);
            HookEndButton.TabIndex = 3;
            HookEndButton.Text = "HookEnd";
            HookEndButton.UseVisualStyleBackColor = true;
            HookEndButton.Click += HookEndButton_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(406, 438);
            Controls.Add(HookEndButton);
            Controls.Add(HookStartButton);
            Controls.Add(ClearButton);
            Controls.Add(richTextBox1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "MainForm";
            Text = "Keycode View";
            ResumeLayout(false);
        }

        #endregion

        private RichTextBox richTextBox1;
        private Button ClearButton;
        private Button HookStartButton;
        private Button HookEndButton;
    }
}
