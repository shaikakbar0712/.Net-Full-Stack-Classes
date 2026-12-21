import { Component, Input, Output, EventEmitter } from '@angular/core';

import { CommonModule } from '@angular/common';
import { Appointment } from '../../models/appointment';

@Component({
  imports: [CommonModule],
  selector: 'app-appointment-card',
  standalone: true,
  templateUrl: './appointment-card.html',
  styleUrl: './appointment-card.css',
})
export class AppointmentCard {
  @Input({ required: true })
  appointment!: Appointment;

  @Output()
  cancel = new EventEmitter<string>();

  cancelAppointment(): void {
    if (this.appointment.status !== 'Cancelled') {
      this.cancel.emit(this.appointment.id);
    }
  }
}
