using RandomHomework28.Entities;
using RandomHomework28.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;

namespace RandomHomework28.Services
{
    public class CompanyService
    {
        private readonly Repository<Department> _departmentRepo;
        private readonly Repository<Employee> _employeeRepo;

        public CompanyService()
        {
            _departmentRepo = new Repository<Department>();
            _employeeRepo = new Repository<Employee>();
        }

        public void AddDepartment(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) throw new Exception("Şöbə adı boş ola bilməz!");
            _departmentRepo.Add(new Department { Name = name });
        }

        public void AddEmployee(string name, string surname, decimal salary, int departmentId)
        {
            var dept = _departmentRepo.GetById(departmentId);
            if (dept == null) throw new Exception("Daxil edilən İD-yə uyğun şöbə tapılmadı!");

            _employeeRepo.Add(new Employee
            {
                Name = name,
                Surname = surname,
                Salary = salary,
                DepartmentId = departmentId
            });
        }

        public List<Department> GetAllDepartments()
        {
            return _departmentRepo.GetAll("Employees");
        }

        public List<Employee> GetAllEmployees()
        {
            return _employeeRepo.GetAll("Department");
        }

        public void DeleteEmployee(int id)
        {
            var employee = _employeeRepo.GetById(id);
            if (employee == null) throw new Exception("İşçi tapılmadı!");
            _employeeRepo.Delete(employee);
        }

        public List<Employee> GetEmployeesByDepartment(int departmentId)
        {
            return _employeeRepo.GetAll("Department").Where(e => e.DepartmentId == departmentId).ToList();
        }

        public void UpdateEmployeeSalary(int id, decimal newSalary)
        {
            var employee = _employeeRepo.GetById(id);
            if (employee == null) throw new Exception("İşçi tapılmadı!");
            if (newSalary < 0) throw new Exception("Maaş mənfi ola bilməz!");

            employee.Salary = newSalary;
            _employeeRepo.Update(employee);
        }
    }
}