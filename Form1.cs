namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        private BindingSource bindingSource1 = new BindingSource();
        int nextId = 1;
        public Form1()
        {
            InitializeComponent();
            var dataTable = new System.Data.DataTable();
            dataTable.Columns.Add("ID", typeof(int));
            dataTable.Columns.Add("Imie", typeof(string));
            dataTable.Columns.Add("Nazwisko", typeof(string));
            dataTable.Columns.Add("Wiek", typeof(int));
            dataTable.Columns.Add("Stanowisko", typeof(string));
            // Dodaj przykładowe dane
            dataTable.Rows.Add(1, "Jan", "Nowak", 37);
            dataTable.Rows.Add(2, "Joanna", "Kowalska", 50);
            // Połącz dane z BindingSource
            bindingSource1.DataSource = dataTable;
            // Inicjalizacja DataGridView
            DataGridView dataGridView1 = new DataGridView();
            dataGridView1.Dock = DockStyle.Fill;
            // Przypisz DataGridView do BindingSource
            dataGridView1.DataSource = bindingSource1;
            // Dodaj DataGridView do formularza
            Controls.Add(dataGridView1);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            using (var okno = new Form4())
            {
                if (okno.ShowDialog() == DialogResult.OK)
                {
                    dataGridView1.Rows.Add(
                        nextId++,
                        okno.Imie,
                        okno.Nazwisko,
                        okno.Wiekowosc,
                        okno.Stanowisko
                    );
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                dataGridView1.Rows.Remove(dataGridView1.CurrentRow);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "CSV files (*.csv)|*.csv";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    using (StreamWriter sw = new StreamWriter(sfd.FileName))
                    {
                        foreach (DataGridViewRow row in dataGridView1.Rows)
                        {
                            sw.WriteLine(
                                $"{row.Cells[0].Value};{row.Cells[1].Value};{row.Cells[2].Value};{row.Cells[3].Value};{row.Cells[4].Value}"
                            );
                        }
                    }
                }
            }
        }
        private void button4_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "CSV files (*.csv)|*.csv";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    dataGridView1.Rows.Clear();

                    var lines = File.ReadAllLines(ofd.FileName);

                    foreach (var line in lines)
                    {
                        var parts = line.Split(';');
                        dataGridView1.Rows.Add(parts);
                    }

                    // Aktualizacja nextId
                    if (dataGridView1.Rows.Count > 0)
                    {
                        int maxId = dataGridView1.Rows
                            .Cast<DataGridViewRow>()
                            .Max(r => int.Parse(r.Cells[0].Value.ToString()));

                        nextId = maxId + 1;
                    }
                }
            }
        }

    }
}

