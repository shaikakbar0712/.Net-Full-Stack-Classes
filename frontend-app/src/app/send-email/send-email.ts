import { Component } from '@angular/core';

@Component({
  imports: [],
  selector: 'app-send-email',
  styleUrl: './send-email.css',
  templateUrl: './send-email.html',
})
export class SendEmail {
  message = `hey Hi
                TCS .....Congratulations you got selected for
                role:SDE-1
                Regards
                --------
                Hr Team
                tcs@hr.com`;
  sendMessage() {
    return this.message;
  }
}
