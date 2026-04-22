import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ApiService, DashboardData } from '../../services/api.service';
import { MetricCardComponent } from '../../components/metric-card/metric-card.component';
import { ChartComponent } from '../../components/chart/chart.component';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [CommonModule, MetricCardComponent, ChartComponent],
  template: `
    <div class="dashboard">
      <div class="dashboard-header">
        <h1>Supply Chain Control Tower</h1>
        <p class="dashboard-subtitle">Real-time visibility across global pharmaceutical operations</p>
      </div>

      <div *ngIf="loading" class="loading-container">
        <div class="loading"></div>
        <p>Loading dashboard data...</p>
      </div>

      <div *ngIf="!loading && dashboardData" class="dashboard-content">
        <!-- Key Metrics -->
        <div class="metrics-grid">
          <app-metric-card
            title="Active Trials"
            [value]="dashboardData.totalActiveTrials"
            icon="fas fa-flask"
            color="primary"
          ></app-metric-card>

          <app-metric-card
            title="Active Sites"
            [value]="dashboardData.totalActiveSites"
            icon="fas fa-hospital"
            color="info"
          ></app-metric-card>

          <app-metric-card
            title="Shipments in Transit"
            [value]="dashboardData.totalShipmentsInTransit"
            icon="fas fa-shipping-fast"
            color="warning"
          ></app-metric-card>

          <app-metric-card
            title="Critical Alerts"
            [value]="dashboardData.criticalInventoryAlerts"
            icon="fas fa-exclamation-triangle"
            color="danger"
          ></app-metric-card>
        </div>

        <!-- Performance Metrics -->
        <div class="performance-grid">
          <div class="card">
            <div class="card-header">
              <h3 class="card-title">Performance Overview</h3>
            </div>
            <div class="card-body">
              <div class="performance-metrics">
                <div class="metric">
                  <div class="metric-label">Global Inventory Value</div>
                  <div class="metric-value">{{ formatCurrency(dashboardData.globalInventoryValue) }}</div>
                </div>
                <div class="metric">
                  <div class="metric-label">Average Delivery Time</div>
                  <div class="metric-value">{{ dashboardData.averageDeliveryTime }} days</div>
                </div>
                <div class="metric">
                  <div class="metric-label">On-Time Delivery Rate</div>
                  <div class="metric-value">{{ dashboardData.onTimeDeliveryRate }}%</div>
                </div>
              </div>
            </div>
          </div>
        </div>

        <!-- Charts Section -->
        <div class="charts-grid">
          <div class="card">
            <div class="card-header">
              <h3 class="card-title">Inventory by Region</h3>
            </div>
            <div class="card-body">
              <app-chart
                type="pie"
                [data]="getInventoryChartData()"
                [options]="chartOptions"
              ></app-chart>
            </div>
          </div>

          <div class="card">
            <div class="card-header">
              <h3 class="card-title">Shipment Status Distribution</h3>
            </div>
            <div class="card-body">
              <app-chart
                type="bar"
                [data]="getShipmentChartData()"
                [options]="chartOptions"
              ></app-chart>
            </div>
          </div>
        </div>

        <!-- Regional Inventory Table -->
        <div class="card">
          <div class="card-header">
            <h3 class="card-title">Regional Inventory Summary</h3>
          </div>
          <div class="card-body">
            <div class="table-container">
              <table class="data-table">
                <thead>
                  <tr>
                    <th>Region</th>
                    <th>Total Items</th>
                    <th>Total Value</th>
                    <th>Critical Items</th>
                    <th>Status</th>
                  </tr>
                </thead>
                <tbody>
                  <tr *ngFor="let region of dashboardData.inventoryByRegion">
                    <td class="font-medium">{{ region.region }}</td>
                    <td>{{ region.totalItems | number }}</td>
                    <td>{{ formatCurrency(region.totalValue) }}</td>
                    <td>
                      <span 
                        class="badge"
                        [class.badge-danger]="region.criticalItems > 0"
                        [class.badge-success]="region.criticalItems === 0"
                      >
                        {{ region.criticalItems }}
                      </span>
                    </td>
                    <td>
                      <span 
                        class="badge"
                        [class.badge-success]="region.criticalItems === 0"
                        [class.badge-warning]="region.criticalItems > 0 && region.criticalItems <= 2"
                        [class.badge-danger]="region.criticalItems > 2"
                      >
                        {{ getRegionStatus(region.criticalItems) }}
                      </span>
                    </td>
                  </tr>
                </tbody>
              </table>
            </div>
          </div>
        </div>
      </div>

      <div *ngIf="error" class="error-container">
        <i class="fas fa-exclamation-circle"></i>
        <p>{{ error }}</p>
        <button class="btn btn-primary" (click)="loadDashboardData()">
          <i class="fas fa-redo"></i>
          Retry
        </button>
      </div>
    </div>
  `,
  styles: [`
    .dashboard {
      max-width: 1400px;
      margin: 0 auto;
    }

    .dashboard-header {
      margin-bottom: 2rem;
    }

    .dashboard-header h1 {
      font-size: 2.5rem;
      font-weight: 700;
      color: var(--text-primary);
      margin-bottom: 0.5rem;
    }

    .dashboard-subtitle {
      font-size: 1.125rem;
      color: var(--text-secondary);
      margin: 0;
    }

    .loading-container,
    .error-container {
      display: flex;
      flex-direction: column;
      align-items: center;
      justify-content: center;
      padding: 4rem 2rem;
      text-align: center;
    }

    .error-container i {
      font-size: 3rem;
      color: var(--danger-color);
      margin-bottom: 1rem;
    }

    .dashboard-content {
      display: flex;
      flex-direction: column;
      gap: 2rem;
    }

    .metrics-grid {
      display: grid;
      grid-template-columns: repeat(auto-fit, minmax(250px, 1fr));
      gap: 1.5rem;
    }

    .performance-grid {
      display: grid;
      grid-template-columns: 1fr;
      gap: 1.5rem;
    }

    .performance-metrics {
      display: grid;
      grid-template-columns: repeat(auto-fit, minmax(200px, 1fr));
      gap: 2rem;
    }

    .metric {
      text-align: center;
    }

    .metric-label {
      font-size: 0.875rem;
      color: var(--text-secondary);
      margin-bottom: 0.5rem;
    }

    .metric-value {
      font-size: 2rem;
      font-weight: 700;
      color: var(--text-primary);
    }

    .charts-grid {
      display: grid;
      grid-template-columns: repeat(auto-fit, minmax(400px, 1fr));
      gap: 1.5rem;
    }

    .table-container {
      overflow-x: auto;
    }

    .data-table {
      width: 100%;
      border-collapse: collapse;
      font-size: 0.875rem;
    }

    .data-table th,
    .data-table td {
      padding: 0.75rem;
      text-align: left;
      border-bottom: 1px solid var(--border-color);
    }

    .data-table th {
      font-weight: 600;
      color: var(--text-secondary);
      background: var(--bg-secondary);
    }

    .data-table tbody tr:hover {
      background: var(--bg-secondary);
    }

    @media (max-width: 768px) {
      .dashboard-header h1 {
        font-size: 2rem;
      }

      .charts-grid {
        grid-template-columns: 1fr;
      }

      .performance-metrics {
        grid-template-columns: 1fr;
        gap: 1rem;
      }
    }
  `]
})
export class DashboardComponent implements OnInit {
  dashboardData: DashboardData | null = null;
  loading = true;
  error: string | null = null;

