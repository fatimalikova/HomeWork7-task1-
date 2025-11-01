using System;
using System.Linq;

namespace ConsoleApp9
{
    public class DoctorService
    {
        private Doctor[] _doctors;

        public DoctorService()
        {
            _doctors = new[]
            {
                new Doctor { FullName = "Leyla Mammadova", Age = 38, Specialty = "Cardiology", Email = "leyla@example.com", Address = "Baku" },
                new Doctor { FullName = "Orkhan Aliyev", Age = 45, Specialty = "Neurology", Email = "orkhan@example.com", Address = "Ganja" },
                new Doctor { FullName = "Aysel Huseynova", Age = 30, Specialty = "Pediatrics", Email = "aysel@example.com", Address = "Sumqayit" }
            };
        }

        public DoctorService(Doctor[] doctors)
        {
            _doctors = doctors ?? Array.Empty<Doctor>();
        }

        public Doctor[] GetAll() => _doctors;

        public Doctor SearchByFullName(string term)
        {
            if (string.IsNullOrWhiteSpace(term)) return null;
            return _doctors.FirstOrDefault(d => d.FullName != null && d.FullName.Equals(term, StringComparison.OrdinalIgnoreCase));
        }

        public Doctor[] SortByAge()
        {
            return _doctors.OrderBy(d => d.Age).ToArray();
        }

        public double GetAverageByAge()
        {
            if (_doctors.Length == 0) return 0;
            return _doctors.Average(d => d.Age);
        }
    }
}
