
import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Auth } from '../../services/auth/auth';
import { Employee } from '../../services/employee/employee';
import { EmployeeList } from './employee-list/employee-list';

@Component({
  selector: 'app-admin-dashboard',
  standalone: true,
  imports: [CommonModule, EmployeeList],
  templateUrl: './admin.html'
})
export class AdminDashboard {

  public auth = inject(Auth);
  private employeeService = inject(Employee);

  totalEmployees = this.employeeService.getAllEmployees().length;

}
