import { Injectable } from '@angular/core';
import { Router } from '@angular/router';
import { BehaviorSubject } from 'rxjs';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private loggedIn = new BehaviorSubject<boolean>(this.hasToken());

  constructor(private router: Router) {}

  private hasToken(): boolean {
    return !!localStorage.getItem('token');
  }

  getToken(): string | null {
    return localStorage.getItem('token');
  }

  getName(): string {
    return localStorage.getItem('userName') ?? '';
  }

  login(token: string, name: string) {
    localStorage.setItem('token', token);
    localStorage.setItem('userName', name);
    this.loggedIn.next(true);
    this.router.navigate(['/shop/product-list']);
  }

  logout() {
    localStorage.removeItem('token');
    localStorage.removeItem('userName');
    this.loggedIn.next(false);
    this.router.navigate(['/auth/login']);
  }

  get isLoggedIn$() {
    return this.loggedIn.asObservable();
  }
}
