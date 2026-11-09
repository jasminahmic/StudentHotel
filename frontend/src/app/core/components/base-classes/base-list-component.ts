
import {BaseComponent} from './base-component';

export abstract class BaseListComponent<TItem> extends BaseComponent{
  items: TItem[] = [];

  /**
   * Child components load their own data.
   */
  protected abstract loadData(): void;

  /**
   * Helper to call from the child component's ngOnInit.
   */
  protected initList(): void {
    this.loadData();
  }
}
