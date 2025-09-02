import { Component } from '@angular/core';
import { Myservice } from '../myservice';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
@Component({
  selector: 'app-transfer-money',
  imports: [FormsModule, RouterLink],
  templateUrl: './transfer-money.html',
  styleUrl: './transfer-money.css'
})
export class TransferMoney {
  constructor(private myservice: Myservice){}

  person:any[] = [];

  recipients = [
    {
      name: 'Navneet',
      phone: '555-123-4567',
      img: 'https://lh3.googleusercontent.com/aida-public/...',
    },
  ];
  phoneNumber: string | undefined;
  amount: number | undefined;
  sendMoney() {
    let str= sessionStorage.getItem("number");
    if(!str) return;
    console.log('Sending money to:', this.phoneNumber, 'Amount:', this.amount);
    this.myservice.sendMoney({ senderPhoneNumber: str, amount: this.amount,receiverPhoneNumber:this.phoneNumber }).subscribe(response => {
      console.log('Money sent successfully', response.response);
      alert(response.response);
    }, error => {
      console.error('Error sending money', error);
      
    });
  }

  ngOnInit() {
    this.myservice.getUserList().subscribe(data => {
      this.person = data.result;
    });
  }
}
