using System;
using System.Windows;

namespace WpfHospital
{
	public partial class App : Application
	{
		public static Sadikov_HospitalDBEntities DataBase = new Sadikov_HospitalDBEntities();

		protected override void OnStartup(StartupEventArgs e)
		{
			base.OnStartup(e);

			// Проверка подключения к БД
			try
			{
				DataBase.Database.Connection.Open();
				DataBase.Database.Connection.Close();
			}
			catch (Exception ex)
			{
				MessageBox.Show($"Ошибка подключения к БД: {ex.Message}", "Ошибка",
					MessageBoxButton.OK, MessageBoxImage.Error);
			}
		}
	}
}