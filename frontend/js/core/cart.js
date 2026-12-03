const STORAGE_KEY = "cafebee.cart.v1";
const MAX_QUANTITY = 20;

/**
 * The shopping cart. Saved in localStorage so it survives page changes.
 * Fires a "change" event whenever it changes, so any UI can stay in sync.
 */
export class Cart extends EventTarget {
  #lines = new Map(); // menuItemId -> { id, name, price, imageUrl, quantity }

  constructor() {
    super();
    this.#load();
    // Keep several open tabs in sync.
    window.addEventListener("storage", (event) => {
      if (event.key === STORAGE_KEY) {
        this.#load();
        this.#emit();
      }
    });
  }

  get lines() {
    return [...this.#lines.values()];
  }

  get count() {
    return this.lines.reduce((sum, line) => sum + line.quantity, 0);
  }

  get total() {
    return this.lines.reduce((sum, line) => sum + line.price * line.quantity, 0);
  }

  get isEmpty() {
    return this.#lines.size === 0;
  }

  add(item, quantity = 1) {
    const existing = this.#lines.get(item.id);
    const next = Math.min(MAX_QUANTITY, (existing?.quantity ?? 0) + quantity);
    this.#lines.set(item.id, {
      id: item.id,
      name: item.name,
      price: item.price,
      imageUrl: item.imageUrl,
      quantity: next,
    });
    this.#save();
  }

  setQuantity(id, quantity) {
    const line = this.#lines.get(id);
    if (!line) return;
    if (quantity <= 0) {
      this.#lines.delete(id);
    } else {
      line.quantity = Math.min(MAX_QUANTITY, quantity);
    }
    this.#save();
  }

  remove(id) {
    this.#lines.delete(id);
    this.#save();
  }

  clear() {
    this.#lines.clear();
    this.#save();
  }

  /** The shape the API expects for an order. */
  toOrderItems() {
    return this.lines.map((line) => ({ menuItemId: line.id, quantity: line.quantity }));
  }

  #load() {
    this.#lines.clear();
    try {
      const saved = JSON.parse(localStorage.getItem(STORAGE_KEY) ?? "[]");
      for (const line of saved) this.#lines.set(line.id, line);
    } catch {
      localStorage.removeItem(STORAGE_KEY);
    }
  }

  #save() {
    localStorage.setItem(STORAGE_KEY, JSON.stringify(this.lines));
    this.#emit();
  }

  #emit() {
    this.dispatchEvent(new Event("change"));
  }
}

/** One cart shared by every module on the page. */
export const cart = new Cart();
