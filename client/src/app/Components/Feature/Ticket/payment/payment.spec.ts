import { ComponentFixture, TestBed } from '@angular/core/testing';
import { ReactiveFormsModule } from '@angular/forms';
import { RouterTestingModule } from '@angular/router/testing';
import { MessageService } from 'primeng/api';
import { Payment } from './payment';
import { CartService } from '../../../../Services/cart/cart-service';
import { of } from 'rxjs';

describe('Payment', () => {
  let component: Payment;
  let fixture: ComponentFixture<Payment>;
  let cartServiceSpy: jasmine.SpyObj<CartService>;
  let messageServiceSpy: jasmine.SpyObj<MessageService>;

  beforeEach(async () => {
    const cartSpy = jasmine.createSpyObj('CartService', ['getCartItems']);
    const msgSpy = jasmine.createSpyObj('MessageService', ['add']);

    await TestBed.configureTestingModule({
      imports: [Payment, ReactiveFormsModule, RouterTestingModule],
      providers: [
        { provide: CartService, useValue: cartSpy },
        { provide: MessageService, useValue: msgSpy }
      ]
    }).compileComponents();

    cartServiceSpy = TestBed.inject(CartService) as jasmine.SpyObj<CartService>;
    messageServiceSpy = TestBed.inject(MessageService) as jasmine.SpyObj<MessageService>;
    
    cartServiceSpy.getCartItems.and.returnValue(of([]));
    
    fixture = TestBed.createComponent(Payment);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('should initialize payment form with empty values', () => {
    expect(component.paymentForm).toBeDefined();
    expect(component.paymentForm.get('cardNumber')?.value).toBe('');
    expect(component.paymentForm.get('cardHolder')?.value).toBe('');
  });

  it('should validate card number field', () => {
    const cardNumber = component.paymentForm.get('cardNumber');
    
    cardNumber?.setValue('');
    expect(cardNumber?.hasError('required')).toBeTruthy();
    
    cardNumber?.setValue('123');
    expect(cardNumber?.hasError('pattern')).toBeTruthy();
    
    cardNumber?.setValue('1234567890123456');
    expect(cardNumber?.valid).toBeTruthy();
  });

  it('should validate email field', () => {
    const email = component.paymentForm.get('email');
    
    email?.setValue('invalid-email');
    expect(email?.hasError('email')).toBeTruthy();
    
    email?.setValue('test@example.com');
    expect(email?.valid).toBeTruthy();
  });

  it('should calculate total amount correctly', () => {
    component.cartItems = [
      { id: 1, giftId: 1, giftName: 'Test Gift 1', giftImage: '', pricePerTicket: 10, quantity: 2, totalPrice: 20 },
      { id: 2, giftId: 2, giftName: 'Test Gift 2', giftImage: '', pricePerTicket: 15, quantity: 1, totalPrice: 15 }
    ];
    
    component.calculateTotal();
    expect(component.totalAmount).toBe(35);
  });

  it('should mark form as touched when submitted invalid', () => {
    component.paymentForm.setValue({
      cardNumber: '',
      cardHolder: '',
      expiryMonth: '',
      expiryYear: '',
      cvv: '',
      billingAddress: '',
      email: '',
      phone: ''
    });

    component.onSubmit();
    
    expect(component.paymentForm.touched).toBeTruthy();
    expect(messageServiceSpy.add).toHaveBeenCalled();
  });
});
