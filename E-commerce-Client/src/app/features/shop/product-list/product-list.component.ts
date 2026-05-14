import { Component, OnInit } from '@angular/core';
import { ApiService } from '../../../core/services/api.service';
import { CartService } from '../../../core/services/cart.service';
import { Product } from '../../../core/models/product.model';

@Component({
  selector: 'app-product-list',
  templateUrl: './product-list.component.html',
  styleUrl: './product-list.component.css',
})
export class ProductListComponent implements OnInit {
  products: Product[] = [];
  filteredProducts: Product[] = [];
  searchQuery = '';
  quantityMap: Record<number, number> = {};
  isLoading = true;
  error: string | null = null;

  constructor(
    private api: ApiService,
    private cartService: CartService,
  ) {}

  ngOnInit(): void {
    this.api.get<Product[]>('products').subscribe({
      next: (data) => {
        this.products = data;
        this.filteredProducts = data;
        this.isLoading = false;
      },
      error: () => {
        this.error = 'Failed to load products. Please try again.';
        this.isLoading = false;
      },
    });
  }

  addToCart(product: Product): void {
    this.cartService.addItem(product, this.getQty(product.id));
    this.quantityMap[product.id] = 1;
  }

  getQty(productId: number): number {
    return this.quantityMap[productId] ?? 1;
  }

  setQty(productId: number, value: string): void {
    this.quantityMap[productId] = Math.max(1, parseInt(value, 10) || 1);
  }

  incrementQty(productId: number): void {
    this.quantityMap[productId] = this.getQty(productId) + 1;
  }

  decrementQty(productId: number): void {
    this.quantityMap[productId] = Math.max(1, this.getQty(productId) - 1);
  }

  onSearch(): void {
    const q = this.searchQuery.trim().toLowerCase();
    this.filteredProducts = q
      ? this.products.filter(
          (p) =>
            p.name.toLowerCase().includes(q) ||
            p.description.toLowerCase().includes(q),
        )
      : this.products;
  }
}
