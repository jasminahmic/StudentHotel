import {PageRequest} from './page-request';

/**
 * Base request for paged lists.
 * Corresponds to: BasePagedQuery.cs
 */
export class BasePagedQuery {
  paging: PageRequest;

  /** Column to sort by; null = the backend's default order. */
  sortBy?: string | null;
  sortDescending?: boolean | null;

  constructor() {
    this.paging = new PageRequest();
  }
}
