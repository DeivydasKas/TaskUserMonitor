using TaskUserMonitor.Models;
using TaskUserMonitor.Services;

namespace TaskUserMonitor
{
    public partial class Form1 : Form
    {
        private readonly ApiService _apiService = new ApiService();

        private readonly HttpPlayGroundService _playGround = new HttpPlayGroundService();

        private List<Todo> _allTodos = new List<Todo>();

        private readonly ErrorProvider _errorProvider;

        private Todo? _selectedTodo;

        public Form1()
        {
            InitializeComponent();
            _errorProvider = new ErrorProvider(this);
            btnLoadTodos.Click += btnLoadTodos_Click;
            dataGridView1.CellClick += dataGridView1_CellContentClick;
            btnAddTodo.Click += btnAddTodo_Click;
            btnUpdateTodo.Click += btnUpdateTodo_Click;

            cmbStatus.Items.Add("Completed");
            cmbStatus.Items.Add("Not completed");
            cmbStatus.Items.Add("All");

            ///////////////////////////

            btnGet.Click += btnGet_Click;
            btnPost.Click += btnPost_Click;
            btnPut.Click += btnPut_Click;
            btnPatch.Click += btnPatch_Click;

        }

        private async void btnLoadTodos_Click(object? sender, EventArgs e)
        {
            _allTodos = await _apiService.GetTodosAsync();
            dataGridView1.DataSource = _allTodos;
        }

