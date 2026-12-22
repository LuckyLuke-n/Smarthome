# Smarthome
Welcome to the SmartHome application! This application allows you to monitor and manage the environmental conditions of your home and surrounding area. With real-time data from sensors and a third-party API, you can keep track of temperature, humidity, pressure, and more.
<img width="1358" height="681" alt="Screenshot From 2026-12-12 18-45-18" src="https://github.com/user-attachments/assets/e3eec50d-a9fb-4fc4-8d45-554a8d800e3d" />

## Features
- Indoor Monitoring: Displays real-time temperature and humidity levels measured by indoor sensors.
- Outdoor Monitoring: Fetches and displays outdoor temperature, humidity, pressure, and other environmental values for a specified location using a third-party API.
- User-Friendly Interface: Easy-to-navigate interface for quick access to all monitored data.
- Custom Location Settings: Allows users to set their preferred location for outdoor weather data.

## Technologies Used
- Frontend: Grafana for visualizing and displaying the data.
- Backend:
  - Developed using .NET for server-side functionality.
  - RabbitMQ as a MQTT message bus
  - MongoDB as NoSQL storage
  - Prometheus for weather and indoor measurement data
  - OpenTelemetry collector to send logs, traces and metrics to SigNoz
  - Traefik as reverse proxy
- API Integration: Utilizes the [tomorrow.io](https://tomorrow.io) API to retrieve outdoor weather data.
- Sensors: Compatible with BME280 sensors for measuring temperature, humidity, and pressure indoors.

## Usage
- Indoor Data: The application will display the current temperature and humidity from the connected sensors.
- Outdoor Data: Enter your desired location (city name or coordinates) to fetch the latest outdoor weather data.

## Planned features
- A user interface for sensor management
- A user interface for the [FleetMonitoring](https://github.com/LuckyLuke-n/FleetMonitoring). The application will be added to the AppHost as a container.
