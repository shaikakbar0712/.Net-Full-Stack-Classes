import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Employee } from '../../../services/employee/employee';

@Component({
  selector: 'app-employee-list',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './employee-list.html',
})
export class EmployeeList {
  private employeeService = inject(Employee);

  employees = this.employeeService.getAllEmployees();
}
