import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ApiService, Alert } from '../../services/api.service';

@Component({
  selector: 'app-alerts',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div class="alerts-page">
      <div class="page-header">
        <h1>Supply Chain Alerts</h1>
        <p>Monitor critical events and take immediate action</p>
      </div>

      <div class="alerts-summary">
        <div class="summary-card critical">
          <div class="summary-icon">
            <i class="fas fa-exclamation-triangle"></i>
          </div>
          <div class="summary-content">
            <div class="summary-value">{{ getCriticalCount() }}</div>
            <div class="summary-label">Critical Alerts</div>
          </div>
        </div>

        <div class="summary-card warning">
          <div class="summary-icon">
            <i class="fas fa-exclamation-circle"></i>
          </div>
          <div class="summary-content">
            <div class="summary-value">{{ getHighCount() }}</div>
            <div class="summary-label">High Priority</div>
          </div>
        </div>

        <div class="summary-card info">
          <div class="summary-icon">
            <i class="fas fa-info-circle"></i>
          </div>
          <div class="summary-content">
            <div class="summary-value">{{ getMediumCount() }}</div>
            <div class="summary-label">Medium Priority</div>
          </div>
        </div>
      </div>

      <div class="card">
        <div class="card-header">
          <h3 class="card-title">Active Alerts</h3>
          <div class="header-actions">
            <button class="btn btn-secondary" (click)="loadAlerts()">
              <i class="fas fa-sync-alt"></i>
              Refresh
            </button>
            <button class="btn btn-primary">
              <i class="fas fa-cog"></i>
              Configure Alerts
            </button>
          </div>
        </div>
        <div class="card-body">
          <div *ngIf="loading" class="loading-container">
            <div class="loading"></div>
            <p>Loading alerts...</p>
          </div>

          <div *ngIf="!loading && alerts.length === 0" class="empty-state">
            <i class="fas fa-check-circle"></i>
            <p>No active alerts</p>
            <span class="empty-subtitle">All systems are operating normally</span>
          </div>

          <div *ngIf="!loading && alerts.length > 0" class="alerts-list">
            <div *ngFor="let alert of alerts" class="alert-item" [class]="'alert-item--' + getSeverityClass(alert.severity)">
              <div class="alert-icon">
                <i [class]="getAlertIcon(alert.alertType)"></i>
              </div>
              
              <div class="alert-content">
                <div class="alert-header">
                  <div class="alert-title">{{ alert.alertType }}</div>
                  <div class="alert-meta">
                    <span 
                      class="badge severity-badge"
                      [class]="'badge-' + getSeverityClass(alert.severity)"
                    >
                      {{ alert.severity }}
                    </span>
                    <span class="alert-time">{{ getTimeAgo(alert.createdDate) }}</span>
                  </div>
                </div>
                
                <div class="alert-description">{{ alert.description }}</div>
                
                <div class="alert-details">
                  <div class="alert-entity">
                    <i class="fas fa-tag"></i>
                    <span>{{ alert.affectedEntity }}</span>
                  </div>
                </div>
                
                <div class="alert-recommendation">
                  <strong>Recommended Action:</strong> {{ alert.recommendedAction }}
                </div>
              </div>
              
              <div class="alert-actions">
                <button class="btn btn-sm btn-primary" (click)="acknowledgeAlert(alert)">
                  <i class="fas fa-check"></i>
                  Acknowledge
                </button>
                <button class="btn btn-sm btn-secondary" (click)="viewDetails(alert)">
                  <i class="fas fa-eye"></i>
                  Details
                </button>
              </div>
            </div>
          </div>
        </div>
      </div>

      <!-- Alert Details Modal -->
      <div *ngIf="selectedAlert" class="modal-overlay" (click)="closeDetails()">
        <div class="modal-content" (click)="$event.stopPropagation()">
          <div class="modal-header">
            <h3>Alert Details</h3>
            <button class="modal-close" (click)="closeDetails()">
              <i class="fas fa-times"></i>
            </button>
          </div>
          <div class="modal-body">
            <div class="alert-detail-grid">
              <div class="detail-section">
                <h4>Alert Information</h4>
                <div class="detail-list">
                  <div class="detail-row">
                    <span class="label">Alert ID:</span>
                    <span class="value">#{{ selectedAlert.id }}</span>
                  </div>
                  <div class="detail-row">
                    <span class="label">Type:</span>
                    <span class="value">{{ selectedAlert.alertType }}</span>
                  </div>
                  <div class="detail-row">
                    <span class="label">Severity:</span>
                    <span 
                      class="badge"
                      [class]="'badge-' + getSeverityClass(selectedAlert.severity)"
                    >
                      {{ selectedAlert.severity }}
                    </span>
                  </div>
                  <div class="detail-row">
                    <span class="label">Created:</span>
                    <span class="value">{{ formatDateTime(selectedAlert.createdDate) }}</span>
                  </div>
                  <div class="detail-row">
                    <span class="label">Status:</span>
                    <span 
                      class="badge"
                      [class.badge-success]="selectedAlert.isResolved"
                      [class.badge-warning]="!selectedAlert.isResolved"
                    >
                      {{ selectedAlert.isResolved ? 'Resolved' : 'Active' }}
                    </span>
                  </div>
                </div>
              </div>

              <div class="detail-section">
                <h4>Affected Entity</h4>
                <div class="entity-info">
                  <i class="fas fa-tag"></i>
                  <span>{{ selectedAlert.affectedEntity }}</span>
                </div>
              </div>
            </div>

            <div class="description-section">
              <h4>Description</h4>
              <p>{{ selectedAlert.description }}</p>
            </div>

            <div class="recommendation-section">
              <h4>Recommended Action</h4>
              <div class="recommendation-box">
                <i class="fas fa-lightbulb"></i>
                <p>{{ selectedAlert.recommendedAction }}</p>
              </div>
            </div>
          </div>
          <div class="modal-footer">
            <button class="btn btn-secondary" (click)="closeDetails()">Close</button>
            <button class="btn btn-primary" (click)="acknowledgeAlert(selectedAlert)">
              <i class="fas fa-check"></i>
              Acknowledge Alert
            </button>
          </div>
        </div>
      </div>
    </div>
  `,
  styles: [`
    .alerts-page {
      max-width: 1200px;
      margin: 0 auto;
    }

    .page-header {
      margin-bottom: 2rem;
    }

    .page-header h1 {
      font-size: 2rem;
      font-weight: 700;
      color: var(--text-primary);
      margin-bottom: 0.5rem;
    }

    .page-header p {
      color: var(--text-secondary);
      margin: 0;
    }

    .alerts-summary {
      display: grid;
      grid-template-columns: repeat(auto-fit, minmax(200px, 1fr));
      gap: 1rem;
      margin-bottom: 2rem;
    }

    .summary-card {
      background: var(--bg-primary);
      border-radius: 12px;
      padding: 1.5rem;
      display: flex;
      align-items: center;
      gap: 1rem;
      box-shadow: var(--shadow-sm);
      border: 1px solid var(--border-color);
    }

    .summary-card.critical {
      border-left: 4px solid var(--danger-color);
    }

    .summary-card.warning {
      border-left: 4px solid var(--warning-color);
    }

    .summary-card.info {
      border-left: 4px solid var(--info-color);
    }

    .summary-icon {
      width: 50px;
      height: 50px;
      border-radius: 10px;
      display: flex;
      align-items: center;
      justify-content: center;
      font-size: 1.5rem;
      color: white;
    }

    .summary-card.critical .summary-icon {
      background: var(--danger-color);
    }

    .summary-card.warning .summary-icon {
      background: var(--warning-color);
    }

    .summary-card.info .summary-icon {
      background: var(--info-color);
    }

    .summary-value {
      font-size: 2rem;
      font-weight: 700;
      color: var(--text-primary);
    }

    .summary-label {
      font-size: 0.875rem;
      color: var(--text-secondary);
    }

    .header-actions {
      display: flex;
      gap: 0.5rem;
    }

    .loading-container,
    .empty-state {
      display: flex;
      flex-direction: column;
      align-items: center;
      justify-content: center;
      padding: 3rem;
      text-align: center;
    }

    .empty-state i {
      font-size: 3rem;
      color: var(--success-color);
      margin-bottom: 1rem;
    }

    .empty-subtitle {
      font-size: 0.875rem;
      color: var(--text-muted);
      margin-top: 0.5rem;
    }

    .alerts-list {
      display: flex;
      flex-direction: column;
      gap: 1rem;
    }

    .alert-item {
      background: var(--bg-primary);
      border: 1px solid var(--border-color);
      border-radius: 12px;
      padding: 1.5rem;
      display: flex;
      gap: 1rem;
      transition: box-shadow 0.2s ease;
    }

    .alert-item:hover {
      box-shadow: var(--shadow-md);
    }

    .alert-item--critical {
      border-left: 4px solid var(--danger-color);
      background: rgba(239, 68, 68, 0.02);
    }

    .alert-item--high {
      border-left: 4px solid var(--warning-color);
      background: rgba(245, 158, 11, 0.02);
    }

    .alert-item--medium {
      border-left: 4px solid var(--info-color);
      background: rgba(6, 182, 212, 0.02);
    }

    .alert-icon {
      width: 40px;
      height: 40px;
      border-radius: 8px;
      display: flex;
      align-items: center;
      justify-content: center;
      font-size: 1.25rem;
      color: white;
      flex-shrink: 0;
    }

    .alert-item--critical .alert-icon {
      background: var(--danger-color);
    }

    .alert-item--high .alert-icon {
      background: var(--warning-color);
    }

    .alert-item--medium .alert-icon {
      background: var(--info-color);
    }

    .alert-content {
      flex: 1;
    }

    .alert-header {
      display: flex;
      justify-content: space-between;
      align-items: flex-start;
      margin-bottom: 0.5rem;
    }

    .alert-title {
      font-size: 1.125rem;
      font-weight: 600;
      color: var(--text-primary);
    }

    .alert-meta {
      display: flex;
      align-items: center;
      gap: 0.75rem;
    }

    .severity-badge {
      font-size: 0.75rem;
    }

    .alert-time {
      font-size: 0.875rem;
      color: var(--text-muted);
    }

    .alert-description {
      color: var(--text-secondary);
      margin-bottom: 0.75rem;
      line-height: 1.5;
    }

    .alert-details {
      margin-bottom: 0.75rem;
    }

    .alert-entity {
      display: flex;
      align-items: center;
      gap: 0.5rem;
      font-size: 0.875rem;
      color: var(--text-secondary);
    }

    .alert-recommendation {
      font-size: 0.875rem;
      color: var(--text-primary);
      background: var(--bg-secondary);
      padding: 0.75rem;
      border-radius: 8px;
      border-left: 3px solid var(--primary-color);
    }

    .alert-actions {
      display: flex;
      flex-direction: column;
      gap: 0.5rem;
      flex-shrink: 0;
    }

    .btn-sm {
      padding: 0.5rem 0.75rem;
      font-size: 0.75rem;
      white-space: nowrap;
    }

    /* Modal Styles */
    .modal-overlay {
      position: fixed;
      top: 0;
      left: 0;
      right: 0;
      bottom: 0;
      background: rgba(0, 0, 0, 0.5);
      display: flex;
      align-items: center;
      justify-content: center;
      z-index: 1000;
      padding: 1rem;
    }

    .modal-content {
      background: var(--bg-primary);
      border-radius: 12px;
      max-width: 600px;
      width: 100%;
      max-height: 90vh;
      overflow-y: auto;
    }

    .modal-header {
      display: flex;
      justify-content: space-between;
      align-items: center;
      padding: 1.5rem;
      border-bottom: 1px solid var(--border-color);
    }

    .modal-header h3 {
      margin: 0;
      font-size: 1.25rem;
      font-weight: 600;
    }

    .modal-close {
      background: none;
      border: none;
      font-size: 1.25rem;
      color: var(--text-muted);
      cursor: pointer;
      padding: 0.5rem;
    }

    .modal-body {
      padding: 1.5rem;
    }

    .modal-footer {
      display: flex;
      justify-content: flex-end;
      gap: 0.75rem;
      padding: 1.5rem;
      border-top: 1px solid var(--border-color);
    }

    .alert-detail-grid {
      display: grid;
      grid-template-columns: repeat(auto-fit, minmax(250px, 1fr));
      gap: 1.5rem;
      margin-bottom: 1.5rem;
    }

    .detail-section h4 {
      font-size: 1rem;
      font-weight: 600;
      margin-bottom: 1rem;
      color: var(--text-primary);
    }

    .detail-list {
      display: flex;
      flex-direction: column;
      gap: 0.75rem;
    }

    .detail-row {
      display: flex;
      justify-content: space-between;
      align-items: center;
    }

    .detail-row .label {
      font-weight: 500;
      color: var(--text-secondary);
    }

    .entity-info {
      display: flex;
      align-items: center;
      gap: 0.5rem;
      padding: 0.75rem;
      background: var(--bg-secondary);
      border-radius: 8px;
    }

    .description-section,
    .recommendation-section {
      margin-bottom: 1.5rem;
    }

    .description-section h4,
    .recommendation-section h4 {
      font-size: 1rem;
      font-weight: 600;
      margin-bottom: 0.75rem;
      color: var(--text-primary);
    }

    .recommendation-box {
      display: flex;
      align-items: flex-start;
      gap: 0.75rem;
      padding: 1rem;
      background: var(--bg-secondary);
      border-radius: 8px;
      border-left: 3px solid var(--primary-color);
    }

    .recommendation-box i {
      color: var(--primary-color);
      margin-top: 0.125rem;
    }

    .recommendation-box p {
      margin: 0;
      color: var(--text-primary);
    }

    @media (max-width: 768px) {
      .alert-item {
        flex-direction: column;
      }

      .alert-header {
        flex-direction: column;
        align-items: flex-start;
        gap: 0.5rem;
      }

      .alert-meta {
        flex-direction: column;
        align-items: flex-start;
        gap: 0.25rem;
      }

      .alert-actions {
        flex-direction: row;
      }

      .alert-detail-grid {
        grid-template-columns: 1fr;
      }
    }
  `]
})
export class AlertsComponent implements OnInit {
  alerts: Alert[] = [];
  selectedAlert: Alert | null = null;
  loading = true;

  constructor(private apiService: ApiService) {}

  ngOnInit() {
    this.loadAlerts();
  }

  loadAlerts() {
    this.loading = true;
    this.apiService.getAlerts().subscribe({
      next: (data) => {
        this.alerts = data;
        this.loading = false;
      },
      error: (err) => {
        console.error('Error loading alerts:', err);
        this.loading = false;
      }
    });
  }

  getCriticalCount(): number {
    return this.alerts.filter(a => a.severity === 'Critical').length;
  }

  getHighCount(): number {
    return this.alerts.filter(a => a.severity === 'High').length;
  }

  getMediumCount(): number {
    return this.alerts.filter(a => a.severity === 'Medium').length;
  }

  getSeverityClass(severity: string): string {
    switch (severity.toLowerCase()) {
      case 'critical': return 'danger';
      case 'high': return 'warning';
      case 'medium': return 'info';
      case 'low': return 'success';
      default: return 'secondary';
    }
  }

  getAlertIcon(alertType: string): string {
    switch (alertType) {
      case 'Critical Inventory': return 'fas fa-boxes';
      case 'Temperature Excursion': return 'fas fa-thermometer-full';
      case 'Shipment Delay': return 'fas fa-shipping-fast';
      case 'Quality Issue': return 'fas fa-shield-alt';
      default: return 'fas fa-exclamation-triangle';
    }
  }

  getTimeAgo(dateString: string): string {
    const date = new Date(dateString);
    const now = new Date();
    const diffInMinutes = Math.floor((now.getTime() - date.getTime()) / (1000 * 60));

    if (diffInMinutes < 60) {
      return `${diffInMinutes}m ago`;
    } else if (diffInMinutes < 1440) {
      return `${Math.floor(diffInMinutes / 60)}h ago`;
    } else {
      return `${Math.floor(diffInMinutes / 1440)}d ago`;
    }
  }

  formatDateTime(dateString: string): string {
    return new Date(dateString).toLocaleString();
  }

  acknowledgeAlert(alert: Alert) {
    // In a real application, this would make an API call
    console.log('Acknowledging alert:', alert.id);
    alert.isResolved = true;
    this.selectedAlert = null;
  }

  viewDetails(alert: Alert) {
    this.selectedAlert = alert;
  }

  closeDetails() {
    this.selectedAlert = null;
  }
}