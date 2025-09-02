import { CommonModule } from '@angular/common';
import { Component, EventEmitter, Output } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { Myservice } from '../myservice';
@Component({
  selector: 'app-sidebar',
  imports: [RouterLink,CommonModule],
  templateUrl: './sidebar.html',
  styleUrl: './sidebar.css'
})
export class Sidebar {
    constructor(private router: Router, private myservice: Myservice) {}

    username:string = '';
  @Output() loginEvent = new EventEmitter<string>();

  send (val:any) {
    console.log('Sending login event:', val);
  this.loginEvent.emit(val);
  }
    logoutHandler() {
        sessionStorage.removeItem('isLoggedin');
        sessionStorage.removeItem('number');
        this.send(false);
        this.router.navigate(['/login']);
    }

    ngOnInit(){
      let phoneNumber = sessionStorage.getItem("number");
      if(phoneNumber) {
        this.myservice.totalBalance(phoneNumber).subscribe(data=>{
          this.username = data.result.userName;
        });
      }
    }
}
