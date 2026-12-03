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

  /** How many more of this item can go in the cart right now. */
  roomFor(item) {
    const inCart = this.#lines.get(item.id)?.quantity ?? 0;
    const limit = Math.min(MAX_QUANTITY, item.stock ?? MAX_QUANTITY);
    return Math.max(0, limit - inCart);
  }

  /** Adds up to what's in stock. Returns how many were actually added. */
  add(item, quantity = 1) {
    const existing = this.#lines.get(item.id);
    const added = Math.min(quantity, this.roomFor(item));
    if (added <= 0) return 0;
    this.#lines.set(item.id, {
      id: item.id,
      name: item.name,
      price: item.price,
      imageUrl: item.imageUrl,
      stock: item.stock,
      isAvailable: item.isAvailable,
      quantity: (existing?.quantity ?? 0) + added,
    });
    this.#save();
    return added;
  }

  /**
   * Applies live stock changes. Returns the lines that just sold out, so the page can say so.
   */
  applyStock(changes) {
    const soldOut = [];
    let changed = false;
    for (const change of changes) {
      const line = this.#lines.get(change.id);
      if (!line || (line.stock === change.stock && line.isAvailable === change.isAvailable)) continue;
      if (line.isAvailable !== false && !change.isAvailable) soldOut.push(line);
      line.stock = change.stock;
      line.isAvailable = change.isAvailable;
      changed = true;
    }
    if (changed) this.#save();
    return soldOut;
  }

  /** Lines that can't be ordered as they are: sold out, or more than what's left. */
  get problems() {
    return this.lines.filter((l) => l.isAvailable === false || (l.stock != null && l.quantity > l.stock));
  }

  setQuantity(id, quantity) {
    const line = this.#lines.get(id);
    if (!line) return;
    if (quantity <= 0) {
      this.#lines.delete(id);
    } else {
      // Only adding is limited by stock; lowering a quantity always works.
      const limit = quantity > line.quantity ? Math.min(MAX_QUANTITY, line.stock ?? MAX_QUANTITY) : MAX_QUANTITY;
      line.quantity = Math.min(limit, quantity);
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
