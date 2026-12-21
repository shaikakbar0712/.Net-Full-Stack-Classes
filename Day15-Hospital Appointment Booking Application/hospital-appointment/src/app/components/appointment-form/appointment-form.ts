import {
  Component,
  Output,
  EventEmitter,
  ViewChild,
  ElementRef
} from '@angular/core';

import { CommonModule } from '@angular/common';
import { FormsModule, NgForm } from '@angular/forms';

import {
  Appointment,
  DEPARTMENTS,
  DOCTORS
} from '../../models/appointment';

@Component({
  selector: 'app-appointment-form',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './appointment-form.html',
  styleUrl: './appointment-form.css'
})
export class AppointmentForm {

  @Output()
  appointmentBooked = new EventEmitter<Appointment>();

  @ViewChild('appointmentForm')
  appointmentForm!: NgForm;

  @ViewChild('patientNameInput')
  patientNameInput!: ElementRef<HTMLInputElement>;

  departments = DEPARTMENTS;

  doctors = DOCTORS;

  availableDoctors: string[] = [];

  appointment = this.createEmptyAppointment();

  get minDate(): string {
    const today = new Date();

    const year = today.getFullYear();

    const month = String(
      today.getMonth() + 1
    ).padStart(2, '0');

    const day = String(
      today.getDate()
    ).padStart(2, '0');

    return `${year}-${month}-${day}`;
  }

  createEmptyAppointment() {
    return {
      patientName: '',
      email: '',
      phone: '',
      age: null as number | null,
      gender: '',
      department: '',
      doctorName: '',
      appointmentDate: '',
      appointmentTime: '',
      reason: '',
      termsAccepted: false
    };
  }

  onDepartmentChange(department: string): void {

    this.availableDoctors =
      this.doctors[department] || [];

    this.appointment.doctorName = '';
  }

  isPastDate(): boolean {

    return !!this.appointment.appointmentDate &&
      this.appointment.appointmentDate < this.minDate;
  }

  submitAppointment(form: NgForm): void {

    if (
      form.invalid ||
      this.isPastDate() ||
      !this.appointment.termsAccepted ||
      this.appointment.age === null
    ) {
      return;
    }

    const newAppointment: Appointment = {
      id: 'APT-' + Date.now(),
      patientName: this.appointment.patientName,
      email: this.appointment.email,
      phone: this.appointment.phone,
      age: this.appointment.age,
      gender: this.appointment.gender,
      department: this.appointment.department,
      doctorName: this.appointment.doctorName,
      appointmentDate: this.appointment.appointmentDate,
      appointmentTime: this.appointment.appointmentTime,
      reason: this.appointment.reason,
      status: 'Confirmed'
    };

    this.appointmentBooked.emit(newAppointment);

    this.resetAppointmentForm();
  }

  resetAppointmentForm(): void {

    this.appointment = this.createEmptyAppointment();

    this.availableDoctors = [];

    this.appointmentForm?.resetForm(this.appointment);
  }

  focusPatientName(): void {

    this.patientNameInput?.nativeElement.focus();
  }

}
