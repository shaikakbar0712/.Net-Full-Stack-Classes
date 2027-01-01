import { Component, signal } from '@angular/core';
// import { RouterOutlet } from '@angular/router';
import { CommonModule } from '@angular/common';
import { FormDetails } from './form-details/form-details';
import { EmailDetails } from './email-details/email-details';
import { StudentRegisterForm } from './student-register-form/student-register-form';
import { ReactiveLoginForm } from './reactive-login-form/reactive-login-form';
@Component({
  // imports: [CommonModule, FormDetails, EmailDetails, StudentRegisterForm, ReactiveLoginForm],
  imports: [CommonModule,ReactiveLoginForm],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App {
  protected readonly title = signal('frontend-app');
  isDisplayValue = true;
}
