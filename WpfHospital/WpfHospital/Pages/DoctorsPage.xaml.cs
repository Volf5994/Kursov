using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using WpfHospital.Windows;

namespace WpfHospital.Pages
{
	public partial class DoctorsPage : Page
	{
		public DoctorsPage()
		{
			InitializeComponent();
			RefreshTable();
		}

		public void RefreshTable()
		{
			try
			{
				DgridDoctors.ItemsSource = App.DataBase.Doctors.ToList();
			}
			catch (Exception ex)
			{
				MessageBox.Show($"Ошибка загрузки списка врачей:\n{ex.Message}", "Ошибка",
					MessageBoxButton.OK, MessageBoxImage.Error);
			}
		}

		private void BtnAdd_Click(object sender, RoutedEventArgs e)
		{
			try
			{
				var window = new EditDoctorWindow(new Doctors());
				if (window.ShowDialog() == true)
				{
					RefreshTable();
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show($"Ошибка открытия окна добавления:\n{ex.Message}", "Ошибка",
					MessageBoxButton.OK, MessageBoxImage.Error);
			}
		}

		private void BtnEdit_Click(object sender, RoutedEventArgs e)
		{
			try
			{
				var selected = DgridDoctors.SelectedItem as Doctors;
				if (selected != null)
				{
					var window = new EditDoctorWindow(selected);
					if (window.ShowDialog() == true)
					{
						RefreshTable();
					}
				}
				else
				{
					MessageBox.Show("Выберите врача для редактирования!", "Предупреждение",
						MessageBoxButton.OK, MessageBoxImage.Warning);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show($"Ошибка открытия окна редактирования:\n{ex.Message}", "Ошибка",
					MessageBoxButton.OK, MessageBoxImage.Error);
			}
		}

		private void BtnDelete_Click(object sender, RoutedEventArgs e)
		{
			var selected = DgridDoctors.SelectedItem as Doctors;
			if (selected == null)
			{
				MessageBox.Show("Выберите врача для удаления!", "Предупреждение",
					MessageBoxButton.OK, MessageBoxImage.Warning);
				return;
			}

			try
			{
				var result = MessageBox.Show($"Вы уверены, что хотите удалить врача '{selected.FullName}'?",
					"Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Warning);

				if (result == MessageBoxResult.Yes)
				{
					App.DataBase.Doctors.Remove(selected);
					App.DataBase.SaveChanges();

					RefreshTable();

					MessageBox.Show($"Врач '{selected.FullName}' успешно удален!", "Успех",
						MessageBoxButton.OK, MessageBoxImage.Information);
				}
			}
			catch (System.Data.Entity.Infrastructure.DbUpdateException ex)
			{
				string errorMessage = "Невозможно удалить врача. Возможно, есть связанные данные.\n\n";

				if (ex.InnerException != null)
				{
					errorMessage += ex.InnerException.Message;

					if (ex.InnerException.InnerException != null)
					{
						errorMessage += $"\n\n{ex.InnerException.InnerException.Message}";
					}
				}
				else
				{
					errorMessage += ex.Message;
				}

				MessageBox.Show(errorMessage, "Ошибка удаления", MessageBoxButton.OK, MessageBoxImage.Error);
			}
			catch (Exception ex)
			{
				MessageBox.Show($"Ошибка при удалении врача:\n{ex.Message}", "Ошибка",
					MessageBoxButton.OK, MessageBoxImage.Error);
			}
		}
	}
}