namespace SierraMikrotikMonitoring
{
    partial class Dashboard
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnGetClients = new Button();
            listBoxClients = new ListBox();
            SuspendLayout();
            // 
            // btnGetClients
            // 
            btnGetClients.Location = new Point(109, 32);
            btnGetClients.Name = "btnGetClients";
            btnGetClients.Size = new Size(75, 23);
            btnGetClients.TabIndex = 0;
            btnGetClients.Text = "button1";
            btnGetClients.UseVisualStyleBackColor = true;
            // 
            // listBoxClients
            // 
            listBoxClients.FormattingEnabled = true;
            listBoxClients.Location = new Point(21, 61);
            listBoxClients.Name = "listBoxClients";
            listBoxClients.Size = new Size(255, 379);
            listBoxClients.TabIndex = 1;
            // 
            // Dashboard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(listBoxClients);
            Controls.Add(btnGetClients);
            Name = "Dashboard";
            Text = "Dashboard";
            ResumeLayout(false);
        }

        #endregion

        private Button btnGetClients;
        private ListBox listBoxClients;
    }
}