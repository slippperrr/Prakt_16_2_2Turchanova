using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Prakt_16_turchanova
{
    class Student
    {
        public string Name { get; set; }
        public string Group { get; set; }
        public string Speciality { get; set; }

        private Dictionary<string, int> _grades = new Dictionary<string, int>();
        public Dictionary<string, int> Grades
        {
            get => _grades;
            set
            {
                _grades = value;
                UpdateAverageGrade();
            }
        }

        private double _averageGrade;
        public double AverageGrade
        {
            get => _averageGrade;
            private set => _averageGrade = value;
        }

        public Student()
        {
            Grades = new Dictionary<string, int>();
            UpdateAverageGrade();
        }

        public Student(string name, string group, string speciality)
        {
            Name = name;
            Group = group;
            Speciality = speciality;
            Grades = new Dictionary<string, int>();
            UpdateAverageGrade();
        }

        // средний балл
        public void UpdateAverageGrade()
        {
            if (Grades.Count == 0)
                AverageGrade = 0;
            else
                AverageGrade = Grades.Values.Average();
        }

        public double GetAverageGrade()
        {
            return AverageGrade;
        }

        public string GetGradesString()
        {
            return string.Join(";", Grades.Select(kvp => $"{kvp.Key}:{kvp.Value}"));
        }

        public void SetGradesFromString(string gradesString)
        {
            Grades.Clear();
            if (!string.IsNullOrEmpty(gradesString))
            {
                var pairs = gradesString.Split(';');
                foreach (var pair in pairs)
                {
                    var parts = pair.Split(':');
                    if (parts.Length == 2)
                    {
                        if (int.TryParse(parts[1], out int grade))
                        {
                            Grades[parts[0]] = grade;
                        }
                    }
                }
            }
            UpdateAverageGrade();
        }

        public void SetGrade(string subject, int grade)
        {
            Grades[subject] = grade;
            UpdateAverageGrade();
        }
    }
}