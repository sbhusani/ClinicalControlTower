import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ApiService, PerformanceMetrics } from '../../services/api.service';
import { ChartComponent } from '../../components/chart/chart.component';

@Component({
  selector: 'app-analytics',
  standalone: true,
  imports: [CommonModule, ChartComponent],
  template: `
    <div class="analytics-page">
      <div class="page-header">
        <h1>Supply Chain Analytics</h1>
        <p>Performance insights and predictive analytics for optimized operations</p>
      </div>

      <div *ngIf="loading" class="loading-container">
        <div class="loading"></div>
        <p>Loading analytics data...</p>
      </div>

      <div *ngIf="!loading && metrics" class="analytics-content">
        <!-- KPI Overview -->
        <div class="kpi-section">
          <h2>Key Performance Indicators</h2>
          <div class="kpi-grid">
            <div class="kpi-card">
              <div class="kpi-header">
                <i class="fas fa-clock"></i>
                <span class="kpi-title">On-Time Delivery</span>
              </div>
              <div class="kpi-value">{{ metrics.onTimeDeliveryRate }}%</div>
              <div class="kpi-trend positive">
                <i class="fas fa-arrow-up"></i>
                <span>+2.3% vs last month</span>
              </div>
            </div>

            <div class="kpi-card">
              <div class="kpi-header">
                <i class="fas fa-shipping-fast"></i>
                <span class="kpi-title">Average Lead Time</span>
              </div>
              <div class="kpi-value">{{ metrics.averageLeadTime }} days</div>
              <div class="kpi-trend negative">
                <i class="fas fa-arrow-down"></i>
                <span>-0.5 days vs last month</span>
              </div>
            </div>

            <div class="kpi-card">
              <div class="kpi-header">
                <i class="fas fa-sync-alt"></i>
                <span class="kpi-title">Inventory Turnover</span>
              </div>
              <div class="kpi-value">{{ metrics.inventoryTurnover }}x</div>
              <div class="kpi-trend positive">
                <i class="fas fa-arrow-up"></i>
                <span>+0.8x vs last month</span>
              </div>
            </div>

            <div class="kpi-card">
              <div class="kpi-header">
                <i class="fas fa-percentage"></i>
                <span class="kpi-title">Fill Rate</span>
              </div>
              <div class="kpi-value">{{ metrics.fillRate }}%</div>
              <div class="kpi-trend positive">
                <i class="fas fa-arrow-up"></i>
                <span>+1.2% vs last month</span>
              </div>
            </div>
          </div>
        </div>

        <!-- Charts Section -->
        <div class="charts-section">
          <div class="charts-grid">
            <div class="card">
              <div class="card-header">
                <h3 class="card-title">Delivery Performance Trend</h3>
                <div class="chart-controls">
                  <select class="chart-select">
                    <option>Last 30 days</option>
                    <option>Last 90 days</option>
                    <option>Last 6 months</option>
                  </select>
                </div>
              </div>
              <div class="card-body">
                <app-chart
                  type="line"
                  [data]="getDeliveryTrendData()"
                  [options]="lineChartOptions"
                ></app-chart>
              </div>
            </div>

            <div class="card">
              <div class="card-header">
                <h3 class="card-title">Cost Analysis</h3>
              </div>
              <div class="card-body">
                <app-chart
                  type="doughnut"
                  [data]="getCostAnalysisData()"
                  [options]="doughnutChartOptions"
                ></app-chart>
              </div>
            </div>
          </div>

          <div class="card">
            <div class="card-header">
              <h3 class="card-title">Regional Performance Comparison</h3>
            </div>
            <div class="card-body">
              <app-chart
                type="bar"
                [data]="getRegionalPerformanceData()"
                [options]="barChartOptions"
              ></app-chart>
            </div>
          </div>
        </div>

        <!-- Detailed Metrics -->
        <div class="metrics-section">
          <div class="metrics-grid">
            <div class="card">
              <div class="card-header">
                <h3 class="card-title">Shipment Statistics</h3>
              </div>
              <div class="card-body">
                <div class="metric-row">
                  <span class="metric-label">Total Shipments</span>
                  <span class="metric-value">{{ metrics.totalShipments | number }}</span>
                </div>
                <div class="metric-row">
                  <span class="metric-label">Delayed Shipments</span>
                  <span class="metric-value text-warning">{{ metrics.delayedShipments | number }}</span>
                </div>
                <div class="metric-row">
                  <span class="metric-label">Average Cost per Shipment</span>
                  <span class="metric-value">{{ formatCurrency(metrics.costPerShipment) }}</span>
                </div>
                <div class="metric-row">
                  <span class="metric-label">Quality Incident Rate</span>
                  <span class="metric-value">{{ metrics.qualityIncidentRate }}%</span>
                </div>
              </div>
            </div>

            <div class="card">
              <div class="card-header">
                <h3 class="card-title">Predictive Insights</h3>
              </div>
              <div class="card-body">
                <div class="insight-item">
                  <div class="insight-icon success">
                    <i class="fas fa-chart-line"></i>
                  </div>
                  <div class="insight-content">
                    <div class="insight-title">Demand Forecast</div>
                    <div class="insight-description">15% increase expected next quarter</div>
                  </div>
                </div>

                <div class="insight-item">
                  <div class="insight-icon warning">
                    <i class="fas fa-exclamation-triangle"></i>
                  </div>
                  <div class="insight-content">
                    <div class="insight-title">Supply Risk Alert</div>
                    <div class="insight-description">Potential shortage in EU region</div>
                  </div>
                </div>

                <div class="insight-item">
                  <div class="insight-icon info">
                    <i class="fas fa-lightbulb"></i>
                  </div>
                  <div class="insight-content">
                    <div class="insight-title">Optimization Opportunity</div>
                    <div class="insight-description">Route consolidation could save 12%</div>
                  </div>
                </div>
              </div>
            </div>
          </div>
        </div>

        <!-- Recommendations -->
        <div class="card">
          <div class="card-header">
            <h3 class="card-title">AI-Powered Recommendations</h3>
          </div>
          <div class="card-body">
            <div class="recommendations-grid">
              <div class="recommendation-card high-impact">
                <div class="recommendation-header">
                  <div class="recommendation-priority">High Impact</div>
                  <div class="recommendation-savings">$125K potential savings</div>
                </div>
                <div class="recommendation-title">Optimize Manufacturing Schedule</div>
                <div class="recommendation-description">
                  Adjust production timing to reduce inventory holding costs while maintaining service levels.
                </div>
                <div class="recommendation-actions">
                  <button class="btn btn-primary btn-sm">Implement</button>
                  <button class="btn btn-secondary btn-sm">Learn More</button>
                </div>
              </div>

              <div class="recommendation-card medium-impact">
                <div class="recommendation-header">
                  <div class="recommendation-priority">Medium Impact</div>
                  <div class="recommendation-savings">$75K potential savings</div>
                </div>
                <div class="recommendation-title">Consolidate Shipments</div>
                <div class="recommendation-description">
                  Combine smaller shipments to the same region to reduce transportation costs.
                </div>
                <div class="recommendation-actions">
                  <button class="btn btn-primary btn-sm">Implement</button>
                  <button class="btn btn-secondary btn-sm">Learn More</button>
                </div>
              </div>

              <div class="recommendation-card low-impact">
                <div class="recommendation-header">
                  <div class="recommendation-priority">Low Impact</div>
                  <div class="recommendation-savings">$25K potential savings</div>
                </div>
                <div class="recommendation-title">Adjust Safety Stock Levels</div>
                <div class="recommendation-description">
                  Fine-tune safety stock parameters based on historical demand patterns.
                </div>
                <div class="recommendation-actions">
                  <button class="btn btn-primary btn-sm">Implement</button>
                  <button class="btn btn-secondary btn-sm">Learn More</button>
                </div>
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>
  `,
  styles: [`
    .analytics-page {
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

    .loading-container {
      display: flex;
      flex-direction: column;
      align-items: center;
      justify-content: center;
      padding: 4rem;
      text-align: center;
    }

    .analytics-content {
      display: flex;
      flex-direction: column;
      gap: 2rem;
    }

    /* KPI Section */
    .kpi-section h2 {
      font-size: 1.5rem;
      font-weight: 600;
      color: var(--text-primary);
      margin-bottom: 1.5rem;
    }

    .kpi-grid {
      display: grid;
      grid-template-columns: repeat(auto-fit, minmax(250px, 1fr));
      gap: 1.5rem;
    }

    .kpi-card {
      background: var(--bg-primary);
      border: 1px solid var(--border-color);
      border-radius: 12px;
      padding: 1.5rem;
      box-shadow: var(--shadow-sm);
    }

    .kpi-header {
      display: flex;
      align-items: center;
      gap: 0.75rem;
      margin-bottom: 1rem;
    }

    .kpi-header i {
      font-size: 1.25rem;
      color: var(--primary-color);
    }

    .kpi-title {
      font-size: 0.875rem;
      font-weight: 500;
      color: var(--text-secondary);
    }

    .kpi-value {
      font-size: 2.5rem;
      font-weight: 700;
      color: var(--text-primary);
      margin-bottom: 0.5rem;
    }

    .kpi-trend {
      display: flex;
      align-items: center;
      gap: 0.5rem;
      font-size: 0.875rem;
      font-weight: 500;
    }

    .kpi-trend.positive {
      color: var(--success-color);
    }

    .kpi-trend.negative {
      color: var(--danger-color);
    }

    /* Charts Section */
    .charts-grid {
      display: grid;
      grid-template-columns: repeat(auto-fit, minmax(400px, 1fr));
      gap: 1.5rem;
      margin-bottom: 1.5rem;
    }

    .chart-controls {
      display: flex;
      gap: 0.5rem;
    }

    .chart-select {
      padding: 0.5rem;
      border: 1px solid var(--border-color);
      border-radius: 6px;
      font-size: 0.875rem;
      background: var(--bg-primary);
    }

    /* Metrics Section */
    .metrics-grid {
      display: grid;
      grid-template-columns: repeat(auto-fit, minmax(300px, 1fr));
      gap: 1.5rem;
    }

    .metric-row {
      display: flex;
      justify-content: space-between;
      align-items: center;
      padding: 0.75rem 0;
      border-bottom: 1px solid var(--border-light);
    }

    .metric-row:last-child {
      border-bottom: none;
    }

    .metric-label {
      font-size: 0.875rem;
      color: var(--text-secondary);
    }

    .metric-value {
      font-weight: 600;
      color: var(--text-primary);
    }

    .text-warning {
      color: var(--warning-color) !important;
    }

    /* Insights */
    .insight-item {
      display: flex;
      align-items: flex-start;
      gap: 1rem;
      padding: 1rem 0;
      border-bottom: 1px solid var(--border-light);
    }

    .insight-item:last-child {
      border-bottom: none;
    }

    .insight-icon {
      width: 40px;
      height: 40px;
      border-radius: 8px;
      display: flex;
      align-items: center;
      justify-content: center;
      font-size: 1.125rem;
      color: white;
      flex-shrink: 0;
    }

    .insight-icon.success {
      background: var(--success-color);
    }

    .insight-icon.warning {
      background: var(--warning-color);
    }

    .insight-icon.info {
      background: var(--info-color);
    }

    .insight-title {
      font-weight: 600;
      color: var(--text-primary);
      margin-bottom: 0.25rem;
    }

    .insight-description {
      font-size: 0.875rem;
      color: var(--text-secondary);
    }

    /* Recommendations */
    .recommendations-grid {
      display: grid;
      grid-template-columns: repeat(auto-fit, minmax(350px, 1fr));
      gap: 1.5rem;
    }

    .recommendation-card {
      border: 1px solid var(--border-color);
      border-radius: 12px;
      padding: 1.5rem;
      background: var(--bg-primary);
    }

    .recommendation-card.high-impact {
      border-left: 4px solid var(--success-color);
    }

    .recommendation-card.medium-impact {
      border-left: 4px solid var(--warning-color);
    }

    .recommendation-card.low-impact {
      border-left: 4px solid var(--info-color);
    }

    .recommendation-header {
      display: flex;
      justify-content: space-between;
      align-items: center;
      margin-bottom: 1rem;
    }

    .recommendation-priority {
      font-size: 0.75rem;
      font-weight: 600;
      text-transform: uppercase;
      letter-spacing: 0.025em;
    }

    .high-impact .recommendation-priority {
      color: var(--success-color);
    }

    .medium-impact .recommendation-priority {
      color: var(--warning-color);
    }

    .low-impact .recommendation-priority {
      color: var(--info-color);
    }

    .recommendation-savings {
      font-size: 0.875rem;
      font-weight: 600;
      color: var(--text-primary);
    }

    .recommendation-title {
      font-size: 1.125rem;
      font-weight: 600;
      color: var(--text-primary);
      margin-bottom: 0.75rem;
    }

    .recommendation-description {
      font-size: 0.875rem;
      color: var(--text-secondary);
      line-height: 1.5;
      margin-bottom: 1.5rem;
    }

    .recommendation-actions {
      display: flex;
      gap: 0.5rem;
    }

    .btn-sm {
      padding: 0.5rem 0.75rem;
      font-size: 0.75rem;
    }

    @media (max-width: 768px) {
      .kpi-grid {
        grid-template-columns: repeat(auto-fit, minmax(200px, 1fr));
      }

      .charts-grid {
        grid-template-columns: 1fr;
      }

      .metrics-grid {
        grid-template-columns: 1fr;
      }

      .recommendations-grid {
        grid-template-columns: 1fr;
      }

      .recommendation-header {
        flex-direction: column;
        align-items: flex-start;
        gap: 0.5rem;
      }
    }
  `]
})
export class AnalyticsComponent implements OnInit {
  metrics: PerformanceMetrics | null = null;
  loading = true;

