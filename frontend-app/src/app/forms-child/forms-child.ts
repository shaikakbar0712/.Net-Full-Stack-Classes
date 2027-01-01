import { Component, EventEmitter, Output } from '@angular/core';
import { FormsModule } from '@angular/forms';

@Component({
  imports: [FormsModule],
  selector: 'app-forms-child',
  styleUrl: './forms-child.css',
  templateUrl: './forms-child.html',
})
export class FormsChild {
  firstName = '';
  email = '';

  @Output() forms = new EventEmitter<{ firstName: string; email: string }>();

  sendDetails() {
    this.forms.emit({
      firstName: this.firstName,
      email: this.email,
    });
  }

  resetForm() {
    this.firstName = '';
    this.email = '';
  }
}
