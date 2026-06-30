using System;
using System.Text;
using RandomHomework28.Services;

namespace RandomHomework28
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            CompanyService service = new CompanyService();

            while (true)
            {
                Console.Clear();
                Console.WriteLine("====================================");
                Console.WriteLine("--- ŞİRKƏT İDARƏETMƏ SİSTEMİ ---");
                Console.WriteLine("====================================");
                Console.WriteLine("1) Yeni şöbə əlavə et");
                Console.WriteLine("2) Yeni işçi əlavə et");
                Console.WriteLine("3) Bütün şöbələri göstər");
                Console.WriteLine("4) Bütün işçiləri göstər");
                Console.WriteLine("5) İşçini sil");
                Console.WriteLine("6) Şöbəyə görə işçiləri filterlə");
                Console.WriteLine("7) İşçinin maaşını yenilə");
                Console.WriteLine("0) Proqramdan çıxış");
                Console.WriteLine("------------------------------------");
                Console.Write("Seçiminiz: ");

                string choice = Console.ReadLine();

                try
                {
                    switch (choice)
                    {
                        case "1":
                            Console.Clear();
                            Console.WriteLine("--- YENİ ŞÖBƏ ƏLAVƏ ET ---");
                            Console.WriteLine("(Geri qayıtmaq üçün '0' yazıb Enter edin)\n");

                            Console.Write("Şöbə adını daxil edin: ");
                            string deptName = Console.ReadLine();
                            if (deptName == "0") break; // Geri qayıtma

                            service.AddDepartment(deptName);
                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.WriteLine("\n✔️ Şöbə uğurla əlavə olundu.");
                            Console.ResetColor();
                            WaitForUser();
                            break;

                        case "2":
                            Console.Clear();
                            Console.WriteLine("--- YENİ İŞÇİ ƏLAVƏ ET ---");
                            Console.WriteLine("(İstənilən addımda geri qayıtmaq üçün '0' yazıb Enter edin)\n");

                            Console.Write("İşçinin adı: ");
                            string name = Console.ReadLine();
                            if (name == "0") break;

                            Console.Write("İşçinin soyadı: ");
                            string surname = Console.ReadLine();
                            if (surname == "0") break;

                            Console.Write("Maaşı: ");
                            string salaryInput = Console.ReadLine();
                            if (salaryInput == "0") break;
                            decimal salary = Convert.ToDecimal(salaryInput);

                            Console.WriteLine("\nMövcud Şöbələr:");
                            var currentDepts = service.GetAllDepartments();
                            if (currentDepts.Count == 0)
                            {
                                Console.ForegroundColor = ConsoleColor.Yellow;
                                Console.WriteLine("⚠️ Hələ heç bir şöbə yaradılmayıb! Əvvəlcə şöbə yaradın.");
                                Console.ResetColor();
                                WaitForUser();
                                break;
                            }

                            foreach (var d in currentDepts)
                                Console.WriteLine($"ID: {d.Id} | Ad: {d.Name}");

                            Console.Write("\nŞöbə ID-sini seçin: ");
                            string deptIdInput = Console.ReadLine();
                            if (deptIdInput == "0") break;
                            int deptId = Convert.ToInt32(deptIdInput);

                            service.AddEmployee(name, surname, salary, deptId);
                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.WriteLine("\n✔️ İşçi uğurla əlavə olundu.");
                            Console.ResetColor();
                            WaitForUser();
                            break;

                        case "3":
                            Console.Clear();
                            Console.WriteLine("--- BÜTÜN ŞÖBƏLƏR ---");
                            var depts = service.GetAllDepartments();
                            if (depts.Count == 0) Console.WriteLine("Bazada heç bir şöbə yoxdur.");
                            foreach (var d in depts)
                            {
                                Console.WriteLine($"ID: {d.Id} | Şöbə: {d.Name} (İşçi sayısı: {d.Employees.Count})");
                            }
                            WaitForUser();
                            break;

                        case "4":
                            Console.Clear();
                            Console.WriteLine("--- BÜTÜN İŞÇİLƏR ---");
                            var emps = service.GetAllEmployees();
                            if (emps.Count == 0) Console.WriteLine("Bazada heç bir işçi yoxdur.");
                            foreach (var e in emps)
                            {
                                Console.WriteLine($"ID: {e.Id} | {e.Name} {e.Surname} | Maaş: {e.Salary} AZN | Şöbə: {e.Department?.Name}");
                            }
                            WaitForUser();
                            break;

                        case "5":
                            Console.Clear();
                            Console.WriteLine("--- İŞÇİNİ SİL ---");
                            Console.WriteLine("(Geri qayıtmaq üçün '0' yazıb Enter edin)\n");

                            Console.Write("Silmək istədiyiniz işçinin ID-si: ");
                            string idToDeleteInput = Console.ReadLine();
                            if (idToDeleteInput == "0") break;
                            int empIdToDelete = Convert.ToInt32(idToDeleteInput);

                            service.DeleteEmployee(empIdToDelete);
                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.WriteLine("\n✔️ İşçi bazadan silindi.");
                            Console.ResetColor();
                            WaitForUser();
                            break;

                        case "6":
                            Console.Clear();
                            Console.WriteLine("--- ŞÖBƏYƏ GÖRƏ İŞÇİLƏRİ FİLTERLƏ ---");
                            Console.WriteLine("(Geri qayıtmaq üçün '0' yazıb Enter edin)\n");

                            Console.Write("Baxmaq istədiyiniz Şöbə ID-si: ");
                            string filterDeptIdInput = Console.ReadLine();
                            if (filterDeptIdInput == "0") break;
                            int filterDeptId = Convert.ToInt32(filterDeptIdInput);

                            var filteredEmps = service.GetEmployeesByDepartment(filterDeptId);
                            Console.WriteLine($"\n--- Şöbə ID {filterDeptId} olan işçilər ---");
                            if (filteredEmps.Count == 0) Console.WriteLine("Bu şöbədə işçi tapılmadı.");
                            foreach (var e in filteredEmps)
                            {
                                Console.WriteLine($"ID: {e.Id} | {e.Name} {e.Surname} | Maaş: {e.Salary} AZN");
                            }
                            WaitForUser();
                            break;

                        case "7":
                            Console.Clear();
                            Console.WriteLine("--- İŞÇİNİN MAAŞINI YENİLƏ ---");
                            Console.WriteLine("(Geri qayıtmaq üçün '0' yazıb Enter edin)\n");

                            Console.Write("Maaşını dəyişmək istədiyiniz işçinin ID-si: ");
                            string idToUpdateInput = Console.ReadLine();
                            if (idToUpdateInput == "0") break;
                            int empIdToUpdate = Convert.ToInt32(idToUpdateInput);

                            Console.Write("Yeni maaş: ");
                            string newSalaryInput = Console.ReadLine();
                            if (newSalaryInput == "0") break;
                            decimal newSalary = Convert.ToDecimal(newSalaryInput);

                            service.UpdateEmployeeSalary(empIdToUpdate, newSalary);
                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.WriteLine("\n✔️ Maaş uğurla yeniləndi.");
                            Console.ResetColor();
                            WaitForUser();
                            break;

                        case "0":
                            Console.WriteLine("\nProqramdan çıxılır. Uğurlar!");
                            return;

                        default:
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            Console.WriteLine("\n⚠️ Yanlış seçim! Yenidən yoxlayın.");
                            Console.ResetColor();
                            WaitForUser();
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"\n❌ Xəta baş verdi: {ex.Message}");
                    Console.ResetColor();
                    WaitForUser();
                }
            }
        }

        static void WaitForUser()
        {
            Console.WriteLine("\n------------------------------------");
            Console.WriteLine("Davam etmək üçün hər hansı bir düyməyə sıxın...");
            Console.ReadKey();
        }
    }
}
