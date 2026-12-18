import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Auth } from '../../services/auth/auth';
import { Employee } from '../../services/employee/employee';

@Component({
  selector: 'app-employee-dashboard',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './employee-dashboard.html',
})
export class EmployeeDashboard {
  private auth = inject(Auth);
  private employeeService = inject(Employee);

  loggedUser = this.auth.getUser();

  employee = this.employeeService.getEmployeeByEmail(this.loggedUser.email);

  tasks = [
    {
      id: 1,
      title: 'Complete Angular Components',
      description: 'Create reusable Angular components',
      status: 'Completed',
    },
    {
      id: 2,
      title: 'Implement Authentication',
      description: 'Implement login and logout functionality',
      status: 'In Progress',
    },
    {
      id: 3,
      title: 'Develop Employee Dashboard',
      description: 'Create employee dashboard UI',
      status: 'Pending',
    },
    {
      id: 4,
      title: 'Implement Route Guards',
      description: 'Protect application routes',
      status: 'Pending',
    },
  ];
}
