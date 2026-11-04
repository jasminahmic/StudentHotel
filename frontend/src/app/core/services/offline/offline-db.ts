/**
 * Very small promise wrapper around the browser's IndexedDB (story #18, PWA).
 * IndexedDB is a database inside the browser: the data stays after a reload and works offline.
 *
 * Two stores:
 * - 'api-cache'  : last GET response per URL (key = "<userId>|<url>"), used to show pages offline
 * - 'sync-queue' : changes made offline (cash "mark as paid", move-out), sent when back online
 */
const DB_NAME = 'student-hotel-offline';
const DB_VERSION = 1;

export const API_CACHE_STORE = 'api-cache';
export const SYNC_QUEUE_STORE = 'sync-queue';

let dbPromise: Promise<IDBDatabase> | null = null;

function openDb(): Promise<IDBDatabase> {
  if (!dbPromise) {
    dbPromise = new Promise((resolve, reject) => {
      const request = indexedDB.open(DB_NAME, DB_VERSION);

      // Runs only the first time (or when DB_VERSION goes up): create the stores
      request.onupgradeneeded = () => {
        const db = request.result;
        if (!db.objectStoreNames.contains(API_CACHE_STORE)) {
          db.createObjectStore(API_CACHE_STORE, { keyPath: 'key' });
        }
        if (!db.objectStoreNames.contains(SYNC_QUEUE_STORE)) {
          db.createObjectStore(SYNC_QUEUE_STORE, { keyPath: 'id', autoIncrement: true });
        }
      };

      request.onsuccess = () => resolve(request.result);
      request.onerror = () => {
        dbPromise = null; // try again next time
        reject(request.error);
      };
    });
  }
  return dbPromise;
}

/** Runs one request in a transaction and returns its result. */
async function run<T>(
  storeName: string,
  mode: IDBTransactionMode,
  action: (store: IDBObjectStore) => IDBRequest
): Promise<T> {
  const db = await openDb();
  return new Promise<T>((resolve, reject) => {
    const tx = db.transaction(storeName, mode);
    const request = action(tx.objectStore(storeName));
    tx.oncomplete = () => resolve(request.result as T);
    tx.onerror = () => reject(tx.error);
    tx.onabort = () => reject(tx.error);
  });
}

export const offlineDb = {
  get<T>(store: string, key: IDBValidKey): Promise<T | undefined> {
    return run<T | undefined>(store, 'readonly', (s) => s.get(key));
  },

  getAll<T>(store: string): Promise<T[]> {
    return run<T[]>(store, 'readonly', (s) => s.getAll());
  },

  /** Insert or replace; returns the key (the new id for the auto-increment store). */
  put(store: string, value: unknown): Promise<IDBValidKey> {
    return run<IDBValidKey>(store, 'readwrite', (s) => s.put(value));
  },

  delete(store: string, key: IDBValidKey): Promise<void> {
    return run<void>(store, 'readwrite', (s) => s.delete(key));
  },

  clear(store: string): Promise<void> {
    return run<void>(store, 'readwrite', (s) => s.clear());
  }
};
