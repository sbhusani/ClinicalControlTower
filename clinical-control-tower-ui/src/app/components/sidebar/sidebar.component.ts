import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule, Router } from '@angular/router';

interface MenuItem {
  label: string;
  icon: string;
  route: string;
  badge?: string;
}

@Component({
  selector: 'app-sidebar',
  standalone: true,
  imports: [CommonModule, RouterModule],
  template: `
    <nav class="sidebar">
      <div class="sidebar-content">
        <ul class="menu-list">
          <li *ngFor="let item of menuItems" class="menu-item">
            <a 
              [routerLink]="item.route" 
              routerLinkActive="active"
              class="menu-link"
            >
              <i [class]="item.icon"></i>
              <span class="menu-label">{{ item.label }}</span>
              <span *ngIf="item.badge" class="menu-badge">{{ item.badge }}</span>
            </a>
          </li>
        </ul>
      </div>
    </nav>
  `,
  styles: [`
    .sidebar {
      width: 280px;
      background: var(--bg-primary);
      border-right: 1px solid var(--border-color);
      height: calc(100vh - 73px);
      overflow-y: auto;
    }

    .sidebar-content {
      padding: 1.5rem 0;
    }

    .menu-list {
      list-style: none;
      margin: 0;
      padding: 0;
    }

    .menu-item {
      margin-bottom: 0.25rem;
    }

    .menu-link {
      display: flex;
      align-items: center;
      padding: 0.75rem 1.5rem;
      color: var(--text-secondary);
      text-decoration: none;
      transition: all 0.2s ease;
      border-right: 3px solid transparent;
    }

    .menu-link:hover {
      background: var(--bg-secondary);
      color: var(--text-primary);
    }

    .menu-link.active {
      background: var(--bg-secondary);
      color: var(--primary-color);
      border-right-color: var(--primary-color);
      font-weight: 500;
    }

    .menu-link i {
      width: 20px;
      font-size: 1.125rem;
      margin-right: 0.75rem;
    }

    .menu-label {
      flex: 1;
      font-size: 0.875rem;
    }

    .menu-badge {
      background: var(--danger-color);
      color: white;
      font-size: 0.75rem;
      padding: 0.125rem 0.5rem;
      border-radius: 9999px;
      font-weight: 500;
      min-width: 20px;
      text-align: center;
    }

    @media (max-width: 768px) {
      .sidebar {
        width: 60px;
      }

      .menu-label,
      .menu-badge {
        display: none;
      }

      .menu-link {
        justify-content: center;
        padding: 0.75rem;
      }

      .menu-link i {
        margin-right: 0;
      }
    }
  `]
})
export class SidebarComponent {
  menuItems: MenuItem[] = [
    {
      label: 'Dashboard',
      icon: 'fas fa-tachometer-alt',
      route: '/dashboard'
    },
    {
      label: 'Shipments',
      icon: 'fas fa-shipping-fast',
      route: '/shipments',
      badge: '12'
    },
    {
      label: 'Inventory',
      icon: 'fas fa-boxes',
      route: '/inventory',
      badge: '3'
    },
    {
      label: 'Alerts',
      icon: 'fas fa-exclamation-triangle',
      route: '/alerts',
      badge: '5'
    },
    {
      label: 'Analytics',
      icon: 'fas fa-chart-line',
      route: '/analytics'
    }
  ];

  constructor(private router: Router) {}
}