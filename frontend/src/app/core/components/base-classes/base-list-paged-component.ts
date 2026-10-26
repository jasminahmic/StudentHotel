import { Sort } from '@angular/material/sort';
import { PageResult } from '../../models/paging/page-result';
import {BaseListComponent} from './base-list-component';
import {BasePagedQuery} from '../../models/paging/base-paged-query';

export abstract class BaseListPagedComponent<TItem, TRequest extends BasePagedQuery>
  extends BaseListComponent<TItem> {

  constructor() {
    super();
  }

  request!: TRequest;
  totalItems = 0;
  totalPages = 0;

  get paging(){
    return this.request.paging;
  }

  protected abstract loadPagedData(): void;

  protected override loadData(): void {
    this.loadPagedData();
  }

  protected handlePageResult(result: PageResult<TItem>) {
    this.items = result.items;
    this.totalItems = result.totalItems;
    this.totalPages = result.totalPages;
  }

  goToPage(page: number): void {
    if (page < 1 || (this.totalPages && page > this.totalPages)) return;
    this.paging.page = page;
    this.loadPagedData();
  }

  nextPage() { this.goToPage(this.paging.page + 1); }
  prevPage() { this.goToPage(this.paging.page - 1); }

  changePageSize(size: number) {
    this.paging.pageSize = size;
    this.paging.page = 1;
    this.loadPagedData();
  }

  /**
   * Called by (matSortChange) on the table. Sorting is done by the backend,
   * because one page only holds part of the data. New sort -> back to page 1.
   */
  onSortChange(sort: Sort): void {
    this.request.sortBy = sort.direction ? sort.active : null;
    this.request.sortDescending = sort.direction === 'desc';
    this.paging.page = 1;
    this.loadPagedData();
  }
}
