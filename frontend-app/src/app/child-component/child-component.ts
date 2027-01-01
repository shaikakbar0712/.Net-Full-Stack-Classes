import { Component, EventEmitter, Input, Output } from '@angular/core';
import { JsonPipe } from '@angular/common';
@Component({
  imports: [JsonPipe ],

  selector: 'app-child-component',
  styleUrl: './child-component.css',
  templateUrl: './child-component.html',
})
export class ChildComponent {
  @Input('students') parentComponentData= {};
  @Input('skills') parentSkills:string[]=[];

  @Output() booking = new EventEmitter<string>();
  bookTicket(){
    this.booking.emit("Ticket Booking Successfully")
  }


 }
