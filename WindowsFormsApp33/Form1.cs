using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp33
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e) 
        { 

        }
        public partial class Customer//Класс записей таблицы CustomerID
        {
            [StringLength(5)]
            public string CustomerID { get; set; }//Свойство для поля CustomerID
            [Required]
            [StringLength(40)]
            public string CompanyName { get; set; }//Cвойство для поля CompanyName 

            [StringLength(30)]
            public string ContactName { get; set; }//Свойство для поля ContactName
           // и далее свойства для других полей
        }
    }
}