        private async void dataGridView1_CellContentClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }
            try
            {
                ClearUserLabels();
                SetLoadingState(true);
                _selectedTodo = dataGridView1.Rows[e.RowIndex].DataBoundItem as Todo;

                if (_selectedTodo == null)
                {
                    return;
                }

                var userData = await _apiService.GetUserByIdAsync(_selectedTodo.UserId);

                UpdateFields(_selectedTodo);
                DisplayUser(userData);
            }
            catch (Exception ex)
            {
                ClearUserLabels();
                MessageBox.Show($"Failed to load user data: {ex.Message}");
            }
            finally
            {
                SetLoadingState(false);
            }

        }

        private void DisplayUser(User userData)
        {
            labelFirstName.Text = string.IsNullOrWhiteSpace(userData.FirstName) ? "-" : userData.FirstName;
            labelLastName.Text = string.IsNullOrWhiteSpace(userData.LastName) ? "-" : userData.LastName;
            labelEmail.Text = string.IsNullOrWhiteSpace(userData.Email) ? "-" : userData.Email;
            labelAge.Text = userData.Age > 0 ? userData.Age.ToString() : "-";
            labelMaidenName.Text = string.IsNullOrWhiteSpace(userData.MaidenName) ? "-" : userData.MaidenName;
            labelPhone.Text = string.IsNullOrWhiteSpace(userData.Phone) ? "-" : userData.Phone;

        }

        private void UpdateFields(Todo todo)
        {
            txtTodoText.Clear();
            txtUserId.Clear();
            chkCompleted.Checked = false;

            if (todo != null)
            {
                txtTodoText.Text = todo.TodoText;
                txtUserId.Text = todo.UserId.ToString();
                if (todo.Completed) chkCompleted.Checked = true;

            }

        }

        private void ClearUserLabels()
        {
            labelFirstName.Text = "-";
            labelLastName.Text = "-";
            labelEmail.Text = "-";
            labelAge.Text = "-";
            labelMaidenName.Text = "-";
            labelPhone.Text = "-";
        }

        private void SetLoadingState(bool isLoading)
        {
            labelStatus.Text = isLoading ? "Loading user data..." : string.Empty;
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void cmbStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void ApplyFilters()
        {
            string enteredSearhValue = txtSearch.Text.Trim().ToLower();
            var enteredStatus = cmbStatus.SelectedItem?.ToString() ?? "All";

            bool? status = enteredStatus switch
            {
                "Completed" => true,
                "Not completed" => false,
                _ => null
            };

            if (string.IsNullOrWhiteSpace(enteredSearhValue) && enteredStatus == "All")
            {
                dataGridView1.DataSource = null;
                dataGridView1.DataSource = _allTodos;
                return;
            }
            var filtertedTodos = _allTodos
                .Where(x =>
                {

                    bool matchesSearch;
                    bool matchesStatus;

                    matchesSearch = string.IsNullOrWhiteSpace(enteredSearhValue)
                    || (!string.IsNullOrWhiteSpace(x.TodoText) && x.TodoText.ToLower().Contains(enteredSearhValue))
                    || (x.UserId.ToString().Contains(enteredSearhValue));

                    if (status == null)
                    {
                        matchesStatus = true;
                    }
                    else
                    {
                        matchesStatus = (x.Completed == status);
                    }


                    return matchesSearch && matchesStatus;
                })
                .ToList();
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = filtertedTodos;
        }

        private async void btnAddTodo_Click(object? sender, EventArgs e)
        {
            if (!ValidateInputs()) return;

            if (!int.TryParse(txtUserId.Text, out int userid))
            {
                MessageBox.Show($"UserId must be a number");
                return;
            }
            Todo todo = new Todo
            {
                TodoText = txtTodoText.Text,
                UserId = userid,
                Completed = chkCompleted.Checked
            };
            var res = await _apiService.AddTodoAsync(todo);
            if (res != null)
            {
                _allTodos.Add(res);
                dataGridView1.DataSource = null;
                dataGridView1.DataSource = _allTodos;

                txtTodoText.Clear();
                txtUserId.Clear();
                chkCompleted.Checked = false;
                _errorProvider.Clear();
            }
            else
            {
                MessageBox.Show("Failed to add Todo");
            }

        }

        private void btnUpdateTodo_Click(object? sender, EventArgs e)
        {
            if (!ValidateInputs()) return;
            if (!int.TryParse(txtUserId.Text, out int userId))
            {
                MessageBox.Show($"UserId must be a number");
                return;
            }
            if (_selectedTodo == null)
            {
                MessageBox.Show($"Row was not selected");
                return;
            }
            //var res = await _apiService.UpdateTodoAsync(todo);
            //if(res != null)
            //{

            _selectedTodo.Completed = chkCompleted.Checked;
            _selectedTodo.UserId = userId;
            _selectedTodo.TodoText = txtTodoText.Text;
            

            dataGridView1.DataSource = null;
            dataGridView1.DataSource = _allTodos;

            txtTodoText.Clear();
            txtUserId.Clear();
            chkCompleted.Checked = false;
            _errorProvider.Clear();
            _selectedTodo = null;

        }

        private bool ValidateInputs()
        {
            _errorProvider.Clear();
            bool isValid = true;
            if (string.IsNullOrWhiteSpace(txtTodoText.Text))
            {
                _errorProvider.SetError(txtTodoText, "Enter todo name");
                isValid = false;
            }
            if (string.IsNullOrWhiteSpace(txtUserId.Text))
            {
                _errorProvider.SetError(txtUserId, "Enter user id");
                isValid = false;
            }
            return isValid;
        }

        private async void btnGet_Click(object? sender, EventArgs e)
        {
            var response = await _playGround.SendGetAsync("todos");
            MessageBox.Show(response);
        }

        private async void btnPost_Click(object? sender, EventArgs e)
        {
            var miau = new { Completed = true, TodoText = "miau", userId = 1};
            var response = await _playGround.SendPostAsync("todos/add", miau);
            MessageBox.Show(response);
        }

        private async void btnPut_Click(object? sender, EventArgs e)
        {
            var data = new { Completed = true, TodoText = "miau", userId = 1 };
            var response = await _playGround.SendPutAsync($"todos/1", data);
            MessageBox.Show(response);
        }

        private async void btnPatch_Click(object? sender, EventArgs e)
        {
            var data = new { Completed = true, TodoText = "miau", userId = 1 };
            var response = await _playGround.SendPatchAsync($"todos/1", data);
            MessageBox.Show(response);
        }
    }
}
