using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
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
using WpfHospital.Pages;

namespace WpfHospital
{
	public partial class MainWindow : Window
	{
		public MainWindow()
		{
			InitializeComponent();
		}

		private void ExitMenu_Click(object sender, RoutedEventArgs e)
		{
			Application.Current.Shutdown();
		}

		private void BackMenu_Click(object sender, RoutedEventArgs e)
		{
			if (MainFrame.CanGoBack)
				MainFrame.GoBack();
		}

		private void RefreshMenu_Click(object sender, RoutedEventArgs e)
		{
			if (MainFrame.Content is PatientsPage patientsPage)
				patientsPage.RefreshTable();
			else if (MainFrame.Content is DoctorsPage doctorsPage)
				doctorsPage.RefreshTable();

		}

		private void BtnPatients_Click(object sender, RoutedEventArgs e)
		{
			MainFrame.Navigate(new PatientsPage());
		}

		private void BtnDoctors_Click(object sender, RoutedEventArgs e)
		{
			MainFrame.Navigate(new DoctorsPage());
		}

	}
}