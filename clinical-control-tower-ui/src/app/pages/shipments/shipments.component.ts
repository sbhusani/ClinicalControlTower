import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ApiService, ShipmentTracking } from '../../services/api.service';

@Component({
    selector: 'app-shipments',
    standalone: true,
    imports: [CommonModule, FormsModule],
    template: `
    <div class="shipments-page">
      <div class="page-header">
        <h1>Shipment Tracking</h1>
        <p>Monitor all shipments in real-time with environmental conditions</p>
      </div>

      <!-- Search Section -->
      <div class="card mb-6">
        <div class="card-body">
          <div class="search-section">
            <div class="search-input">
              <i class="fas fa-search"></i>
              <input 
                type="text" 
                placeholder="Enter tracking number..." 
                [(ngModel)]="searchQuery"
                (keyup.enter)="searchShipment()"
              >
            </div>
            <button class="btn btn-primary" (click)="searchShipment()">
              <i class="fas fa-search"></i>
              Track Shipment
            </button>
          </div>
        </div>
      </div>

      <!-- Shipments in Transit -->
      <div class="card">
        <div class="card-header">
          <h3 class="card-title">Shipments in Transit</h3>
          <button class="btn btn-secondary" (click)="loadShipments()">
            <i class="fas fa-sync-alt"></i>
            Refresh
          </button>
        </div>
        <div class="card-body">
          <div *ngIf="loading" class="loading-container">
            <div class="loading"></div>
            <p>Loading shipments...</p>
          </div>

          <div *ngIf="!loading && shipments.length === 0" class="empty-state">
            <i class="fas fa-shipping-fast"></i>
            <p>No shipments in transit</p>
          </div>

          <div *ngIf="!loading && shipments.length > 0" class="shipments-grid">
            <div *ngFor="let shipment of shipments" class="shipment-card">
              <div class="shipment-header">
                <div class="shipment-info">
                  <h4>{{ shipment.shipmentNumber }}</h4>
                  <p class="tracking-number">{{ shipment.trackingNumber }}</p>
                </div>
                <span 
                  class="badge"
                  [class.badge-info]="shipment.status === 'InTransit'"
                  [class.badge-success]="shipment.status === 'Delivered'"
                  [class.badge-warning]="shipment.status === 'Delayed'"
                >
                  {{ shipment.status }}
                </span>
              </div>

              <div class="shipment-details">
                <div class="detail-row">
                  <span class="label">Route:</span>
                  <span class="value">{{ shipment.originLocation }} → {{ shipment.destinationLocation }}</span>
                </div>
                <div class="detail-row">
                  <span class="label">Current Location:</span>
                  <span class="value">{{ shipment.currentLocation }}</span>
                </div>
                <div class="detail-row">
                  <span class="label">Planned Delivery:</span>
                  <span class="value">{{ formatDate(shipment.plannedDeliveryDate) }}</span>
                </div>
              </div>

              <div class="environmental-data">
                <div class="env-metric">
                  <i class="fas fa-thermometer-half"></i>
                  <span>{{ shipment.currentTemperature }}°C</span>
                </div>
                <div class="env-metric">
                  <i class="fas fa-tint"></i>
                  <span>{{ shipment.currentHumidity }}%</span>
                </div>
                <div class="env-status" [class.env-status--alert]="shipment.hasTemperatureExcursion">
                  <i [class]="shipment.hasTemperatureExcursion ? 'fas fa-exclamation-triangle' : 'fas fa-check-circle'"></i>
                  <span>{{ shipment.hasTemperatureExcursion ? 'Excursion Detected' : 'Within Range' }}</span>
                </div>
              </div>

              <div class="shipment-actions">
                <button class="btn btn-secondary btn-sm" (click)="viewDetails(shipment)">
                  <i class="fas fa-eye"></i>
                  View Details
                </button>
              </div>
            </div>
          </div>
        </div>
      </div>

      <!-- Shipment Details Modal -->
      <div *ngIf="selectedShipment" class="modal-overlay" (click)="closeDetails()">
        <div class="modal-content" (click)="$event.stopPropagation()">
          <div class="modal-header">
            <h3>Shipment Details - {{ selectedShipment.shipmentNumber }}</h3>
            <button class="modal-close" (click)="closeDetails()">
              <i class="fas fa-times"></i>
            </button>
          </div>
          <div class="modal-body">
            <div class="details-grid">
              <div class="detail-section">
                <h4>Shipment Information</h4>
                <div class="detail-list">
                  <div class="detail-item">
                    <span class="label">Tracking Number:</span>
                    <span class="value">{{ selectedShipment.trackingNumber }}</span>
                  </div>
                  <div class="detail-item">
                    <span class="label">Status:</span>
                    <span class="badge badge-info">{{ selectedShipment.status }}</span>
                  </div>
                  <div class="detail-item">
                    <span class="label">Origin:</span>
                    <span class="value">{{ selectedShipment.originLocation }}</span>
                  </div>
                  <div class="detail-item">
                    <span class="label">Destination:</span>
                    <span class="value">{{ selectedShipment.destinationLocation }}</span>
                  </div>
                </div>
              </div>

              <div class="detail-section">
                <h4>Environmental Conditions</h4>
                <div class="env-readings">
                  <div class="env-reading">
                    <i class="fas fa-thermometer-half"></i>
                    <div>
                      <div class="reading-value">{{ selectedShipment.currentTemperature }}°C</div>
                      <div class="reading-label">Temperature</div>
                    </div>
                  </div>
                  <div class="env-reading">
                    <i class="fas fa-tint"></i>
                    <div>
                      <div class="reading-value">{{ selectedShipment.currentHumidity }}%</div>
                      <div class="reading-label">Humidity</div>
                    </div>
                  </div>
                </div>
              </div>
            </div>

            <div class="tracking-events">
              <h4>Tracking Events</h4>
              <div class="timeline">
                <div *ngFor="let event of selectedShipment.trackingEvents" class="timeline-item">
                  <div class="timeline-marker"></div>
                  <div class="timeline-content">
                    <div class="event-header">
                      <span class="event-title">{{ event.event }}</span>
                      <span class="event-time">{{ formatDateTime(event.timestamp) }}</span>
                    </div>
                    <div class="event-location">{{ event.location }}</div>
                    <div class="event-description">{{ event.description }}</div>
                  </div>
                </div>
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>
  `,
    styles: [`
    .shipments-page {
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

    .search-section {
      display: flex;
      gap: 1rem;
      align-items: center;
    }

    .search-input {
      position: relative;
      flex: 1;
      max-width: 400px;
    }

    .search-input i {
      position: absolute;
      left: 1rem;
      top: 50%;
      transform: translateY(-50%);
      color: var(--text-muted);
    }

    .search-input input {
      width: 100%;
      padding: 0.75rem 1rem 0.75rem 2.5rem;
      border: 1px solid var(--border-color);
      border-radius: 8px;
      font-size: 0.875rem;
    }

    .search-input input:focus {
      outline: none;
      border-color: var(--primary-color);
      box-shadow: 0 0 0 3px rgba(59, 130, 246, 0.1);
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

    .shipments-grid {
      display: grid;
      grid-template-columns: repeat(auto-fill, minmax(400px, 1fr));
      gap: 1.5rem;
    }

    .shipment-card {
      background: var(--bg-primary);
      border: 1px solid var(--border-color);
      border-radius: 12px;
      padding: 1.5rem;
      transition: box-shadow 0.2s ease;
    }

    .shipment-card:hover {
      box-shadow: var(--shadow-md);
    }

    .shipment-header {
      display: flex;
      justify-content: space-between;
      align-items: flex-start;
      margin-bottom: 1rem;
    }

    .shipment-info h4 {
      font-size: 1.125rem;
      font-weight: 600;
      color: var(--text-primary);
      margin-bottom: 0.25rem;
    }

    .tracking-number {
      font-size: 0.875rem;
      color: var(--text-muted);
      margin: 0;
    }

    .shipment-details {
      margin-bottom: 1rem;
    }

    .detail-row {
      display: flex;
      justify-content: space-between;
      margin-bottom: 0.5rem;
      font-size: 0.875rem;
    }

    .detail-row .label {
      color: var(--text-secondary);
      font-weight: 500;
    }

    .detail-row .value {
      color: var(--text-primary);
      text-align: right;
      flex: 1;
      margin-left: 1rem;
    }

    .environmental-data {
      display: flex;
      align-items: center;
      gap: 1rem;
      padding: 1rem;
      background: var(--bg-secondary);
      border-radius: 8px;
      margin-bottom: 1rem;
    }

    .env-metric {
      display: flex;
      align-items: center;
      gap: 0.5rem;
      font-size: 0.875rem;
      color: var(--text-secondary);
    }

    .env-status {
      display: flex;
      align-items: center;
      gap: 0.5rem;
      font-size: 0.875rem;
      color: var(--success-color);
      margin-left: auto;
    }

    .env-status--alert {
      color: var(--danger-color);
    }

    .shipment-actions {
      display: flex;
      gap: 0.5rem;
    }

    .btn-sm {
      padding: 0.5rem 0.75rem;
      font-size: 0.75rem;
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
      max-width: 800px;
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

    .details-grid {
      display: grid;
      grid-template-columns: repeat(auto-fit, minmax(300px, 1fr));
      gap: 2rem;
      margin-bottom: 2rem;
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

    .detail-item {
      display: flex;
      justify-content: space-between;
      align-items: center;
    }

    .detail-item .label {
      font-weight: 500;
      color: var(--text-secondary);
    }

    .env-readings {
      display: flex;
      gap: 2rem;
    }

    .env-reading {
      display: flex;
      align-items: center;
      gap: 0.75rem;
    }

    .env-reading i {
      font-size: 1.5rem;
      color: var(--primary-color);
    }

    .reading-value {
      font-size: 1.25rem;
      font-weight: 600;
      color: var(--text-primary);
    }

    .reading-label {
      font-size: 0.875rem;
      color: var(--text-secondary);
    }

    .tracking-events h4 {
      font-size: 1rem;
      font-weight: 600;
      margin-bottom: 1rem;
      color: var(--text-primary);
    }

    .timeline {
      position: relative;
    }

    .timeline::before {
      content: '';
      position: absolute;
      left: 10px;
      top: 0;
      bottom: 0;
      width: 2px;
      background: var(--border-color);
    }

    .timeline-item {
      position: relative;
      padding-left: 2rem;
      margin-bottom: 1.5rem;
    }

    .timeline-marker {
      position: absolute;
      left: 6px;
      top: 0.25rem;
      width: 8px;
      height: 8px;
      background: var(--primary-color);
      border-radius: 50%;
    }

    .event-header {
      display: flex;
      justify-content: space-between;
      align-items: center;
      margin-bottom: 0.25rem;
    }

    .event-title {
      font-weight: 600;
      color: var(--text-primary);
    }

    .event-time {
      font-size: 0.875rem;
      color: var(--text-muted);
    }

    .event-location {
      font-size: 0.875rem;
      color: var(--text-secondary);
      margin-bottom: 0.25rem;
    }

    .event-description {
      font-size: 0.875rem;
      color: var(--text-muted);
    }

    @media (max-width: 768px) {
      .search-section {
        flex-direction: column;
        align-items: stretch;
      }

      .shipments-grid {
        grid-template-columns: 1fr;
      }

      .environmental-data {
        flex-wrap: wrap;
      }

      .details-grid {
        grid-template-columns: 1fr;
      }

      .env-readings {
        flex-direction: column;
        gap: 1rem;
      }
    }
  `]
})
export class ShipmentsComponent implements OnInit {
    shipments: ShipmentTracking[] = [];
    selectedShipment: ShipmentTracking | null = null;
    loading = true;
    searchQuery = '';

    constructor(private apiService: ApiService) { }

    ngOnInit() {
        this.loadShipments();
    }

    loadShipments() {
        this.loading = true;
        this.apiService.getShipmentsInTransit().subscribe({
            next: (data) => {
                this.shipments = data;
                this.loading = false;
            },
            error: (err) => {
                console.error('Error loading shipments:', err);
                this.loading = false;
            }
        });
    }

    searchShipment() {
        if (!this.searchQuery.trim()) return;

        this.apiService.getShipmentTracking(this.searchQuery).subscribe({
            next: (data) => {
                this.selectedShipment = data;
            },
            error: (err) => {
                console.error('Error searching shipment:', err);
                alert('Shipment not found');
            }
        });
    }

    viewDetails(shipment: ShipmentTracking) {
        this.selectedShipment = shipment;
    }

    closeDetails() {
        this.selectedShipment = null;
    }

    formatDate(dateString: string): string {
        return new Date(dateString).toLocaleDateString();
    }

    formatDateTime(dateString: string): string {
        return new Date(dateString).toLocaleString();
    }
}