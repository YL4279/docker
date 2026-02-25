import { Component, inject, signal, DestroyRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, ActivatedRoute,RouterLink } from '@angular/router';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';

import { AuthService } from '../../../../Services/auth/authService';
import { LoginModel } from '../../../../Models/login.model';

// PrimeNG Imports
import { CardModule } from 'primeng/card';
import { InputTextModule } from 'primeng/inputtext';
import { PasswordModule } from 'primeng/password';
import { ButtonModule } from 'primeng/button';
import { ToastModule } from 'primeng/toast';
import { MessageService } from 'primeng/api';

@Component({
  selector: 'app-login',
  imports: [
    CommonModule,
    ReactiveFormsModule,
    CardModule,
    InputTextModule,
    PasswordModule,
    ButtonModule,
    ToastModule,
    RouterLink
  ],
  providers: [MessageService],
  templateUrl: './login.html',
  styleUrl: './login.scss',
})
export class Login {
  //inject
  router: Router = inject(Router)
  activatedRoute: ActivatedRoute = inject(ActivatedRoute)
  authSrv: AuthService = inject(AuthService)
  messageService: MessageService = inject(MessageService)
  private destroyRef = inject(DestroyRef)

  isLoading = signal<boolean>(false);
  errorMessage = signal<string>('');


  frmLogin: FormGroup = new FormGroup({
    email: new FormControl('', [Validators.required, Validators.email]),
    password: new FormControl('', [Validators.required, Validators.minLength(8)])
  })

  login() {
    if (this.frmLogin.invalid) {
      this.messageService.add({ severity: 'warn', summary: 'שגיאה', detail: 'נא למלא את כל השדות' });
      return
    }

    let user: LoginModel = {
      email: this.frmLogin.controls['email'].value,
      password: this.frmLogin.controls['password'].value
    }
    this.authSrv.login(user)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (res:any) => {
          setTimeout(() => {
            this.router.navigateByUrl('/allGift'); 
          }, 1000);
        },
        error: (err) => {
          this.isLoading.set(false)
          const msg = (err.status !== 0 && err.error) ? err.error : 'שגיאה בהתחברות, נא לנסות שוב';
          this.errorMessage.set(msg)
          this.messageService.add({ 
            severity: 'error', 
            summary: 'שגיאת התחברות', 
            detail: msg 
          });
          console.error('Login error:', err);
        }
      })
  }
}
