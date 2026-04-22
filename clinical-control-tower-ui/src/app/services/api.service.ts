import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

export interface DashboardData {
  totalActiveTrials: number;
  totalActiveSites: number;
  totalShipmentsInTransit: number;
  criticalInventoryAlerts: number;
  globalInventoryValue: number;
  averageDeliveryTime: number;
  onTimeDeliveryRate: number;
  inventoryByRegion: InventoryByRegion[];
  shipmentStatusSummary: ShipmentStatusSummary[];
  supplyRiskTrends: SupplyRiskTrend[];
}

export interface InventoryByRegion {
  region: string;
  totalItems: number;
  totalValue: number;
  criticalItems: number;
}

export interface ShipmentStatusSummary {
  status: string;
  count: number;
  percentage: number;
}

export interface SupplyRiskTrend {
  date: string;
  riskLevel: string;
  count: number;
}

export interface Alert {
  id: number;
  alertType: string;
  severity: string;
  description: string;
  affectedEntity: string;
  createdDate: string;
  isResolved: boolean;
  recommendedAction: string;
}

export interface ShipmentTracking {
  shipmentId: number;
  shipmentNumber: string;
  trackingNumber: string;
  status: string;
  currentLocation: string;
  lastLocationUpdate: string;
  currentTemperature: number;
  currentHumidity: number;
  hasTemperatureExcursion: boolean;
  plannedDeliveryDate: string;
  predictedDeliveryDate: string;
  originLocation: string;
  destinationLocation: string;
  trackingEvents: TrackingEvent[];
  environmentalReadings: EnvironmentalReading[];
}

export interface TrackingEvent {
  timestamp: string;
  location: string;
  event: string;
  description: string;
}

export interface EnvironmentalReading {
  timestamp: string;
  temperature: number;
  humidity: number;
  isWithinRange: boolean;
}

export interface InventoryItem {
  id: number;
  productCode: string;
  productName: string;
  quantity: number;
  expiryDate: string;
  status: string;
  supplyRisk: string;
  currentLocation: string;
  temperature: number;
  humidity: number;
  clinicalSite: {
    siteName: string;
    siteNumber: string;
  };
  clinicalTrial: {
    trialNumber: string;
    studyName: string;
  };
}

export interface PerformanceMetrics {
  onTimeDeliveryRate: number;
  averageLeadTime: number;
  inventoryTurnover: number;
  fillRate: number;
  costPerShipment: number;
  totalShipments: number;
  delayedShipments: number;
  qualityIncidentRate: number;
}

@Injectable({
  providedIn: 'root'
})
export class ApiService {
  private baseUrl = 'http://localhost:5000/api';

  constructor(private http: HttpClient) {}

  getDashboardData(): Observable<DashboardData> {
    return this.http.get<DashboardData>(`${this.baseUrl}/demo/dashboard`, {
      headers: {
        'Content-Type': 'application/json',
        'Accept': 'application/json'
      }
    });
  }

  getAlerts(): Observable<Alert[]> {
    return this.http.get<Alert[]>(`${this.baseUrl}/demo/alerts`);
  }

  getShipmentTracking(trackingNumber: string): Observable<ShipmentTracking> {
    return this.http.get<ShipmentTracking>(`${this.baseUrl}/demo/shipments/tracking/${trackingNumber}`);
  }

  getShipmentsInTransit(): Observable<ShipmentTracking[]> {
    return this.http.get<ShipmentTracking[]>(`${this.baseUrl}/demo/shipments/in-transit`);
  }

  getCriticalInventory(): Observable<InventoryItem[]> {
    return this.http.get<InventoryItem[]>(`${this.baseUrl}/demo/inventory/critical`);
  }

  getPerformanceMetrics(): Observable<PerformanceMetrics> {
    return this.http.get<PerformanceMetrics>(`${this.baseUrl}/demo/analytics/performance`);
  }
}