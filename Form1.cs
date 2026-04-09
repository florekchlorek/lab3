using System.Data;
using System.Xml.Serialization;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        public BindingSource bindingSource1 = new BindingSource();
        int nextId = 1;

        public List<Osoba> PobierzOsoby()
        {
            var table = (DataTable)bindingSource1.DataSource;
            var lista = new List<Osoba>();

            foreach (DataRow row in table.Rows)
            {
                lista.Add(new Osoba(
                    (int)row["ID"],
                    row["Imie"].ToString(),
                    row["Nazwisko"].ToString(),
                    (int)row["Wiek"],
                    row["Stanowisko"].ToString()
                ));
            }

            return lista;
        }
        public Form1()
        {
            InitializeComponent();
            var dataTable = new System.Data.DataTable();
            dataTable.Columns.Add("ID", typeof(int));
            dataTable.Columns.Add("Imie", typeof(string));
            dataTable.Columns.Add("Nazwisko", typeof(string));
            dataTable.Columns.Add("Wiek", typeof(int));
            dataTable.Columns.Add("Stanowisko", typeof(string));
            dataTable.Rows.Add(1, "Jan", "Nowak", 37);
            dataTable.Rows.Add(2, "Joanna", "Kowalska", 50);

            bindingSource1.DataSource = dataTable;
            this.dataGridView1.DataSource = bindingSource1;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            using (var okno = new Form4())
            {
                if (okno.ShowDialog() == DialogResult.OK)
                {
                    ((DataTable)bindingSource1.DataSource).Rows.Add(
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
                    var table = (DataTable)bindingSource1.DataSource;

                    table.Rows.Clear();

                    var lines = File.ReadAllLines(ofd.FileName);

                    foreach (var line in lines)
                    {
                        var parts = line.Split(';');
                        if (string.IsNullOrWhiteSpace(line))
                            continue;

                        if (!int.TryParse(parts[0], out int id))
                            continue;


                        table.Rows.Add(
                            id,
                            parts[1],
                            parts[2],
                            int.Parse(parts[3]),
                            parts[4]
                        );
                    }

                    if (table.Rows.Count > 0)
                    {
                        int maxId = table.AsEnumerable()
                            .Max(r => r.Field<int>("ID"));

                        nextId = maxId + 1;
                    }
                }
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            var osoby = PobierzOsoby();

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "XML files (*.xml)|*.xml";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    var serializer = new XmlSerializer(typeof(List<Osoba>));
                    using (var writer = new StreamWriter(sfd.FileName))
                    {
                        serializer.Serialize(writer, osoby);
                    }
                }
            }
        }
    }
}

