namespace TaskUserMonitor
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
            btnLoadTodos = new Button();
            dataGridView1 = new DataGridView();
            labelFirstName = new Label();
            labelLastName = new Label();
            labelEmail = new Label();
            labelAge = new Label();
            labelMaidenName = new Label();
            labelPhone = new Label();
            labelStatus = new Label();
            label1 = new Label();
            txtSearch = new TextBox();
            cmbStatus = new ComboBox();
            label2 = new Label();
            txtTodoText = new TextBox();
            chkCompleted = new CheckBox();
            txtUserId = new TextBox();
            btnAddTodo = new Button();
            btnUpdateTodo = new Button();
            btnGet = new Button();
            btnPost = new Button();
            btnPut = new Button();
            btnPatch = new Button();
            comboBox1 = new ComboBox();
            cmbSort = new ComboBox();
            label3 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // btnLoadTodos
            // 
            btnLoadTodos.Location = new Point(573, 323);
            btnLoadTodos.Name = "btnLoadTodos";
            btnLoadTodos.Size = new Size(133, 61);
            btnLoadTodos.TabIndex = 0;
            btnLoadTodos.Text = "Get Todos";
            btnLoadTodos.UseVisualStyleBackColor = true;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(12, 57);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(650, 260);
            dataGridView1.TabIndex = 1;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // labelFirstName
            // 
            labelFirstName.AutoSize = true;
            labelFirstName.Location = new Point(668, 57);
            labelFirstName.Name = "labelFirstName";
            labelFirstName.Size = new Size(38, 15);
            labelFirstName.TabIndex = 2;
            labelFirstName.Text = "label1";
            // 
            // labelLastName
            // 
            labelLastName.AutoSize = true;
            labelLastName.Location = new Point(668, 83);
            labelLastName.Name = "labelLastName";
            labelLastName.Size = new Size(38, 15);
            labelLastName.TabIndex = 3;
            labelLastName.Text = "label2";
            // 
            // labelEmail
            // 
            labelEmail.AutoSize = true;
            labelEmail.Location = new Point(668, 114);
            labelEmail.Name = "labelEmail";
            labelEmail.Size = new Size(38, 15);
            labelEmail.TabIndex = 4;
            labelEmail.Text = "label3";
            // 
            // labelAge
            // 
            labelAge.AutoSize = true;
            labelAge.Location = new Point(668, 141);
            labelAge.Name = "labelAge";
            labelAge.Size = new Size(38, 15);
            labelAge.TabIndex = 5;
            labelAge.Text = "label4";
            // 
            // labelMaidenName
            // 
            labelMaidenName.AutoSize = true;
            labelMaidenName.Location = new Point(668, 168);
            labelMaidenName.Name = "labelMaidenName";
            labelMaidenName.Size = new Size(38, 15);
            labelMaidenName.TabIndex = 6;
            labelMaidenName.Text = "label4";
            // 
            // labelPhone
            // 
            labelPhone.AutoSize = true;
            labelPhone.Location = new Point(668, 197);
            labelPhone.Name = "labelPhone";
            labelPhone.Size = new Size(38, 15);
            labelPhone.TabIndex = 7;
            labelPhone.Text = "label4";
            // 
            // labelStatus
            // 
            labelStatus.AutoSize = true;
            labelStatus.Location = new Point(12, 26);
            labelStatus.Name = "labelStatus";
            labelStatus.Size = new Size(0, 15);
            labelStatus.TabIndex = 8;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(132, 32);
            label1.Name = "label1";
            label1.Size = new Size(42, 15);
            label1.TabIndex = 9;
            label1.Text = "Search";
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(180, 28);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(100, 23);
            txtSearch.TabIndex = 10;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // cmbStatus
            // 
            cmbStatus.FormattingEnabled = true;
            cmbStatus.Location = new Point(355, 28);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(121, 23);
            cmbStatus.TabIndex = 11;
            cmbStatus.SelectedIndexChanged += cmbStatus_SelectedIndexChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(310, 31);
            label2.Name = "label2";
            label2.Size = new Size(39, 15);
            label2.TabIndex = 12;
            label2.Text = "Status";
            // 
            // txtTodoText
            // 
            txtTodoText.Location = new Point(65, 402);
            txtTodoText.Name = "txtTodoText";
            txtTodoText.Size = new Size(100, 23);
            txtTodoText.TabIndex = 13;
            // 
            // chkCompleted
            // 
            chkCompleted.AutoSize = true;
            chkCompleted.Location = new Point(180, 406);
            chkCompleted.Name = "chkCompleted";
            chkCompleted.Size = new Size(85, 19);
            chkCompleted.TabIndex = 14;
            chkCompleted.Text = "Completed";
            chkCompleted.UseVisualStyleBackColor = true;
            // 
            // txtUserId
            // 
            txtUserId.Location = new Point(271, 402);
            txtUserId.Name = "txtUserId";
            txtUserId.Size = new Size(100, 23);
            txtUserId.TabIndex = 15;
            // 
            // btnAddTodo
            // 
            btnAddTodo.Location = new Point(401, 406);
            btnAddTodo.Name = "btnAddTodo";
            btnAddTodo.Size = new Size(75, 23);
            btnAddTodo.TabIndex = 16;
            btnAddTodo.Text = "Add Todo";
            btnAddTodo.UseVisualStyleBackColor = true;
            // 
            // btnUpdateTodo
            // 
            btnUpdateTodo.Location = new Point(493, 406);
            btnUpdateTodo.Name = "btnUpdateTodo";
            btnUpdateTodo.Size = new Size(75, 23);
            btnUpdateTodo.TabIndex = 17;
            btnUpdateTodo.Text = "Update Todo";
            btnUpdateTodo.UseVisualStyleBackColor = true;
            // 
            // btnGet
            // 
            btnGet.Location = new Point(832, 57);
            btnGet.Name = "btnGet";
            btnGet.Size = new Size(75, 23);
            btnGet.TabIndex = 18;
            btnGet.Text = "Get";
            btnGet.UseVisualStyleBackColor = true;
            // 
            // btnPost
            // 
            btnPost.Location = new Point(925, 57);
            btnPost.Name = "btnPost";
            btnPost.Size = new Size(75, 23);
            btnPost.TabIndex = 19;
            btnPost.Text = "Post";
            btnPost.UseVisualStyleBackColor = true;
            // 
            // btnPut
            // 
            btnPut.Location = new Point(1027, 57);
            btnPut.Name = "btnPut";
            btnPut.Size = new Size(75, 23);
            btnPut.TabIndex = 20;
            btnPut.Text = "Put";
            btnPut.UseVisualStyleBackColor = true;
            // 
            // btnPatch
            // 
            btnPatch.Location = new Point(1121, 57);
            btnPatch.Name = "btnPatch";
            btnPatch.Size = new Size(75, 23);
            btnPatch.TabIndex = 21;
            btnPatch.Text = "Patch";
            btnPatch.UseVisualStyleBackColor = true;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(0, 0);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(121, 23);
            comboBox1.TabIndex = 22;
            // 
            // cmbSort
            // 
            cmbSort.FormattingEnabled = true;
            cmbSort.Location = new Point(65, 323);
            cmbSort.Name = "cmbSort";
            cmbSort.Size = new Size(121, 23);
            cmbSort.TabIndex = 23;
            cmbSort.SelectedIndexChanged += cmbSort_SelectedIndexChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 326);
            label3.Name = "label3";
            label3.Size = new Size(28, 15);
            label3.TabIndex = 24;
            label3.Text = "Sort";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1396, 619);
            Controls.Add(label3);
            Controls.Add(cmbSort);
            Controls.Add(comboBox1);
            Controls.Add(btnPatch);
            Controls.Add(btnPut);
            Controls.Add(btnPost);
            Controls.Add(btnGet);
            Controls.Add(btnUpdateTodo);
            Controls.Add(btnAddTodo);
            Controls.Add(txtUserId);
            Controls.Add(chkCompleted);
            Controls.Add(txtTodoText);
            Controls.Add(label2);
            Controls.Add(cmbStatus);
            Controls.Add(txtSearch);
            Controls.Add(label1);
            Controls.Add(labelStatus);
            Controls.Add(labelPhone);
            Controls.Add(labelMaidenName);
            Controls.Add(labelAge);
            Controls.Add(labelEmail);
            Controls.Add(labelLastName);
            Controls.Add(labelFirstName);
            Controls.Add(dataGridView1);
            Controls.Add(btnLoadTodos);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnLoadTodos;
        private DataGridView dataGridView1;
        private Label labelFirstName;
        private Label labelLastName;
        private Label labelEmail;
        private Label labelAge;
        private Label labelMaidenName;
        private Label labelPhone;
        private Label labelStatus;
        private Label label1;
        private TextBox txtSearch;
        private ComboBox cmbStatus;
        private Label label2;
        private TextBox txtTodoText;
        private CheckBox chkCompleted;
        private TextBox txtUserId;
        private Button btnAddTodo;
        private Button btnUpdateTodo;
        private Button btnGet;
        private Button btnPost;
        private Button btnPut;
        private Button btnPatch;
        private ComboBox comboBox1;
        private ComboBox cmbSort;
        private Label label3;
    }
}
