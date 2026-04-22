import { Component, Input } from '@angular/core';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-metric-card',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div class="metric-card" [class]="'metric-card--' + color">
      <div class="metric-card__icon">
        <i [class]="icon"></i>
      </div>
      <div class="metric-card__content">
        <div class="metric-card__title">{{ title }}</div>
        <div class="metric-card__value">{{ formatValue(value) }}</div>
        <div *ngIf="subtitle" class="metric-card__subtitle">{{ subtitle }}</div>
      </div>
    </div>
  `,
  styles: [`
    .metric-card {
      background: var(--bg-primary);
      border-radius: 12px;
      padding: 1.5rem;
      box-shadow: var(--shadow-sm);
      border: 1px solid var(--border-color);
      display: flex;
      align-items: center;
      gap: 1rem;
      transition: transform 0.2s ease, box-shadow 0.2s ease;
    }

    .metric-card:hover {
      transform: translateY(-2px);
      box-shadow: var(--shadow-md);
    }

    .metric-card__icon {
      width: 60px;
      height: 60px;
      border-radius: 12px;
      display: flex;
      align-items: center;
      justify-content: center;
      font-size: 1.5rem;
      color: white;
    }

    .metric-card--primary .metric-card__icon {
      background: var(--primary-color);
    }

    .metric-card--success .metric-card__icon {
      background: var(--success-color);
    }

    .metric-card--warning .metric-card__icon {
      background: var(--warning-color);
    }

    .metric-card--danger .metric-card__icon {
      background: var(--danger-color);
    }

    .metric-card--info .metric-card__icon {
      background: var(--info-color);
    }

    .metric-card__content {
      flex: 1;
    }

    .metric-card__title {
      font-size: 0.875rem;
      color: var(--text-secondary);
      margin-bottom: 0.25rem;
      font-weight: 500;
    }

    .metric-card__value {
      font-size: 2rem;
      font-weight: 700;
      color: var(--text-primary);
      line-height: 1;
      margin-bottom: 0.25rem;
    }

    .metric-card__subtitle {
      font-size: 0.75rem;
      color: var(--text-muted);
    }

    @media (max-width: 640px) {
      .metric-card {
        padding: 1rem;
      }

      .metric-card__icon {
        width: 50px;
        height: 50px;
        font-size: 1.25rem;
      }

      .metric-card__value {
        font-size: 1.5rem;
      }
    }
  `]
})
export class MetricCardComponent {
  @Input() title: string = '';
  @Input() value: number | string = 0;
  @Input() subtitle?: string;
  @Input() icon: string = 'fas fa-chart-line';
  @Input() color: 'primary' | 'success' | 'warning' | 'danger' | 'info' = 'primary';

  formatValue(value: number | string): string {
    if (typeof value === 'number') {
      return new Intl.NumberFormat().format(value);
    }
    return value;
  }
}