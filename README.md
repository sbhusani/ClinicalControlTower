# Clinical Control Tower Platform

A comprehensive, AI-powered clinical supply chain management platform for pharmaceutical clinical trials. Provides end-to-end visibility, predictive analytics, and intelligent automation across global pharmaceutical operations.

## 🎯 Key Features

### Real-Time Supply Chain Visibility
- **Global Dashboard**: Comprehensive view of all clinical trials, sites, and supply chain operations
- **Live Tracking**: Real-time shipment tracking with IoT sensor integration
- **Inventory Monitoring**: Real-time inventory levels across all clinical sites
- **Environmental Monitoring**: Temperature and humidity tracking for sensitive products

### Predictive Analytics & AI
- **Demand Forecasting**: ML-powered prediction of supply needs based on patient enrollment
- **Risk Assessment**: Automated identification of supply chain risks and disruptions
- **Inventory Optimization**: Intelligent recommendations for stock levels and reorder points
- **Delivery Predictions**: Accurate ETAs with delay risk assessment

### Intelligent Automation
- **Automated Alerts**: Real-time notifications for critical events and exceptions
- **Supply Planning**: Automated generation of supply plans based on trial parameters
- **Quality Monitoring**: Automated tracking of product integrity and compliance
- **Performance Analytics**: Comprehensive KPIs and performance metrics

## 🏗️ Architecture

### Technology Stack
- **.NET 8.0** - Modern web API framework
- **Entity Framework Core** - Data access and ORM
- **SQL Server** - Primary database
- **SignalR** - Real-time communication
- **Microsoft.ML** - Machine learning capabilities
- **Serilog** - Structured logging

### Core Components

#### Domain Models
- **ClinicalTrial**: Trial management and tracking
- **ClinicalSite**: Site information and patient capacity
- **ManufacturingSite**: Production facilities and capabilities
- **InventoryItem**: Product tracking with environmental conditions
- **Shipment**: Logistics and transportation management
- **SupplyPlan**: Demand planning and forecasting

#### Services
- **SupplyChainAnalyticsService**: Predictive analytics and reporting
- **RealTimeTrackingService**: Live tracking and monitoring
- **SupplyChainNotificationService**: Real-time alerts and notifications

## 🚀 Getting Started

### Prerequisites
- .NET 8.0 SDK
- SQL Server (LocalDB for development)
- Visual Studio 2022 or VS Code

### Installation

1. **Clone the repository**
   ```bash
   git clone <repository-url>
   cd clinical-control-tower
   ```

2. **Restore packages**
   ```bash
   dotnet restore
   ```

3. **Update database connection** (optional)
   - Edit `appsettings.json` to configure your SQL Server connection
   - Default uses LocalDB for development

4. **Run the application**
   ```bash
   dotnet run
   ```

5. **Access the platform**
   - API Documentation: `https://localhost:5001` (Swagger UI)
   - Health Check: `https://localhost:5001/health`

### Sample Data
The platform automatically seeds sample data in development mode, including:
- Sample clinical trial with multiple sites
- Manufacturing facilities in US and Europe
- Inventory items with various risk levels
- Active shipments with tracking information

## 📊 API Endpoints

### Supply Chain Analytics
- `GET /api/supplychain/dashboard` - Main dashboard data
- `GET /api/supplychain/alerts` - Supply risk alerts
- `GET /api/supplychain/inventory/forecast` - Inventory forecasting
- `GET /api/supplychain/inventory/critical` - Critical inventory items

### Real-Time Tracking
- `GET /api/supplychain/shipments/tracking/{trackingNumber}` - Shipment tracking
- `GET /api/supplychain/shipments/in-transit` - All shipments in transit
- `GET /api/supplychain/inventory/snapshot/{siteId}` - Real-time inventory
- `POST /api/supplychain/iot/sensor-data` - IoT sensor data ingestion

### Performance Analytics
- `GET /api/supplychain/analytics/performance` - Performance metrics
- `GET /api/supplychain/analytics/optimization/{trialId}` - Optimization recommendations

## 🔄 Real-Time Features

### SignalR Hub
Connect to `/supplychainhub` for real-time updates:
- **Inventory Updates**: Live inventory level changes
- **Shipment Status**: Real-time shipment tracking updates
- **Supply Alerts**: Immediate notifications for critical events
- **Temperature Excursions**: Instant alerts for environmental issues

### IoT Integration
The platform supports IoT sensor data ingestion for:
- Temperature monitoring during shipment
- Humidity tracking for sensitive products
- Location updates with GPS coordinates
- Battery and sensor health monitoring

## 📈 Key Metrics & KPIs

### Supply Chain Performance
- On-time delivery rate
- Average lead times
- Inventory turnover
- Fill rate percentage
- Cost per shipment

### Quality & Compliance
- Temperature excursion incidents
- Quality incident rate
- GMP compliance status
- Regulatory inspection results

### Operational Efficiency
- Manufacturing capacity utilization
- Site activation timelines
- Patient enrollment vs. supply availability
- Emergency shipment frequency

## 🔧 Configuration

### Environment Settings
- **Development**: Uses LocalDB with sample data seeding
- **Production**: Requires SQL Server connection string
- **Logging**: Configurable via Serilog settings

### Supply Chain Parameters
Configure default values in `appsettings.json`:
- Reorder points and safety stock levels
- Temperature and humidity alert thresholds
- Lead times and delivery windows
- Critical inventory thresholds

## 🚨 Monitoring & Alerts

### Alert Types
- **Critical Inventory**: Stock levels below safety thresholds
- **Temperature Excursions**: Environmental condition violations
- **Delayed Shipments**: Deliveries behind schedule
- **Quality Issues**: Product integrity concerns
- **Capacity Constraints**: Manufacturing bottlenecks

### Notification Channels
- Real-time web notifications via SignalR
- Email alerts for critical events
- SMS notifications (configurable)
- Dashboard visual indicators

## 🔮 Future Enhancements

### Advanced Analytics
- Machine learning models for demand forecasting
- Predictive maintenance for manufacturing equipment
- Advanced risk scoring algorithms
- Supply chain optimization recommendations

### Integration Capabilities
- ERP system integration (SAP, Oracle)
- Carrier API integration for live tracking
- Regulatory system connectivity
- Clinical trial management system (CTMS) integration

### Mobile Applications
- Mobile app for site coordinators
- Barcode scanning for inventory management
- Offline capability for remote locations
- Push notifications for critical alerts

## 📝 License

This project is licensed under the MIT License - see the LICENSE file for details.

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch
3. Commit your changes
4. Push to the branch
5. Create a Pull Request

## 📞 Support

For support and questions:
- Create an issue in the repository
- Contact the development team
- Check the documentation wiki