  chartOptions = {
    responsive: true,
    maintainAspectRatio: false,
    plugins: {
      legend: {
        position: 'bottom' as const
      }
    }
  };

  constructor(private apiService: ApiService) { }

  ngOnInit() {
    this.loadDashboardData();
  }

  loadDashboardData() {
    this.loading = true;
    this.error = null;

    this.apiService.getDashboardData().subscribe({
      next: (data: DashboardData) => {
        this.dashboardData = data;
        this.loading = false;
      },
      error: (err: any) => {
        this.error = 'Failed to load dashboard data. Please try again.';
        this.loading = false;
        console.error('Dashboard error:', err);
      }
    });
  }

  formatCurrency(value: number): string {
    return new Intl.NumberFormat('en-US', {
      style: 'currency',
      currency: 'USD',
      minimumFractionDigits: 0,
      maximumFractionDigits: 0
    }).format(value);
  }

  getRegionStatus(criticalItems: number): string {
    if (criticalItems === 0) return 'Optimal';
    if (criticalItems <= 2) return 'Attention';
    return 'Critical';
  }

  getInventoryChartData() {
    if (!this.dashboardData) return null;

    return {
      labels: this.dashboardData.inventoryByRegion.map(r => r.region),
      datasets: [{
        data: this.dashboardData.inventoryByRegion.map(r => r.totalItems),
        backgroundColor: [
          '#3b82f6',
          '#10b981',
          '#f59e0b',
          '#ef4444',
          '#8b5cf6'
        ]
      }]
    };
  }

  getShipmentChartData() {
    if (!this.dashboardData) return null;

    return {
      labels: this.dashboardData.shipmentStatusSummary.map(s => s.status),
      datasets: [{
        label: 'Shipments',
        data: this.dashboardData.shipmentStatusSummary.map(s => s.count),
        backgroundColor: '#3b82f6'
      }]
    };
  }
}