using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Util;
using System.Windows;
using WinGL;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace MbcsCentral
{
    /// <summary>
    /// Interaction logic for frmSpecialRepairs.xaml
    /// </summary>
    public partial class frmSpecialRepairs : Window
    {
        private string m_ThisApp;
        public string ThisApp
        {
            set { m_ThisApp = value; }
        }

        public frmSpecialRepairs(string thisApp)
        {
            m_ThisApp = thisApp;
            InitializeComponent();
        }
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            Main.getForm(this);
        }

        private void cmdTransactionAccountCategories_Click(object sender, RoutedEventArgs e)
        {
            // Handle the button click event here
            if (MessageBox.Show("Repair Transactions", "", MessageBoxButton.OKCancel) == MessageBoxResult.Cancel)
                    return;
            TransactionAccountCategories();
     
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            Main.saveForm(this);
        }

        private void TransactionAccountCategories()
        {
            // Handle the button click event here
            if (MessageBox.Show("Repair Transactions", "", MessageBoxButton.OKCancel) == MessageBoxResult.Cancel)
                return;

            WinGL.Transactions[] trns = WinGL.Transactions.load();
            if (trns == null)
            {
                MessageBox.Show("No transactions found.");
                return;
            }
            WinGL.Accounts act = new WinGL.Accounts();
            string category = "";

            try
            {
                foreach(WinGL.Transactions trn in trns)
                {
                   act = WinGL.Accounts.load(trn.AccountNumber);
                    if (act != null)
                    {
                        trn.MajorCategory = act.MajorCategory;
                        trn.MinorCategory = act.MinorCategory;
                        trn.save();
                    }
                    else 
                    { 
                       MessageBox.Show("Account not found for transaction: " + trn.AccountNumber);
                        continue;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error repairing transactions: " + ex.Message);
            }   
        }
    }
}
