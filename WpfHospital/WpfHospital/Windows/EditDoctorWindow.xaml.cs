using System;
using System.Data.Entity.Validation;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace WpfHospital.Windows
{
	public partial class EditDoctorWindow : Window
	{
		public Doctors Doctor { get; set; }
		private bool isNewRecord;

		public EditDoctorWindow(Doctors doctor)
		{
			InitializeComponent();

			try
			{
				CbDepartment.ItemsSource = App.DataBase.Departments.ToList();
			}
			catch (Exception ex)
			{
				MessageBox.Show($"Ошибка загрузки отделений: {ex.Message}", "Ошибка",
					MessageBoxButton.OK, MessageBoxImage.Error);
				DialogResult = false;
				Close();
				return;
			}

			isNewRecord = doctor.EmployeeID == 0;

			try
			{
				if (isNewRecord)
				{
					Doctor = doctor;
					Doctor.Salary = 16242; // МРОТ по умолчанию
					Doctor.Bonus = 0;
				}
				else
				{
					Doctor = App.DataBase.Doctors.Find(doctor.EmployeeID);
					if (Doctor == null)
					{
						throw new Exception("Врач не найден в базе данных");
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show($"Ошибка загрузки данных врача: {ex.Message}", "Ошибка",
					MessageBoxButton.OK, MessageBoxImage.Error);
				DialogResult = false;
				Close();
				return;
			}

			DataContext = Doctor;

			// Устанавливаем выбранное отделение
			if (Doctor.DepartmentID > 0)
			{
				CbDepartment.SelectedValue = Doctor.DepartmentID;
			}
		}

		private bool ValidateData()
		{
			// Проверка ФИО
			if (string.IsNullOrWhiteSpace(Doctor.FullName))
			{
				MessageBox.Show("Поле 'ФИО' обязательно для заполнения!", "Валидация",
					MessageBoxButton.OK, MessageBoxImage.Warning);
				return false;
			}

			if (Doctor.FullName.Length < 5)
			{
				MessageBox.Show("ФИО должно содержать минимум 5 символов!", "Валидация",
					MessageBoxButton.OK, MessageBoxImage.Warning);
				return false;
			}

			// Проверка специализации
			if (string.IsNullOrWhiteSpace(Doctor.Specialization))
			{
				MessageBox.Show("Поле 'Специализация' обязательно для заполнения!", "Валидация",
					MessageBoxButton.OK, MessageBoxImage.Warning);
				return false;
			}

			// Проверка оклада
			if (Doctor.Salary < 16242)
			{
				MessageBox.Show($"Оклад не может быть ниже МРОТ (16242 руб.)!", "Валидация",
					MessageBoxButton.OK, MessageBoxImage.Warning);
				return false;
			}

			// Проверка отделения
			if (Doctor.DepartmentID == 0)
			{
				MessageBox.Show("Выберите отделение!", "Валидация",
					MessageBoxButton.OK, MessageBoxImage.Warning);
				CbDepartment.Focus();
				return false;
			}

			// Проверка телефона (если заполнен)
			if (!string.IsNullOrWhiteSpace(Doctor.PhoneNumber))
			{
				string cleanPhone = new string(Doctor.PhoneNumber.Where(char.IsDigit).ToArray());
				if (cleanPhone.Length < 5 || cleanPhone.Length > 15)
				{
					MessageBox.Show("Телефон должен содержать от 5 до 15 цифр!", "Валидация",
						MessageBoxButton.OK, MessageBoxImage.Warning);
					return false;
				}
			}

			return true;
		}

		private void BtnSave_Click(object sender, RoutedEventArgs e)
		{
			try
			{
				// Получаем выбранное отделение
				Doctor.DepartmentID = (int?)CbDepartment.SelectedValue ?? 0;

				// Валидация данных
				if (!ValidateData())
				{
					return;
				}

				// Сохраняем в БД
				if (isNewRecord)
				{
					App.DataBase.Doctors.Add(Doctor);
				}
				else
				{
					App.DataBase.Entry(Doctor).State = System.Data.Entity.EntityState.Modified;
				}

				App.DataBase.SaveChanges();

				MessageBox.Show($"Врач '{Doctor.FullName}' успешно сохранен!", "Успех",
					MessageBoxButton.OK, MessageBoxImage.Information);

				DialogResult = true;
				Close();
			}
			catch (DbEntityValidationException ex)
			{
				var errorMessages = ex.EntityValidationErrors
					.SelectMany(x => x.ValidationErrors)
					.Select(x => $"{x.PropertyName}: {x.ErrorMessage}");

				string fullErrorMessage = string.Join("\n", errorMessages);
				MessageBox.Show($"Ошибки валидации БД:\n{fullErrorMessage}", "Ошибка валидации",
					MessageBoxButton.OK, MessageBoxImage.Error);
			}
			catch (System.Data.Entity.Infrastructure.DbUpdateException ex)
			{
				string errorMessage = "Ошибка обновления базы данных:\n";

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

				MessageBox.Show(errorMessage, "Ошибка БД", MessageBoxButton.OK, MessageBoxImage.Error);
			}
			catch (Exception ex)
			{
				MessageBox.Show($"Неизвестная ошибка при сохранении:\n{ex.Message}", "Ошибка",
					MessageBoxButton.OK, MessageBoxImage.Error);
			}
		}

		private void BtnCancel_Click(object sender, RoutedEventArgs e)
		{
			DialogResult = false;
			Close();
		}
	}
}