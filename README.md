# The Gadget Hub - SOC E-Commerce Solution

This project implements a Service-Oriented Computing (SOC) based e-commerce platform using .NET 8 Web API (Backend) and React (Frontend).

## Prerequisites
- .NET 8 SDK
- Node.js & npm

## Structure
- `backend/`: .NET Solution (Clean Architecture)
  - `GadgetHub.Core`: Domain Entities & Interfaces
  - `GadgetHub.Application`: Business Logic & Services
  - `GadgetHub.Infrastructure`: Mock Data Access & Distributor Gateways
  - `GadgetHub.API`: REST Controllers
- `client/`: React + Vite + Tailwind CSS Frontend

## How to Run

### 1. Backend
```bash
cd backend
dotnet restore
dotnet run --project GadgetHub.API
```
The API will start at `http://localhost:5185` (Swagger: `http://localhost:5185/swagger`).

### 2. Frontend
```bash
cd client
npm install
npm run dev
```
The Client will start at `http://localhost:5173`.

## Architecture & Logic
- **Order Process**: The `OrderService` (Application Layer) receives an order and parallels requests to `MockDistributorGateway` (Infrastructure Layer).
- **Distributor Simulation**: `MockDistributorGateway` simulates 3 distributors (TechWorld, ElectroCom, Gadget Central) with random prices and availability latencies.
- **Selection**: The system selects the best quote (lowest price) for each item and "places" the order.
