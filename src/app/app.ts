import { Component, NgModule, OnInit, signal } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { FontAwesomeModule } from '@fortawesome/angular-fontawesome';
import { Login } from "./login/login";
import { CommonModule } from '@angular/common';
import { Sidebar } from './sidebar/sidebar';
import { ChatComponent } from "./chat-component/chat-component";
@Component({
  selector: 'app-root',
  imports: [RouterOutlet, Login, CommonModule, Sidebar, ChatComponent],
  templateUrl: './app.html',
  styleUrl: './app.css'
})

export class App implements OnInit {
  protected readonly title = signal('SKYTM');
  isloggedin :boolean = false;

  ngOnInit() {
    this.isloggedin = Boolean(sessionStorage.getItem("isLoggedin"))
  }

  received(event: any) {
    this.isloggedin = event;
    console.log('Login event received:', event);
  }
  
}
