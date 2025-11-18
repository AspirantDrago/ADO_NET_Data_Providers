namespace ADO_NET_Data_Providers
{
    partial class Form1
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.dataGridView = new System.Windows.Forms.DataGridView();
            this.comboBoxProviders = new System.Windows.Forms.ComboBox();
            this.connBtn = new System.Windows.Forms.Button();
            this.textBoxQuery = new System.Windows.Forms.TextBox();
            this.queryButton = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView
            // 
            this.dataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView.Location = new System.Drawing.Point(18, 205);
            this.dataGridView.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.dataGridView.Name = "dataGridView";
            this.dataGridView.Size = new System.Drawing.Size(850, 330);
            this.dataGridView.TabIndex = 0;
            // 
            // comboBoxProviders
            // 
            this.comboBoxProviders.FormattingEnabled = true;
            this.comboBoxProviders.Location = new System.Drawing.Point(18, 14);
            this.comboBoxProviders.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.comboBoxProviders.Name = "comboBoxProviders";
            this.comboBoxProviders.Size = new System.Drawing.Size(625, 28);
            this.comboBoxProviders.TabIndex = 1;
            // 
            // connBtn
            // 
            this.connBtn.Location = new System.Drawing.Point(669, 14);
            this.connBtn.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.connBtn.Name = "connBtn";
            this.connBtn.Size = new System.Drawing.Size(199, 35);
            this.connBtn.TabIndex = 2;
            this.connBtn.Text = "Подключиться";
            this.connBtn.UseVisualStyleBackColor = true;
            this.connBtn.Click += new System.EventHandler(this.connBtn_Click);
            // 
            // textBoxQuery
            // 
            this.textBoxQuery.Enabled = false;
            this.textBoxQuery.Location = new System.Drawing.Point(18, 62);
            this.textBoxQuery.Multiline = true;
            this.textBoxQuery.Name = "textBoxQuery";
            this.textBoxQuery.Size = new System.Drawing.Size(625, 135);
            this.textBoxQuery.TabIndex = 3;
            // 
            // queryButton
            // 
            this.queryButton.Enabled = false;
            this.queryButton.Location = new System.Drawing.Point(669, 62);
            this.queryButton.Name = "queryButton";
            this.queryButton.Size = new System.Drawing.Size(199, 135);
            this.queryButton.TabIndex = 4;
            this.queryButton.Text = "Выполнить";
            this.queryButton.UseVisualStyleBackColor = true;
            this.queryButton.Click += new System.EventHandler(this.queryButton_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(881, 549);
            this.Controls.Add(this.queryButton);
            this.Controls.Add(this.textBoxQuery);
            this.Controls.Add(this.connBtn);
            this.Controls.Add(this.comboBoxProviders);
            this.Controls.Add(this.dataGridView);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "Form1";
            this.Text = "Form1";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.Form1_FormClosed);
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView;
        private System.Windows.Forms.ComboBox comboBoxProviders;
        private System.Windows.Forms.Button connBtn;
        private System.Windows.Forms.TextBox textBoxQuery;
        private System.Windows.Forms.Button queryButton;
    }
}

