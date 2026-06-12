using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Telerik.WinControls;
using Telerik.WinControls.UI;

namespace Swift_Bill
{
    public partial class MainForm : Telerik.WinControls.UI.RadForm
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            string path = @"D:\SwiftBill\Swift Bill\localweb\html\billing_form.html";
            //chromiumWebBrowser1.LoadUrl("file:///" + path.Replace("\\", "/"));
            chromiumWebBrowser1.LoadUrl("file:///"+ @"D:\SwiftBill\Swift Bill\localweb\html\billing_form.html");
            this.radButton1.Text = "<html><size=26><b>New Bill</html>";


        }
    }
}
