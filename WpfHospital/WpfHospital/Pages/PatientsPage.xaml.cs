using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using WpfHospital.Windows;

namespace WpfHospital.Pages
{
	public partial class PatientsPage : Page
	{
		public PatientsPage()
		{
			InitializeComponent();
			RefreshTable();
		}

		public void RefreshTable()
		{
			try
			{
				DgridPatients.ItemsSource = App.DataBase.Patients.ToList();
			}
			catch (Exception ex)
			{
				MessageBox.Show($"Ошибка загрузки списка пациентов:\n{ex.Message}", "Ошибка",
					MessageBoxButton.OK, MessageBoxImage.Error);
			}
		}

		private void BtnAdd_Click(object sender, RoutedEventArgs e)
		{
			try
			{
				var window = new EditPatientWindow(new Patients());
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
				var selected = DgridPatients.SelectedItem as Patients;
				if (selected != null)
				{
					var window = new EditPatientWindow(selected);
					if (window.ShowDialog() == true)
					{
						RefreshTable();
					}
				}
				else
				{
					MessageBox.Show("Выберите пациента для редактирования!", "Предупреждение",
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
			var selected = DgridPatients.SelectedItem as Patients;
			if (selected == null)
			{
				MessageBox.Show("Выберите пациента для удаления!", "Предупреждение",
					MessageBoxButton.OK, MessageBoxImage.Warning);
				return;
			}

			try
			{
				// Проверяем наличие связанных записей
				bool hasMedicalRecords = App.DataBase.MedicalRecords.Any(m => m.PatientID == selected.PatientID);

				string message = "Вы уверены, что хотите удалить пациента?";
				if (hasMedicalRecords)
				{
					message += "\n\nВНИМАНИЕ: У пациента есть медицинские записи, которые также будут удалены!";
				}

				var result = MessageBox.Show(message, "Подтверждение удаления",
					MessageBoxButton.YesNo, MessageBoxImage.Warning);

				if (result == MessageBoxResult.Yes)
				{
					if (hasMedicalRecords)
					{
						// Удаляем связанные медицинские записи
						var records = App.DataBase.MedicalRecords.Where(m => m.PatientID == selected.PatientID).ToList();

						foreach (var record in records)
						{
							// Удаляем связанные результаты анализов
							var analysisResults = App.DataBase.AnalysisResults.Where(a => a.RecordNumber == record.RecordNumber).ToList();
							App.DataBase.AnalysisResults.RemoveRange(analysisResults);

							// Удаляем связанные результаты процедур
							var procedureResults = App.DataBase.ProcedureResults.Where(p => p.RecordNumber == record.RecordNumber).ToList();
							App.DataBase.ProcedureResults.RemoveRange(procedureResults);

							// Удаляем связанные планы лечения
							var treatmentPlans = App.DataBase.TreatmentPlans.Where(t => t.RecordNumber == record.RecordNumber).ToList();
							App.DataBase.TreatmentPlans.RemoveRange(treatmentPlans);
						}

						App.DataBase.MedicalRecords.RemoveRange(records);
					}

					App.DataBase.Patients.Remove(selected);
					App.DataBase.SaveChanges();

					RefreshTable();

					MessageBox.Show($"Пациент '{selected.FullName}' успешно удален!", "Успех",
						MessageBoxButton.OK, MessageBoxImage.Information);
				}
			}
			catch (System.Data.Entity.Infrastructure.DbUpdateException ex)
			{
				string errorMessage = "Невозможно удалить пациента. Возможно, есть связанные данные.\n\n";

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
				MessageBox.Show($"Ошибка при удалении пациента:\n{ex.Message}", "Ошибка",
					MessageBoxButton.OK, MessageBoxImage.Error);
			}
		}
	}
}