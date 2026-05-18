using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;

namespace Prakt_16_turchanova
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {

        private List<Student> student = new List<Student>();
        private List<string> subjects = new List<string> { "Математика", "Физика", "Программирование", "Базы данных", "Английский язык" };

        public MainWindow()
        {
            InitializeComponent();
            dgStudents.ItemsSource = student;
            InitializeSubjectComboBox();
            InitializeSpecialityComboBox();
        }

        private void InitializeSubjectComboBox()
        {
            cmbSubject.ItemsSource = subjects;
            cmbSubject.SelectedIndex = 0;
        }

        private void InitializeSpecialityComboBox()
        {
            cmbSpeciality.Items.Clear();
            var specialities = new List<string> { "Информатика", "Программирование", "Экономика", "Математика", "Физика" };
            foreach (var spec in specialities)
            {
                cmbSpeciality.Items.Add(spec);
            }
            cmbSpeciality.SelectedIndex = 0;
        }

        private void SortByName()
        {
            student = student.OrderBy(s => s.Name).ToList();
        }

        private void SortByGroup()
        {
            student = student.OrderBy(s => s.Group).ToList();
        }

        private void SortByAverageGrade()
        {
            student = student.OrderByDescending(s => s.GetAverageGrade()).ToList();
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            string input = txtInput.Text.Trim();
            if (!string.IsNullOrEmpty(input) && cmb_box.SelectedIndex != -1 && cmbSpeciality.SelectedIndex != -1)
            {
                if (!student.Any(s => s.Name.ToLower() == input.ToLower()))
                {
                    var newStudent = new Student(input.ToUpper(), cmb_box.Text, cmbSpeciality.Text);

                    // все 3 по умолчанию
                    foreach (var subject in subjects)
                    {
                        newStudent.Grades[subject] = 3;
                    }

                    newStudent.UpdateAverageGrade();

                    student.Add(newStudent);
                    RefreshDataGrid();
                    cmb_box.SelectedItem = null;
                    cmbSpeciality.SelectedIndex = 0;
                    txtInput.Clear();
                }
                else
                {
                    MessageBox.Show("Такой студент уже есть", "Ошибка");
                }
            }
            else
            {
                MessageBox.Show("Введите данные и выберите группу и специальность", "Ошибка");
            }
        }

        private void RefreshDataGrid()
        {
            dgStudents.ItemsSource = null;
            dgStudents.ItemsSource = student;
        }

        private void Delete_lst(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Вы уверены, что хотите очистить весь список?", "Подтверждение",
                MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                student.Clear();
                RefreshDataGrid();
                lst_box.Items.Clear();
                MessageBox.Show("Список очищен!", "Поздравляем");
            }
        }

        private void Delete_st(object sender, RoutedEventArgs e)
        {
            if (dgStudents.SelectedItem != null)
            {
                Student selected = (Student)dgStudents.SelectedItem;
                student.Remove(selected);
                RefreshDataGrid();
                MessageBox.Show("Студент удален", "Поздравляем");
            }
            else
            {
                MessageBox.Show("Выберите студента", "Ошибка");
            }
        }

        private void Sort_N(object sender, RoutedEventArgs e)
        {
            SortByName();
            RefreshDataGrid();
        }

        private void Sort_G(object sender, RoutedEventArgs e)
        {
            SortByGroup();
            RefreshDataGrid();
        }

        private void Sort_Grade(object sender, RoutedEventArgs e)
        {
            SortByAverageGrade();
            RefreshDataGrid();
        }

        private void Filt(object sender, RoutedEventArgs e)
        {
            lst_box.Items.Clear();
            if (cmbFilt.SelectedIndex != -1)
            {
                List<Student> fillStudents = student.Where(s => s.Group == cmbFilt.Text).ToList();
                for (int i = 0; i < fillStudents.Count; i++)
                {
                    lst_box.Items.Add($"{fillStudents[i].Name} - {fillStudents[i].Speciality} - Средний балл: {fillStudents[i].GetAverageGrade():F2}");
                }
            }
            else
            {
                MessageBox.Show("Выберите группу для фильтрации", "Ошибка");
            }
        }

        private void SetGrade_Click(object sender, RoutedEventArgs e)
        {
            if (dgStudents.SelectedItem != null && cmbSubject.SelectedItem != null && cmbGrade.SelectedItem != null)
            {
                Student selected = (Student)dgStudents.SelectedItem;
                string subject = cmbSubject.SelectedItem.ToString();

                ComboBoxItem selectedItem = (ComboBoxItem)cmbGrade.SelectedItem;
                string gradeStr = selectedItem.Content.ToString();
                int grade = int.Parse(gradeStr);

                selected.SetGrade(subject, grade);

                RefreshDataGrid();
                MessageBox.Show($"Оценка {grade} по предмету {subject} выставлена студенту {selected.Name}", "Успешно");

                if (lst_box.Items.Count > 0)
                {
                    Filt(null, null);
                }
            }
            else
            {
                MessageBox.Show("Выберите студента, предмет и оценку", "Ошибка");
            }
        }

        private void ShowGrades_Click(object sender, RoutedEventArgs e)
        {
            if (dgStudents.SelectedItem != null)
            {
                Student selected = (Student)dgStudents.SelectedItem;
                string gradesInfo = $"Студент: {selected.Name}\nСпециальность: {selected.Speciality}\nГруппа: {selected.Group}\n\nОценки:\n";
                gradesInfo += new string('-', 30) + "\n";

                foreach (var grade in selected.Grades)
                {
                    gradesInfo += $"{grade.Key}: {grade.Value}\n";
                }
                gradesInfo += new string('-', 30) + "\n";
                gradesInfo += $"Средний балл: {selected.GetAverageGrade():F2}";

                MessageBox.Show(gradesInfo, "Информация об успеваемости");
            }
            else
            {
                MessageBox.Show("Выберите студента", "Ошибка");
            }
        }

        private void ExportToCSV_Click(object sender, RoutedEventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "CSV файлы (*.csv)|*.csv|Все файлы (*.*)|*.*";
            saveFileDialog.DefaultExt = ".csv";
            saveFileDialog.FileName = $"Students_{DateTime.Now:yyyyMMdd_HHmmss}";

            if (saveFileDialog.ShowDialog() == true)
            {
                try
                {
                    using (StreamWriter writer = new StreamWriter(saveFileDialog.FileName, false, Encoding.UTF8))
                    {
                        writer.WriteLine("Фамилия,Группа,Специальность,Оценки,Средний_балл");
                        foreach (var stud in student)
                        {
                            string gradesStr = stud.GetGradesString();
                            string line = $"\"{stud.Name}\",\"{stud.Group}\",\"{stud.Speciality}\",\"{gradesStr}\",{stud.GetAverageGrade():F2}";
                            writer.WriteLine(line);
                        }
                    }
                    MessageBox.Show($"Данные успешно экспортированы в файл:\n{saveFileDialog.FileName}", "Экспорт завершен");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при экспорте: {ex.Message}", "Ошибка");
                }
            }
        }

        private void ImportFromCSV_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "CSV файлы (*.csv)|*.csv|Все файлы (*.*)|*.*";
            openFileDialog.DefaultExt = ".csv";

            if (openFileDialog.ShowDialog() == true)
            {
                try
                {
                    List<Student> importedStudents = new List<Student>();

                    using (StreamReader reader = new StreamReader(openFileDialog.FileName, Encoding.UTF8))
                    {
                        string header = reader.ReadLine(); 
                        string line;

                        while ((line = reader.ReadLine()) != null)
                        {
                            var values = ParseCSVLine(line);
                            if (values.Length >= 4)
                            {
                                string name = values[0].Trim('"');
                                string group = values[1].Trim('"');
                                string speciality = values[2].Trim('"');
                                string gradesStr = values[3].Trim('"');

                                var student = new Student(name, group, speciality);
                                student.SetGradesFromString(gradesStr);
                                student.UpdateAverageGrade(); 
                                importedStudents.Add(student);
                            }
                        }
                    }

                    if (importedStudents.Count > 0)
                    {
                        if (MessageBox.Show($"Найдено {importedStudents.Count} студентов. Загрузить их?",
                            "Подтверждение импорта", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                        {
                            student.Clear();
                            student.AddRange(importedStudents);
                            RefreshDataGrid();
                            MessageBox.Show($"Успешно импортировано {importedStudents.Count} студентов", "Импорт завершен");
                        }
                    }
                    else
                    {
                        MessageBox.Show("Файл не содержит данных студентов", "Предупреждение");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при импорте: {ex.Message}", "Ошибка");
                }
            }
        }

        private string[] ParseCSVLine(string line)
        {
            List<string> result = new List<string>();
            bool inQuotes = false;
            StringBuilder currentField = new StringBuilder();

            for (int i = 0; i < line.Length; i++)
            {
                char c = line[i];

                if (c == '"')
                {
                    inQuotes = !inQuotes;
                }
                else if (c == ',' && !inQuotes)
                {
                    result.Add(currentField.ToString());
                    currentField.Clear();
                }
                else
                {
                    currentField.Append(c);
                }
            }
            result.Add(currentField.ToString());

            return result.ToArray();
        }
    }
}