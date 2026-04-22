import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ApiService, InventoryItem } from '../../services/api.service';

@Component({
  selector: 'app-inventory',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div class="inventory-page">
      <div class="page-header">
        <h1>Critical Inventory Management</h1>
        <p>Monitor inventory levels and supply risks across all clinical sites</p>
      </div>

      <div class="card">
        <div class="card-header">
          <h3 class="card-title">Critical Inventory Items</h3>
          <button class="btn btn-secondary" (click)="loadInventory()">
            <i class="fas fa-sync-alt"></i>
            Refresh
          </button>
        </div>
        <div class="card-body">
          <div *ngIf="loading" class="loading-container">
            <div class="loading"></div>
            <p>Loading inventory data...</p>
          </div>

          <div *ngIf="!loading && inventory.length === 0" class="empty-state">
            <i class="fas fa-boxes"></i>
            <p>No critical inventory items found</p>
          </div>

          <div *ngIf="!loading && inventory.length > 0" class="inventory-grid">
            <div *ngFor="let item of inventory" class="inventory-card">
              <div class="card-header">
                <div class="product-info">
                  <h4>{{ item.productName }}</h4>
                  <p class="product-code">{{ item.productCode }}</p>
                </div>
                <span 
                  class="badge risk-badge"
                  [class.badge-danger]="item.supplyRisk === 'Critical'"
                  [class.badge-warning]="item.supplyRisk === 'High'"
                  [class.badge-info]="item.supplyRisk === 'Medium'"
                  [class.badge-success]="item.supplyRisk === 'Low'"
                >
                  {{ item.supplyRisk }} Risk
                </span>
              </div>

              <div class="inventory-details">
                <div class="quantity-section">
                  <div class="quantity-display">
                    <span class="quantity-value">{{ item.quantity }}</span>
                    <span class="quantity-unit">units</span>
                  </div>
                  <div class="quantity-status">
                    <i 
                      class="fas"
                      [class.fa-exclamation-triangle]="item.supplyRisk === 'Critical'"
                      [class.fa-exclamation-circle]="item.supplyRisk === 'High'"
                      [class.fa-info-circle]="item.supplyRisk === 'Medium'"
                      [class.fa-check-circle]="item.supplyRisk === 'Low'"
                    ></i>
                    <span>{{ getQuantityStatus(item.supplyRisk) }}</span>
                  </div>
                </div>

                <div class="detail-grid">
                  <div class="detail-item">
                    <span class="label">Expiry Date:</span>
                    <span class="value" [class.text-warning]="isExpiringSoon(item.expiryDate)">
                      {{ formatDate(item.expiryDate) }}
                    </span>
                  </div>
                  <div class="detail-item">
                    <span class="label">Status:</span>
                    <span 
                      class="badge badge-sm"
                      [class.badge-success]="item.status === 'Available'"
                      [class.badge-warning]="item.status === 'Reserved'"
                      [class.badge-info]="item.status === 'InTransit'"
                    >
                      {{ item.status }}
                    </span>
                  </div>
                  <div class="detail-item">
                    <span class="label">Location:</span>
                    <span class="value">{{ item.currentLocation }}</span>
                  </div>
                </div>

                <div class="environmental-section">
                  <h5>Environmental Conditions</h5>
                  <div class="env-metrics">
                    <div class="env-metric">
                      <i class="fas fa-thermometer-half"></i>
                      <div class="metric-info">
                        <span class="metric-value">{{ item.temperature }}°C</span>
                        <span class="metric-label">Temperature</span>
                      </div>
                    </div>
                    <div class="env-metric">
                      <i class="fas fa-tint"></i>
                      <div class="metric-info">
                        <span class="metric-value">{{ item.humidity }}%</span>
                        <span class="metric-label">Humidity</span>
                      </div>
                    </div>
                  </div>
                </div>

                <div class="site-info">
                  <div class="site-detail">
                    <span class="label">Clinical Site:</span>
                    <span class="value">{{ item.clinicalSite.siteName }} ({{ item.clinicalSite.siteNumber }})</span>
                  </div>
                  <div class="site-detail">
                    <span class="label">Trial:</span>
                    <span class="value">{{ item.clinicalTrial.trialNumber }} - {{ item.clinicalTrial.studyName }}</span>
                  </div>
                </div>
              </div>

              <div class="card-actions">
                <button class="btn btn-primary btn-sm">
                  <i class="fas fa-plus"></i>
                  Request Resupply
                </button>
                <button class="btn btn-secondary btn-sm">
                  <i class="fas fa-eye"></i>
                  View History
                </button>
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>
  `,
  styles: [`
    .inventory-page {
      max-width: 1400px;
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
      color: var(--text-muted);
      margin-bottom: 1rem;
    }

    .inventory-grid {
      display: grid;
      grid-template-columns: repeat(auto-fill, minmax(450px, 1fr));
      gap: 1.5rem;
    }

    .inventory-card {
      background: var(--bg-primary);
      border: 1px solid var(--border-color);
      border-radius: 12px;
      overflow: hidden;
      transition: box-shadow 0.2s ease;
    }

    .inventory-card:hover {
      box-shadow: var(--shadow-md);
    }

    .inventory-card .card-header {
      display: flex;
      justify-content: space-between;
      align-items: flex-start;
      padding: 1.5rem;
      background: var(--bg-secondary);
      border-bottom: 1px solid var(--border-color);
    }

    .product-info h4 {
      font-size: 1.125rem;
      font-weight: 600;
      color: var(--text-primary);
      margin-bottom: 0.25rem;
    }

    .product-code {
      font-size: 0.875rem;
      color: var(--text-muted);
      margin: 0;
      font-family: monospace;
    }

    .risk-badge {
      font-size: 0.75rem;
      font-weight: 600;
    }

    .inventory-details {
      padding: 1.5rem;
    }

    .quantity-section {
      display: flex;
      justify-content: space-between;
      align-items: center;
      padding: 1rem;
      background: var(--bg-secondary);
      border-radius: 8px;
      margin-bottom: 1.5rem;
    }

    .quantity-display {
      display: flex;
      align-items: baseline;
      gap: 0.5rem;
    }

    .quantity-value {
      font-size: 2rem;
      font-weight: 700;
      color: var(--text-primary);
    }

    .quantity-unit {
      font-size: 0.875rem;
      color: var(--text-secondary);
    }

    .quantity-status {
      display: flex;
      align-items: center;
      gap: 0.5rem;
      font-size: 0.875rem;
      font-weight: 500;
    }

    .quantity-status i {
      font-size: 1rem;
    }

    .detail-grid {
      display: grid;
      gap: 0.75rem;
      margin-bottom: 1.5rem;
    }

    .detail-item {
      display: flex;
      justify-content: space-between;
      align-items: center;
      font-size: 0.875rem;
    }

    .detail-item .label {
      color: var(--text-secondary);
      font-weight: 500;
    }

    .detail-item .value {
      color: var(--text-primary);
      text-align: right;
    }

    .badge-sm {
      font-size: 0.75rem;
      padding: 0.125rem 0.5rem;
    }

    .environmental-section {
      margin-bottom: 1.5rem;
    }

    .environmental-section h5 {
      font-size: 0.875rem;
      font-weight: 600;
      color: var(--text-secondary);
      margin-bottom: 0.75rem;
      text-transform: uppercase;
      letter-spacing: 0.025em;
    }

    .env-metrics {
      display: flex;
      gap: 1.5rem;
    }

    .env-metric {
      display: flex;
      align-items: center;
      gap: 0.75rem;
    }

    .env-metric i {
      font-size: 1.25rem;
      color: var(--primary-color);
    }

    .metric-info {
      display: flex;
      flex-direction: column;
    }

    .metric-value {
      font-size: 1rem;
      font-weight: 600;
      color: var(--text-primary);
    }

    .metric-label {
      font-size: 0.75rem;
      color: var(--text-secondary);
    }

    .site-info {
      padding-top: 1rem;
      border-top: 1px solid var(--border-color);
    }

    .site-detail {
      display: flex;
      justify-content: space-between;
      margin-bottom: 0.5rem;
      font-size: 0.875rem;
    }

    .site-detail .label {
      color: var(--text-secondary);
      font-weight: 500;
    }

    .site-detail .value {
      color: var(--text-primary);
      text-align: right;
      flex: 1;
      margin-left: 1rem;
    }

    .card-actions {
      display: flex;
      gap: 0.5rem;
      padding: 1rem 1.5rem;
      background: var(--bg-secondary);
      border-top: 1px solid var(--border-color);
    }

    .btn-sm {
      padding: 0.5rem 0.75rem;
      font-size: 0.75rem;
    }

    .text-warning {
      color: var(--warning-color) !important;
    }

    @media (max-width: 768px) {
      .inventory-grid {
        grid-template-columns: 1fr;
      }

      .quantity-section {
        flex-direction: column;
        align-items: flex-start;
        gap: 0.75rem;
      }

      .env-metrics {
        flex-direction: column;
        gap: 1rem;
      }

      .card-actions {
        flex-direction: column;
      }
    }
  `]
})
export class InventoryComponent implements OnInit {
  inventory: InventoryItem[] = [];
  loading = true;

  constructor(private apiService: ApiService) {}

  ngOnInit() {
    this.loadInventory();
  }

  loadInventory() {
    this.loading = true;
    this.apiService.getCriticalInventory().subscribe({
      next: (data) => {
        this.inventory = data;
        this.loading = false;
      },
      error: (err) => {
        console.error('Error loading inventory:', err);
        this.loading = false;
      }
    });
  }

  formatDate(dateString: string): string {
    return new Date(dateString).toLocaleDateString();
  }

  isExpiringSoon(expiryDate: string): boolean {
    const expiry = new Date(expiryDate);
    const now = new Date();
    const daysUntilExpiry = (expiry.getTime() - now.getTime()) / (1000 * 60 * 60 * 24);
    return daysUntilExpiry <= 90; // Expiring within 90 days
  }

  getQuantityStatus(riskLevel: string): string {
    switch (riskLevel) {
      case 'Critical': return 'Immediate Action Required';
      case 'High': return 'Low Stock Alert';
      case 'Medium': return 'Monitor Closely';
      case 'Low': return 'Stock Level Normal';
      default: return 'Unknown Status';
    }
  }
}