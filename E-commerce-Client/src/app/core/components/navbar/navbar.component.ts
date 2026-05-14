import { Component } from '@angular/core';
import { AuthService } from '../../services/auth.service';
import { CartService } from '../../services/cart.service';

@Component({
  selector: 'app-navbar',
  templateUrl: './navbar.component.html',
  styleUrl: './navbar.component.css',
})
export class NavbarComponent {
  itemCount$;

  get userName(): string {
    return this.authService.getName();
  }

  constructor(
    private authService: AuthService,
    private cartService: CartService,
  ) {
    this.itemCount$ = this.cartService.itemCount$;
  }

  logout(): void {
    this.cartService.clearCart();
    this.authService.logout();
  }
}
