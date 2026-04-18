using System;
using System.Data.Entity.Validation;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace WpfHospital.Windows
{
	public partial class EditPatientWindow : Window
	{
		public Patients Patient { get; set; }
		private bool isNewRecord;

		public EditPatientWindow(Patients patient)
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

			isNewRecord = patient.PatientID == 0;

			try
			{
				if (isNewRecord)
				{
					Patient = patient;
					Patient.BirthDate = DateTime.Now.AddYears(-30);
					Patient.Gender = "М";
					Patient.BloodType = "A+";
				}
				else
				{
					Patient = App.DataBase.Patients.Find(patient.PatientID);
					if (Patient == null)
					{
						throw new Exception("Пациент не найден в базе данных");
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show($"Ошибка загрузки данных пациента: {ex.Message}", "Ошибка",
					MessageBoxButton.OK, MessageBoxImage.Error);
				DialogResult = false;
				Close();
				return;
			}

			DataContext = Patient;
			SetSelectedValues();
		}

		private void SetSelectedValues()
		{
			try
			{
				// Устанавливаем пол
				foreach (ComboBoxItem item in CbGender.Items)
				{
					if (item.Tag?.ToString() == Patient.Gender)
					{
						CbGender.SelectedItem = item;
						break;
					}
				}

				// Устанавливаем группу крови
				foreach (ComboBoxItem item in CbBloodType.Items)
				{
					if (item.Tag?.ToString() == Patient.BloodType)
					{
						CbBloodType.SelectedItem = item;
						break;
					}
				}

				// Устанавливаем отделение
				if (Patient.DepartmentID > 0)
				{
					CbDepartment.SelectedValue = Patient.DepartmentID;
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show($"Ошибка установки значений: {ex.Message}", "Ошибка",
					MessageBoxButton.OK, MessageBoxImage.Error);
			}
		}

		private bool ValidateData()
		{
			// Проверка ФИО
			if (string.IsNullOrWhiteSpace(Patient.FullName))
			{
				MessageBox.Show("Поле 'ФИО' обязательно для заполнения!", "Валидация",
					MessageBoxButton.OK, MessageBoxImage.Warning);
				TbFullName.Focus();
				return false;
			}

			if (Patient.FullName.Length < 5)
			{
				MessageBox.Show("ФИО должно содержать минимум 5 символов!", "Валидация",
					MessageBoxButton.OK, MessageBoxImage.Warning);
				TbFullName.Focus();
				return false;
			}

			// Проверка даты рождения
			if (Patient.BirthDate == default(DateTime))
			{
				MessageBox.Show("Дата рождения обязательна для заполнения!", "Валидация",
					MessageBoxButton.OK, MessageBoxImage.Warning);
				DpBirthDate.Focus();
				return false;
			}

			if (Patient.BirthDate > DateTime.Now)
			{
				MessageBox.Show("Дата рождения не может быть в будущем!", "Валидация",
					MessageBoxButton.OK, MessageBoxImage.Warning);
				DpBirthDate.Focus();
				return false;
			}

			if (Patient.BirthDate < DateTime.Now.AddYears(-120))
			{
				MessageBox.Show("Проверьте правильность даты рождения!", "Валидация",
					MessageBoxButton.OK, MessageBoxImage.Warning);
				DpBirthDate.Focus();
				return false;
			}

			// Проверка отделения
			if (Patient.DepartmentID == 0)
			{
				MessageBox.Show("Выберите отделение!", "Валидация",
					MessageBoxButton.OK, MessageBoxImage.Warning);
				CbDepartment.Focus();
				return false;
			}

			// Проверка телефона (если заполнен)
			if (!string.IsNullOrWhiteSpace(Patient.PhoneNumber))
			{
				string cleanPhone = new string(Patient.PhoneNumber.Where(char.IsDigit).ToArray());
				if (cleanPhone.Length < 5 || cleanPhone.Length > 15)
				{
					MessageBox.Show("Телефон должен содержать от 5 до 15 цифр!", "Валидация",
						MessageBoxButton.OK, MessageBoxImage.Warning);
					TbPhone.Focus();
					return false;
				}
			}

			// Проверка страхового полиса (если заполнен)
			if (!string.IsNullOrWhiteSpace(Patient.InsurancePolicy))
			{
				if (Patient.InsurancePolicy.Length < 6 || Patient.InsurancePolicy.Length > 20)
				{
					MessageBox.Show("Номер полиса должен содержать от 6 до 20 символов!", "Валидация",
						MessageBoxButton.OK, MessageBoxImage.Warning);
					TbInsurance.Focus();
					return false;
				}
			}

			return true;
		}

		private void BtnSave_Click(object sender, RoutedEventArgs e)
		{
			try
			{
				// Получаем значения из ComboBox
				var selectedGender = CbGender.SelectedItem as ComboBoxItem;
				var selectedBloodType = CbBloodType.SelectedItem as ComboBoxItem;

				if (selectedGender == null)
				{
					MessageBox.Show("Выберите пол!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
					CbGender.Focus();
					return;
				}

				Patient.Gender = selectedGender.Tag?.ToString() ?? "М";
				Patient.BloodType = selectedBloodType?.Tag?.ToString() ?? "";

				// Валидация данных
				if (!ValidateData())
				{
					return;
				}

				// Сохраняем в БД
				if (isNewRecord)
				{
					App.DataBase.Patients.Add(Patient);
				}
				else
				{
					App.DataBase.Entry(Patient).State = System.Data.Entity.EntityState.Modified;
				}

				App.DataBase.SaveChanges();

				MessageBox.Show($"Пациент '{Patient.FullName}' успешно сохранен!", "Успех",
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