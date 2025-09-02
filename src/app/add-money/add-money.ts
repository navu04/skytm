import { Component } from '@angular/core';
import { Myservice } from '../myservice';
import { AddMoneyModel } from '../myservice';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
@Component({
  selector: 'app-add-money',
  imports: [CommonModule,FormsModule,RouterLink],
  templateUrl: './add-money.html',
  styleUrl: './add-money.css'
})
export class AddMoney {
  constructor (private myservice : Myservice){}
  addMoneyModel: AddMoneyModel = new AddMoneyModel();
  userPhonenumber: any;


  ngOnInit(): void {
    let phoneNumber = <string>sessionStorage.getItem("number");
    this.userPhonenumber = phoneNumber;
  }
  addMoney(){
    this.addMoneyModel.phoneNumber=this.userPhonenumber;
    console.log(this.addMoneyModel);
    this.myservice.addMoney(this.addMoneyModel).subscribe(data=>{
      alert(data.response);
    })
  }
}
