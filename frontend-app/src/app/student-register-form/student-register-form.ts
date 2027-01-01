import { Component } from '@angular/core';
import { FormsModule, NgForm } from '@angular/forms';

@Component({
  imports: [FormsModule],
  selector: 'app-student-register-form',
  styleUrl: './student-register-form.css',
  templateUrl: './student-register-form.html',
})
export class StudentRegisterForm {
  handleRegister(form: NgForm) {
    if (form.valid) {
      console.log(form.value);
    }
  }
}
