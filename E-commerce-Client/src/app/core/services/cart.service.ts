import { Injectable } from '@angular/core';
import { BehaviorSubject, map } from 'rxjs';
import { Product } from '../models/product.model';

export interface CartItem {
  product: Product;
  quantity: number;
}

@Injectable({ providedIn: 'root' })
export class CartService {
  private readonly STORAGE_KEY = 'cart';
  private _items = new BehaviorSubject<CartItem[]>(this.loadFromStorage());

  readonly items$ = this._items.asObservable();

  readonly itemCount$ = this.items$.pipe(
    map((items) => items.reduce((sum, i) => sum + i.quantity, 0)),
  );

  readonly total$ = this.items$.pipe(
    map((items) =>
      items.reduce((sum, i) => sum + i.product.price * i.quantity, 0),
    ),
  );

  constructor() {
    this._items.subscribe((items) =>
      localStorage.setItem(this.STORAGE_KEY, JSON.stringify(items)),
    );
  }

  private loadFromStorage(): CartItem[] {
    try {
      const raw = localStorage.getItem('cart');
      return raw ? (JSON.parse(raw) as CartItem[]) : [];
    } catch {
      return [];
    }
  }

  addItem(product: Product, qty = 1): void {
    const current = this._items.value;
    const existing = current.find((i) => i.product.id === product.id);
    if (existing) {
      this._items.next(
        current.map((i) =>
          i.product.id === product.id
            ? { ...i, quantity: i.quantity + qty }
            : i,
        ),
      );
    } else {
      this._items.next([...current, { product, quantity: qty }]);
    }
  }

  removeItem(productId: number): void {
    this._items.next(
      this._items.value.filter((i) => i.product.id !== productId),
    );
  }

  updateQuantity(productId: number, quantity: number): void {
    if (quantity <= 0) {
      this.removeItem(productId);
      return;
    }
    this._items.next(
      this._items.value.map((i) =>
        i.product.id === productId ? { ...i, quantity } : i,
      ),
    );
  }

  clearCart(): void {
    localStorage.removeItem(this.STORAGE_KEY);
    this._items.next([]);
  }
}
