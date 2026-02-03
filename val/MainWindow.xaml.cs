using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Xceed.Words.NET;

namespace val
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private async void btnGetData_Click(object sender, RoutedEventArgs e)
        {
            var client = new HttpClient();
            var request = new HttpRequestMessage(HttpMethod.Get, "https://resolutely-collected-bandicoot.cloudpub.ru//TransferSimulator/fullName");
            var response = await client.SendAsync(request);
            response.EnsureSuccessStatusCode();
            string jsonResponse = await response.Content.ReadAsStringAsync();
            var doc = JsonDocument.Parse(jsonResponse);
            txtData.Text = doc.RootElement.GetProperty("value").GetString();
            txtResult.Text = "";
        }

        private void btnCheckData_Click(object sender, RoutedEventArgs e)
        {
            if (checkValue())
            {
                saveToDoc("ФИО содержит запрещенные символы");
            }
            else
            {
                saveToDoc("ФИО не содержит запрещенные символы");
            }
        }
        private bool checkValue()
        {
            string specStr = "!@#$:;+_()&^%\"'\\|/.?1234567890";
            foreach (var item in specStr)
            {
                if (txtData.Text.Contains(item))
                {
                    return true;
                }
            }
            return false;
        }
        private void saveToDoc(string value)
        {
            using (var dox = DocX.Load("ТестКейс.docx"))
            {
                var table = dox.Tables[0];
                var newRow = table.InsertRow();
                newRow.Cells[0].Paragraphs[0].Append(txtData.Text.ToString());
                newRow.Cells[1].Paragraphs[0].Append(value);
                newRow.Cells[2].Paragraphs[0].Append("Уcпex");
                dox.Save();
            }
            txtResult.Text = value;
        }
    }
}
