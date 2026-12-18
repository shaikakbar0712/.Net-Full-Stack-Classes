import { Injectable } from '@angular/core';

@Injectable({
  providedIn: 'root',
})
export class Employee {
  employees = [
    {
      id: 101,
      name: 'Rahul Kumar',
      email: 'employee@gmail.com',
      department: 'IT',
      designation: 'Software Developer',
      phone: '9876543210',
      salary: 35000,
    },
    {
      id: 102,
      name: 'Priya Sharma',
      email: 'priya@gmail.com',
      department: 'HR',
      designation: 'HR Manager',
      phone: '9876543211',
      salary: 45000,
    },
    {
      id: 103,
      name: 'Arjun Reddy',
      email: 'arjun@gmail.com',
      department: 'IT',
      designation: 'Frontend Developer',
      phone: '9876543212',
      salary: 30000,
    },
    {
      id: 104,
      name: 'Sneha Rao',
      email: 'sneha@gmail.com',
      department: 'Finance',
      designation: 'Accountant',
      phone: '9876543213',
      salary: 32000,
    },
    {
      id: 105,
      name: 'Kiran Kumar',
      email: 'kiran@gmail.com',
      department: 'IT',
      designation: 'Backend Developer',
      phone: '9876543214',
      salary: 38000,
    },
  ];

  getAllEmployees() {
    return this.employees;
  }

  getEmployeeByEmail(email: string) {
    return this.employees.find((emp) => emp.email === email);
  }
}
