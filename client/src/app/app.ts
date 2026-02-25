import { Component, inject, signal, ViewChild } from '@angular/core';
import { RouterOutlet,RouterLink, RouterLinkActive } from '@angular/router';
import { CommonModule } from '@angular/common';
import { AuthService } from './Services/auth/authService';

import { ButtonModule } from 'primeng/button'; 
import { ToolbarModule } from 'primeng/toolbar';   
import { MenuItem } from 'primeng/api'
import { MenuModule } from 'primeng/menu'
import { Menu } from 'primeng/menu';

@Component({
  selector: 'app-root',
  imports: [
    RouterOutlet,
    CommonModule, 
    RouterOutlet, 
    RouterLink, 
    RouterLinkActive,
    ButtonModule,  
    ToolbarModule,
    MenuModule,
  ],
  templateUrl: './app.html',
  styleUrl: './app.scss'
})
export class App {
  protected readonly title = signal('Chinese Sale');
  authSrv:AuthService = inject(AuthService)
  
  @ViewChild('managerMenu') managerMenu!: Menu;

  adminGiftMenu: MenuItem[] | undefined;

  toggleMenu(event: Event) {
    event.preventDefault();
    event.stopPropagation();
    
    const scrollY = window.scrollY;
    const scrollX = window.scrollX;
    
    // Lock scroll position
    document.body.style.overflow = 'hidden';
    document.body.style.position = 'fixed';
    document.body.style.top = `-${scrollY}px`;
    document.body.style.left = `-${scrollX}px`;
    document.body.style.width = '100%';
    
    this.managerMenu.toggle(event);
    
    // Restore scroll immediately
    requestAnimationFrame(() => {
      document.body.style.overflow = '';
      document.body.style.position = '';
      document.body.style.top = '';
      document.body.style.left = '';
      document.body.style.width = '';
      window.scrollTo(scrollX, scrollY);
    });
  }

  ngOnInit() {
    // מגדירים את האפשרויות בתפריט
    this.adminGiftMenu = [
      {
        label:'הגרלת מתנות',
        icon: 'pi pi-trophy',
        routerLink: '/raffle',
        routerLinkActive: 'p-button-outlined',
      },
      {
        label: 'ניהול מתנות',
        icon: 'pi pi-box',
        routerLink: '/giftManagement',
        routerLinkActive: 'p-button-outlined',
      },
      {
        label: 'ניהול קטגוריות',
        icon: 'pi pi-tags',
        routerLink: '/categories',
        routerLinkActive: 'p-button-outlined',
      }
    ];
  }
}
