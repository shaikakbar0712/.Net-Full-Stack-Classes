import { Component, Input, Output, EventEmitter } from '@angular/core';

import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

import { Appointment, DEPARTMENTS} from '../../models/appointment';

import { AppointmentCard } from '../appointment-card/appointment-card';

@Component({
  selector: 'app-appointment-list',
  standalone: true,
  imports: [CommonModule, FormsModule, AppointmentCard],
  templateUrl: './appointment-list.html',
  styleUrl: './appointment-list.css',
})
export class AppointmentList {
  @Input()
  appointments: Appointment[] = [];

  @Output()
  appointmentCancelled = new EventEmitter<string>();

  searchTerm = '';

  selectedDepartment = '';

  departments = DEPARTMENTS;

  get filteredAppointments(): Appointment[] {
    return this.appointments.filter((appointment) => {
      const matchesName = appointment.patientName
        .toLowerCase()
        .includes(this.searchTerm.trim().toLowerCase());

      const matchesDepartment =
        this.selectedDepartment === '' || appointment.department === this.selectedDepartment;

      return matchesName && matchesDepartment;
    });
  }

  onCancel(id: string): void {
    this.appointmentCancelled.emit(id);
  }

  clearFilters(): void {
    this.searchTerm = '';

    this.selectedDepartment = '';
  }
}