  lineChartOptions = {
    responsive: true,
    maintainAspectRatio: false,
    plugins: {
      legend: {
        position: 'bottom' as const
      }
    },
    scales: {
      y: {
        beginAtZero: true,
        max: 100
      }
    }
  };

  doughnutChartOptions = {
    responsive: true,
    maintainAspectRatio: false,
    plugins: {
      legend: {
        position: 'bottom' as const
      }
    }
  };

  barChartOptions = {
    responsive: true,
    maintainAspectRatio: false,
    plugins: {
      legend: {
        position: 'bottom' as const
      }
    },
    scales: {
      y: {
        beginAtZero: true,
        max: 100
      }
    }
  };

  constructor(private apiService: ApiService) {}

  ngOnInit() {
    this.loadMetrics();
  }

  loadMetrics() {
    this.loading = true;
    this.apiService.getPerformanceMetrics().subscribe({
      next: (data) => {
        this.metrics = data;
        this.loading = false;
      },
      error: (err) => {
        console.error('Error loading metrics:', err);
        this.loading = false;
      }
    });
  }

  formatCurrency(value: number): string {
    return new Intl.NumberFormat('en-US', {
      style: 'currency',
      currency: 'USD'
    }).format(value);
  }

  getDeliveryTrendData() {
    return {
      labels: ['Week 1', 'Week 2', 'Week 3', 'Week 4'],
      datasets: [{
        label: 'On-Time Delivery %',
        data: [92, 94, 91, 96],
        borderColor: '#3b82f6',
        backgroundColor: 'rgba(59, 130, 246, 0.1)',
        tension: 0.4
      }]
    };
  }

  getCostAnalysisData() {
    return {
      labels: ['Transportation', 'Storage', 'Handling', 'Insurance', 'Other'],
      datasets: [{
        data: [45, 25, 15, 10, 5],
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

  getRegionalPerformanceData() {
    return {
      labels: ['North America', 'Europe', 'Asia Pacific'],
      datasets: [
        {
          label: 'On-Time Delivery %',
          data: [94, 92, 89],
          backgroundColor: '#3b82f6'
        },
        {
          label: 'Fill Rate %',
          data: [98, 96, 94],
          backgroundColor: '#10b981'
        }
      ]
    };
  }
}