import { TestBed } from '@angular/core/testing';
import { CartService, CartItem } from './cart.service';
import { Product } from '../models/product.model';

const makeProduct = (id: number, price = 10): Product => ({
  id,
  name: `Product ${id}`,
  description: '',
  price,
});

describe('CartService', () => {
  let service: CartService;

  beforeEach(() => {
    localStorage.clear();
    TestBed.configureTestingModule({});
    service = TestBed.inject(CartService);
  });

  afterEach(() => localStorage.clear());

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  it('should start with an empty cart when localStorage is empty', () => {
    let items: CartItem[] = [];
    service.items$.subscribe((v) => (items = v));
    expect(items).toEqual([]);
  });

  it('addItem() should add a new product to the cart', () => {
    const product = makeProduct(1);
    service.addItem(product);

    let items: CartItem[] = [];
    service.items$.subscribe((v) => (items = v));

    expect(items.length).toBe(1);
    expect(items[0].product).toEqual(product);
    expect(items[0].quantity).toBe(1);
  });

  it('addItem() should use the provided quantity', () => {
    service.addItem(makeProduct(1), 3);

    let items: CartItem[] = [];
    service.items$.subscribe((v) => (items = v));

    expect(items[0].quantity).toBe(3);
  });

  it('addItem() should increment quantity when the product already exists', () => {
    const product = makeProduct(1);
    service.addItem(product, 2);
    service.addItem(product, 3);

    let items: CartItem[] = [];
    service.items$.subscribe((v) => (items = v));

    expect(items.length).toBe(1);
    expect(items[0].quantity).toBe(5);
  });

  it('addItem() should treat different product ids as separate entries', () => {
    service.addItem(makeProduct(1));
    service.addItem(makeProduct(2));

    let items: CartItem[] = [];
    service.items$.subscribe((v) => (items = v));

    expect(items.length).toBe(2);
  });

  it('removeItem() should remove the matching product', () => {
    service.addItem(makeProduct(1));
    service.addItem(makeProduct(2));
    service.removeItem(1);

    let items: CartItem[] = [];
    service.items$.subscribe((v) => (items = v));

    expect(items.length).toBe(1);
    expect(items[0].product.id).toBe(2);
  });

  it('removeItem() with a non-existent id should leave the cart unchanged', () => {
    service.addItem(makeProduct(1));
    service.removeItem(999);

    let items: CartItem[] = [];
    service.items$.subscribe((v) => (items = v));

    expect(items.length).toBe(1);
  });

  it('updateQuantity() should update the quantity of the matching product', () => {
    service.addItem(makeProduct(1), 2);
    service.updateQuantity(1, 7);

    let items: CartItem[] = [];
    service.items$.subscribe((v) => (items = v));

    expect(items[0].quantity).toBe(7);
  });

  it('updateQuantity() should not mutate other cart items', () => {
    service.addItem(makeProduct(1), 2);
    service.addItem(makeProduct(2), 4);
    service.updateQuantity(1, 9);

    let items: CartItem[] = [];
    service.items$.subscribe((v) => (items = v));

    expect(items.find((i) => i.product.id === 2)!.quantity).toBe(4);
  });

  it('updateQuantity() with quantity <= 0 should remove the item', () => {
    service.addItem(makeProduct(1), 2);
    service.updateQuantity(1, 0);

    let items: CartItem[] = [];
    service.items$.subscribe((v) => (items = v));

    expect(items.length).toBe(0);
  });

  it('updateQuantity() with negative quantity should remove the item', () => {
    service.addItem(makeProduct(1), 2);
    service.updateQuantity(1, -1);

    let items: CartItem[] = [];
    service.items$.subscribe((v) => (items = v));

    expect(items.length).toBe(0);
  });

  it('clearCart() should empty the cart', () => {
    service.addItem(makeProduct(1));
    service.addItem(makeProduct(2));
    service.clearCart();

    let items: CartItem[] = [];
    service.items$.subscribe((v) => (items = v));

    expect(items).toEqual([]);
  });

  it('clearCart() should leave an empty array in localStorage', () => {
    service.addItem(makeProduct(1));
    service.clearCart();

    expect(localStorage.getItem('cart')).toBe('[]');
  });

  it('itemCount$ should return 0 for an empty cart', () => {
    let count = -1;
    service.itemCount$.subscribe((v) => (count = v));
    expect(count).toBe(0);
  });

  it('itemCount$ should sum all item quantities', () => {
    service.addItem(makeProduct(1), 2);
    service.addItem(makeProduct(2), 3);

    let count = -1;
    service.itemCount$.subscribe((v) => (count = v));

    expect(count).toBe(5);
  });

  it('itemCount$ should update after removeItem()', () => {
    service.addItem(makeProduct(1), 2);
    service.addItem(makeProduct(2), 3);
    service.removeItem(1);

    let count = -1;
    service.itemCount$.subscribe((v) => (count = v));

    expect(count).toBe(3);
  });

  it('total$ should return 0 for an empty cart', () => {
    let total = -1;
    service.total$.subscribe((v) => (total = v));
    expect(total).toBe(0);
  });

  it('total$ should calculate price × quantity for each item', () => {
    service.addItem(makeProduct(1, 5), 2); // 10
    service.addItem(makeProduct(2, 3), 4); // 12

    let total = -1;
    service.total$.subscribe((v) => (total = v));

    expect(total).toBe(22);
  });

  it('total$ should update after updateQuantity()', () => {
    service.addItem(makeProduct(1, 10), 2); // 20
    service.updateQuantity(1, 5); // now 50

    let total = -1;
    service.total$.subscribe((v) => (total = v));

    expect(total).toBe(50);
  });

  it('should persist cart items to localStorage on change', () => {
    const product = makeProduct(1, 10);
    service.addItem(product, 2);

    const stored = JSON.parse(localStorage.getItem('cart')!);
    expect(stored.length).toBe(1);
    expect(stored[0].quantity).toBe(2);
  });

  it('should restore cart items from localStorage on initialisation', () => {
    const seed: CartItem[] = [{ product: makeProduct(1, 10), quantity: 3 }];
    localStorage.setItem('cart', JSON.stringify(seed));

    TestBed.resetTestingModule();
    TestBed.configureTestingModule({});
    const freshService = TestBed.inject(CartService);

    let items: CartItem[] = [];
    freshService.items$.subscribe((v) => (items = v));

    expect(items.length).toBe(1);
    expect(items[0].quantity).toBe(3);
  });

  it('should return an empty cart when localStorage contains invalid JSON', () => {
    localStorage.setItem('cart', '{invalid json}');

    TestBed.resetTestingModule();
    TestBed.configureTestingModule({});
    const freshService = TestBed.inject(CartService);

    let items: CartItem[] = [];
    freshService.items$.subscribe((v) => (items = v));

    expect(items).toEqual([]);
  });
});
