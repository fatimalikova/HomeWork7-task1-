namespace ConsoleApp9
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DoctorService doctorService = new DoctorService();

            Console.WriteLine(" All Doctors ");
            foreach (var doctor in doctorService.GetAll())
            {
                Console.WriteLine($"{doctor.FullName} - {doctor.Age} - {doctor.Specialty}");
            }

            Console.WriteLine("\n Search By Full Name");
            var foundDoctor = doctorService.SearchByFullName("Leyla Mammadova");
            if (foundDoctor != null)
                Console.WriteLine($"{foundDoctor.FullName} found, Age: {foundDoctor.Age}, Specialty: {foundDoctor.Specialty}");
            else
                Console.WriteLine("Doctor not found!");

            Console.WriteLine("\n Sorted By Age ");
            foreach (var doctor in doctorService.SortByAge())
            {
                Console.WriteLine($"{doctor.FullName} - {doctor.Age}");
            }

            Console.WriteLine("\n Average Age ");
            Console.WriteLine($"Average doctor age: {doctorService.GetAverageByAge()}");
        }
    }
}
