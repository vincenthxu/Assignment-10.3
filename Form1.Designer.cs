namespace Assignment_10._3
{
    partial class Form1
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
            carsGridView = new DataGridView();
            labelVIN = new Label();
            textBoxVIN = new TextBox();
            textBoxMake = new TextBox();
            labelMake = new Label();
            textBoxModel = new TextBox();
            labelModel = new Label();
            textBoxYear = new TextBox();
            labelYear = new Label();
            textBoxPrice = new TextBox();
            labelPrice = new Label();
            buttonAdd = new Button();
            buttonUpdate = new Button();
            buttonGet = new Button();
            Delete = new Button();
            ((System.ComponentModel.ISupportInitialize)carsGridView).BeginInit();
            SuspendLayout();
            // 
            // carsGridView
            // 
            carsGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            carsGridView.Location = new Point(0, 0);
            carsGridView.Name = "carsGridView";
            carsGridView.RowHeadersWidth = 62;
            carsGridView.Size = new Size(567, 438);
            carsGridView.TabIndex = 0;
            // 
            // labelVIN
            // 
            labelVIN.AutoSize = true;
            labelVIN.Location = new Point(573, 31);
            labelVIN.Name = "labelVIN";
            labelVIN.Size = new Size(41, 25);
            labelVIN.TabIndex = 1;
            labelVIN.Text = "VIN";
            // 
            // textBoxVIN
            // 
            textBoxVIN.Location = new Point(638, 28);
            textBoxVIN.Name = "textBoxVIN";
            textBoxVIN.Size = new Size(254, 31);
            textBoxVIN.TabIndex = 6;
            // 
            // textBoxMake
            // 
            textBoxMake.Location = new Point(638, 65);
            textBoxMake.Name = "textBoxMake";
            textBoxMake.Size = new Size(254, 31);
            textBoxMake.TabIndex = 8;
            // 
            // labelMake
            // 
            labelMake.AutoSize = true;
            labelMake.Location = new Point(573, 68);
            labelMake.Name = "labelMake";
            labelMake.Size = new Size(55, 25);
            labelMake.TabIndex = 7;
            labelMake.Text = "Make";
            // 
            // textBoxModel
            // 
            textBoxModel.Location = new Point(638, 102);
            textBoxModel.Name = "textBoxModel";
            textBoxModel.Size = new Size(254, 31);
            textBoxModel.TabIndex = 10;
            // 
            // labelModel
            // 
            labelModel.AutoSize = true;
            labelModel.Location = new Point(573, 105);
            labelModel.Name = "labelModel";
            labelModel.Size = new Size(63, 25);
            labelModel.TabIndex = 9;
            labelModel.Text = "Model";
            // 
            // textBoxYear
            // 
            textBoxYear.Location = new Point(638, 139);
            textBoxYear.Name = "textBoxYear";
            textBoxYear.Size = new Size(254, 31);
            textBoxYear.TabIndex = 12;
            // 
            // labelYear
            // 
            labelYear.AutoSize = true;
            labelYear.Location = new Point(573, 142);
            labelYear.Name = "labelYear";
            labelYear.Size = new Size(44, 25);
            labelYear.TabIndex = 11;
            labelYear.Text = "Year";
            // 
            // textBoxPrice
            // 
            textBoxPrice.Location = new Point(638, 176);
            textBoxPrice.Name = "textBoxPrice";
            textBoxPrice.Size = new Size(254, 31);
            textBoxPrice.TabIndex = 14;
            // 
            // labelPrice
            // 
            labelPrice.AutoSize = true;
            labelPrice.Location = new Point(573, 179);
            labelPrice.Name = "labelPrice";
            labelPrice.Size = new Size(49, 25);
            labelPrice.TabIndex = 13;
            labelPrice.Text = "Price";
            // 
            // buttonAdd
            // 
            buttonAdd.Location = new Point(573, 213);
            buttonAdd.Name = "buttonAdd";
            buttonAdd.Size = new Size(319, 34);
            buttonAdd.TabIndex = 15;
            buttonAdd.Text = "Add";
            buttonAdd.UseVisualStyleBackColor = true;
            buttonAdd.Click += buttonAdd_Click;
            // 
            // buttonUpdate
            // 
            buttonUpdate.Location = new Point(573, 293);
            buttonUpdate.Name = "buttonUpdate";
            buttonUpdate.Size = new Size(319, 34);
            buttonUpdate.TabIndex = 17;
            buttonUpdate.Text = "Update";
            buttonUpdate.UseVisualStyleBackColor = true;
            buttonUpdate.Click += buttonUpdate_Click;
            // 
            // buttonGet
            // 
            buttonGet.Location = new Point(573, 253);
            buttonGet.Name = "buttonGet";
            buttonGet.Size = new Size(319, 34);
            buttonGet.TabIndex = 16;
            buttonGet.Text = "Get";
            buttonGet.UseVisualStyleBackColor = true;
            buttonGet.Click += buttonGet_Click;
            // 
            // Delete
            // 
            Delete.Location = new Point(573, 333);
            Delete.Name = "Delete";
            Delete.Size = new Size(319, 34);
            Delete.TabIndex = 18;
            Delete.Text = "Delete";
            Delete.UseVisualStyleBackColor = true;
            Delete.Click += Delete_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(897, 450);
            Controls.Add(Delete);
            Controls.Add(buttonGet);
            Controls.Add(buttonUpdate);
            Controls.Add(buttonAdd);
            Controls.Add(textBoxPrice);
            Controls.Add(labelPrice);
            Controls.Add(textBoxYear);
            Controls.Add(labelYear);
            Controls.Add(textBoxModel);
            Controls.Add(labelModel);
            Controls.Add(textBoxMake);
            Controls.Add(labelMake);
            Controls.Add(textBoxVIN);
            Controls.Add(labelVIN);
            Controls.Add(carsGridView);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)carsGridView).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView carsGridView;
        private Label labelVIN;
        private TextBox textBoxVIN;
        private TextBox textBoxMake;
        private Label labelMake;
        private TextBox textBoxModel;
        private Label labelModel;
        private TextBox textBoxYear;
        private Label labelYear;
        private TextBox textBoxPrice;
        private Label labelPrice;
        private Button buttonAdd;
        private Button buttonUpdate;
        private Button buttonGet;
        private Button Delete;
    }
}
