import { Component, inject, OnInit, DestroyRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule, ReactiveFormsModule, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { CartService } from '../../../../Services/cart/cart-service';
import { CartItem } from '../../../../Models/cart.model';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';


// PrimeNG Imports
import { CardModule } from 'primeng/card';
import { InputTextModule } from 'primeng/inputtext';
import { ButtonModule } from 'primeng/button';
import { DividerModule } from 'primeng/divider';
import { ToastModule } from 'primeng/toast';
import { MessageService } from 'primeng/api';
import { InputMaskModule } from 'primeng/inputmask';
import { DropdownModule } from 'primeng/dropdown';

@Component({
  selector: 'app-payment',
  imports: [
    CommonModule, 
    FormsModule, 
    ReactiveFormsModule,
    CardModule,
    InputTextModule,
    ButtonModule,
    DividerModule,
    ToastModule,
    RouterLink,
    InputMaskModule,
    DropdownModule
  ],
  providers: [MessageService],
  templateUrl: './payment.html',
  styleUrl: './payment.scss',
})
export class Payment implements OnInit {
  private fb: FormBuilder = inject(FormBuilder);
  private cartSrvc: CartService = inject(CartService);
  private messageService: MessageService = inject(MessageService);
  private router: Router = inject(Router);
  private destroyRef = inject(DestroyRef);

  paymentForm!: FormGroup;
  cartItems: CartItem[] = [];
  totalAmount: number = 0;
  isProcessing: boolean = false;

  months = [
    { label: '01', value: '01' },
    { label: '02', value: '02' },
    { label: '03', value: '03' },
    { label: '04', value: '04' },
    { label: '05', value: '05' },
    { label: '06', value: '06' },
    { label: '07', value: '07' },
    { label: '08', value: '08' },
    { label: '09', value: '09' },
    { label: '10', value: '10' },
    { label: '11', value: '11' },
    { label: '12', value: '12' },
  ];

  years: { label: string; value: string }[] = [];

  ngOnInit() {
    this.initializeForm();
    this.loadCartItems();
    this.generateYears();
  }

  initializeForm() {
    this.paymentForm = this.fb.group({
      cardNumber: ['', [Validators.required, Validators.pattern(/^\d{16}$/)]],
      cardHolder: ['', [Validators.required, Validators.minLength(3)]],
      expiryMonth: ['', Validators.required],
      expiryYear: ['', Validators.required],
      cvv: ['', [Validators.required, Validators.pattern(/^\d{3,4}$/)]],
      billingAddress: ['', Validators.required],
      email: ['', [Validators.required, Validators.email]],
      phone: ['', [Validators.required, Validators.pattern(/^05\d{8}$/)]],
    });
  }

  generateYears() {
    const currentYear = new Date().getFullYear();
    for (let i = 0; i < 10; i++) {
      const year = currentYear + i;
      this.years.push({ label: year.toString(), value: year.toString() });
    }
  }

  loadCartItems() {
    this.cartSrvc.getCartItems()
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (data) => {
          this.cartItems = data;
          this.calculateTotal();
        },
        error: (err) => {
          console.error('Error loading cart items:', err);
          this.messageService.add({
            severity: 'error',
            summary: 'שגיאה',
            detail: 'לא ניתן לטעון את פרטי העגלה'
          });
        }
      });
  }

  calculateTotal() {
    this.totalAmount = this.cartItems.reduce((sum, item) => sum + item.totalPrice, 0);
  }

  onSubmit() {
    if (this.paymentForm.valid && !this.isProcessing) {
      this.isProcessing = true;
      
      // Actually process the checkout
      this.cartSrvc.checkout()
        .pipe(takeUntilDestroyed(this.destroyRef))
        .subscribe({
          next: () => {
            this.messageService.add({
              severity: 'success',
              summary: 'תשלום הצליח!',
              detail: 'הזמנתך התקבלה בהצלחה'
            });
            
            setTimeout(() => {
              this.isProcessing = false;
              this.router.navigate(['/my-purchases']);
            }, 1500);
          },
          error: (err) => {
            this.isProcessing = false;
            const errorMsg = err.error?.message || err.message || 'התשלום נכשל, אנא נסה שוב';
            this.messageService.add({
              severity: 'error',
              summary: 'שגיאה',
              detail: errorMsg
            });
            console.error('Checkout error:', err);
          }
        });
    } else {
      this.messageService.add({
        severity: 'warn',
        summary: 'שגיאה',
        detail: 'אנא מלא את כל השדות הנדרשים'
      });
      this.markFormGroupTouched(this.paymentForm);
    }
  }

  markFormGroupTouched(formGroup: FormGroup) {
    Object.keys(formGroup.controls).forEach(key => {
      const control = formGroup.get(key);
      control?.markAsTouched();
    });
  }

  isFieldInvalid(fieldName: string): boolean {
    const field = this.paymentForm.get(fieldName);
    return !!(field && field.invalid && (field.dirty || field.touched));
  }

  getErrorMessage(fieldName: string): string {
    const field = this.paymentForm.get(fieldName);
    if (field?.hasError('required')) return 'שדה חובה';
    if (field?.hasError('email')) return 'כתובת דוא"ל לא תקינה';
    if (field?.hasError('pattern')) {
      if (fieldName === 'cardNumber') return 'מספר כרטיס חייב להכיל 16 ספרות';
      if (fieldName === 'cvv') return 'CVV חייב להכיל 3-4 ספרות';
      if (fieldName === 'phone') return 'מספר טלפון לא תקין';
    }
    if (field?.hasError('minLength')) return 'שדה קצר מדי';
    return '';
  }
}


