import { Component, ViewChild } from '@angular/core';

import { CommonModule } from '@angular/common';

import { Appointment } from '../../models/appointment';

import { AppointmentForm } from '../appointment-form/appointment-form';

import { AppointmentList } from '../appointment-list/appointment-list';

import { AppointmentSummary } from '../appointment-summary/appointment-summary';

@Component({
  selector: 'app-appointments',
  standalone: true,
  imports: [CommonModule, AppointmentForm, AppointmentList, AppointmentSummary],
  templateUrl: './appointments.html',
  styleUrl: './appointments.css',
})
export class Appointments {
  appointments: Appointment[] = [];

  successMessage = '';

  @ViewChild(AppointmentForm)
  appointmentForm!: AppointmentForm;

  addAppointment(appointment: Appointment): void {
    this.appointments = [...this.appointments, appointment];

    this.successMessage = 'Appointment booked successfully for ' + appointment.patientName + '!';
  }

  cancelAppointment(id: string): void {
    this.appointments = this.appointments.map((appointment) => {
      if (appointment.id === id) {
        return {
          ...appointment,
          status: 'Cancelled',
        };
      }

      return appointment;
    });

    this.successMessage = 'Appointment cancelled successfully.';
  }

  clearAppointmentForm(): void {
    this.appointmentForm.resetAppointmentForm();

    this.successMessage = '';
  }

  focusPatientName(): void {
    this.appointmentForm.focusPatientName();
  }

  closeMessage(): void {
    this.successMessage = '';
  }
}
