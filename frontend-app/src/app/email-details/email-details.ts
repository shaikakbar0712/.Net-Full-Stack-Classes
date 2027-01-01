import { Component, ViewChild } from '@angular/core';
import { SendEmail } from '../send-email/send-email';
@Component({
  imports: [SendEmail],
  selector: 'app-email-details',
  styleUrl: './email-details.css',
  templateUrl: './email-details.html',
})
export class EmailDetails {
  @ViewChild(SendEmail) child!: SendEmail;

  message: string = '';
  callChild() {
    console.log(this.child.message);
    
    this.message = this.child?.sendMessage();
  }
}
