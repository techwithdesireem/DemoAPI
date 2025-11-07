#!/bin/bash

# Build and run the DemoAPI with Docker Compose

echo "Building and starting DemoAPI with Docker Compose..."
docker-compose up --build -d

echo ""
echo "Services are starting up..."
echo "API will be available at: http://localhost:5000"
echo "Swagger UI will be available at: http://localhost:5000/swagger"
echo ""
echo "To view logs: docker-compose logs -f demoapi"
echo "To stop services: docker-compose down"
echo "To stop and remove volumes: docker-compose down -v"
