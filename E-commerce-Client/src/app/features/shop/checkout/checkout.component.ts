import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { Observable } from 'rxjs';
import { take } from 'rxjs/operators';
import { CartService, CartItem } from '../../../core/services/cart.service';
import { ApiService } from '../../../core/services/api.service';

@Component({
  selector: 'app-checkout',
  templateUrl: './checkout.component.html',
  styleUrl: './checkout.component.css',
})
export class CheckoutComponent implements OnInit {
  checkoutForm!: FormGroup;
  items$!: Observable<CartItem[]>;
  total$!: Observable<number>;
  isLoading = false;
  isSuccess = false;
  error: string | null = null;

  constructor(
    private fb: FormBuilder,
    private cartService: CartService,
    private apiService: ApiService,
    private router: Router,
  ) {}

  ngOnInit(): void {
    this.items$ = this.cartService.items$;
    this.total$ = this.cartService.total$;
    this.checkoutForm = this.fb.group({
      address: ['', [Validators.required, Validators.minLength(10)]],
    });
  }

  get addressControl() {
    return this.checkoutForm.get('address')!;
  }

  placeOrder(): void {
    if (this.checkoutForm.invalid) {
      this.checkoutForm.markAllAsTouched();
      return;
    }
    this.isLoading = true;
    this.error = null;

    this.cartService.items$.pipe(take(1)).subscribe((items) => {
      const body = {
        address: this.checkoutForm.value.address as string,
        orderItems: items.map((i) => ({
          productId: i.product.id,
          quantity: i.quantity,
        })),
      };

      this.apiService.post<{ message: string }>('order', body).subscribe({
        next: () => {
          this.isLoading = false;
          this.isSuccess = true;
          this.cartService.clearCart();
        },
        error: () => {
          this.isLoading = false;
          this.error = 'Failed to place order. Please try again.';
        },
      });
    });
  }
}
