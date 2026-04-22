import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-header',
  standalone: true,
  imports: [CommonModule],
  template: `
    <header class="header">
      <div class="header-content">
        <div class="logo-section">
          <i class="fas fa-hospital-symbol"></i>
          <h1>Clinical Control Tower</h1>
        </div>
        
        <div class="header-actions">
          <div class="status-indicator">
            <span class="status-dot"></span>
            <span>System Online</span>
          </div>
          
          <div class="user-menu">
            <i class="fas fa-user-circle"></i>
            <span>Admin User</span>
          </div>
        </div>
      </div>
    </header>
  `,
  styles: [`
    .header {
      background: var(--bg-primary);
      border-bottom: 1px solid var(--border-color);
      box-shadow: var(--shadow-sm);
      position: sticky;
      top: 0;
      z-index: 100;
    }

    .header-content {
      display: flex;
      align-items: center;
      justify-content: space-between;
      padding: 1rem 2rem;
      max-width: 100%;
    }

    .logo-section {
      display: flex;
      align-items: center;
      gap: 0.75rem;
    }

    .logo-section i {
      font-size: 2rem;
      color: var(--primary-color);
    }

    .logo-section h1 {
      font-size: 1.5rem;
      font-weight: 700;
      color: var(--text-primary);
      margin: 0;
    }

    .header-actions {
      display: flex;
      align-items: center;
      gap: 2rem;
    }

    .status-indicator {
      display: flex;
      align-items: center;
      gap: 0.5rem;
      font-size: 0.875rem;
      color: var(--text-secondary);
    }

    .status-dot {
      width: 8px;
      height: 8px;
      background: var(--success-color);
      border-radius: 50%;
      animation: pulse 2s infinite;
    }

    @keyframes pulse {
      0%, 100% { opacity: 1; }
      50% { opacity: 0.5; }
    }

    .user-menu {
      display: flex;
      align-items: center;
      gap: 0.5rem;
      padding: 0.5rem 1rem;
      border-radius: 8px;
      background: var(--bg-secondary);
      color: var(--text-secondary);
      cursor: pointer;
      transition: background-color 0.2s ease;
    }

    .user-menu:hover {
      background: var(--bg-tertiary);
    }

    .user-menu i {
      font-size: 1.25rem;
    }

    @media (max-width: 768px) {
      .header-content {
        padding: 1rem;
      }

      .logo-section h1 {
        font-size: 1.25rem;
      }

      .header-actions {
        gap: 1rem;
      }

      .status-indicator span,
      .user-menu span {
        display: none;
      }
    }
  `]
})
export class HeaderComponent {}