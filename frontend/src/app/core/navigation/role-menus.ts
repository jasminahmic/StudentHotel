/**
 * Side menu for every role area. RoleShellComponent reads the area from route data
 * ({ area: 'reception' }) and shows that menu. A new page = a new item here.
 * The route guard still protects the pages; the menu only shows the links.
 */
export type AppArea = 'admin' | 'reception' | 'student' | 'kitchen';

export interface MenuItem {
  labelKey: string;
  icon: string;
  route: string;
  /** true = active only on exactly this URL (needed for an area's start page). */
  exact?: boolean;
}

export interface MenuSection {
  titleKey?: string;
  items: MenuItem[];
}

export interface AreaMenu {
  titleKey: string;
  sections: MenuSection[];
}

export const ROLE_MENUS: Record<AppArea, AreaMenu> = {
  admin: {
    titleKey: 'ROLES.ADMIN',
    sections: [
      {
        titleKey: 'MENU.SECTIONS.ACCOMMODATION',
        items: [
          { labelKey: 'MENU.ROOMS', icon: 'meeting_room', route: '/admin/rooms' },
          { labelKey: 'MENU.CONTRACTS', icon: 'assignment', route: '/admin/contracts' },
          { labelKey: 'MENU.ABSENCES', icon: 'luggage', route: '/admin/absences' },
          { labelKey: 'MENU.BLACKLIST', icon: 'block', route: '/admin/blacklist' },
        ],
      },
      {
        titleKey: 'MENU.SECTIONS.FINANCE',
        items: [
          { labelKey: 'MENU.CHARGES', icon: 'receipt_long', route: '/admin/charges' },
          { labelKey: 'MENU.PAYMENTS', icon: 'payments', route: '/admin/payments' },
        ],
      },
      {
        titleKey: 'MENU.SECTIONS.SYSTEM',
        items: [
          { labelKey: 'MENU.USERS', icon: 'group', route: '/admin/users' },
          { labelKey: 'MENU.SETTINGS', icon: 'settings', route: '/admin/settings' },
          { labelKey: 'MENU.JOBS', icon: 'schedule', route: '/admin/jobs' },
        ],
      },
      // Course template examples, deleted in story #21
      {
        titleKey: 'MENU.SECTIONS.TEMPLATE',
        items: [
          { labelKey: 'MENU.CATEGORIES', icon: 'category', route: '/admin/product-categories' },
          { labelKey: 'MENU.PRODUCTS', icon: 'inventory_2', route: '/admin/products' },
          { labelKey: 'MENU.ORDERS', icon: 'shopping_cart', route: '/admin/orders' },
        ],
      },
    ],
  },
  reception: {
    titleKey: 'ROLES.RECEPTIONIST',
    sections: [
      { items: [{ labelKey: 'MENU.DASHBOARD', icon: 'dashboard', route: '/reception', exact: true }] },
      {
        titleKey: 'MENU.SECTIONS.ACCOMMODATION',
        items: [
          { labelKey: 'MENU.ROOMS', icon: 'meeting_room', route: '/reception/rooms' },
          { labelKey: 'MENU.CONTRACTS', icon: 'assignment', route: '/reception/contracts' },
          { labelKey: 'MENU.ABSENCES', icon: 'luggage', route: '/reception/absences' },
          { labelKey: 'MENU.BLACKLIST', icon: 'block', route: '/reception/blacklist' },
        ],
      },
      {
        titleKey: 'MENU.SECTIONS.FINANCE',
        items: [
          { labelKey: 'MENU.CHARGES', icon: 'receipt_long', route: '/reception/charges' },
          { labelKey: 'MENU.PAYMENTS', icon: 'payments', route: '/reception/payments' },
        ],
      },
    ],
  },
  student: {
    titleKey: 'ROLES.STUDENT',
    sections: [
      {
        items: [
          { labelKey: 'MENU.HOME', icon: 'home', route: '/student', exact: true },
          { labelKey: 'MENU.MY_CHARGES', icon: 'receipt_long', route: '/student/charges' },
          { labelKey: 'MENU.MY_ABSENCES', icon: 'luggage', route: '/student/absences' },
        ],
      },
    ],
  },
  // Kitchen pages (menus, meals, meal cards) are added by Member 3
  kitchen: {
    titleKey: 'ROLES.KITCHEN_STAFF',
    sections: [
      { items: [{ labelKey: 'MENU.HOME', icon: 'home', route: '/kitchen', exact: true }] },
    ],
  },
};
