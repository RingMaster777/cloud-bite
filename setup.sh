#!/bin/bash

echo "======================================"
echo "CloudBite Setup Script"
echo "======================================"
echo ""

# Check if Docker is installed
if ! command -v docker &> /dev/null; then
    echo "❌ Docker is not installed. Please install Docker Desktop first."
    exit 1
fi

# Check if Docker Compose is installed
if ! command -v docker-compose &> /dev/null; then
    echo "❌ Docker Compose is not installed. Please install Docker Compose first."
    exit 1
fi

echo "✅ Docker and Docker Compose are installed"
echo ""

# Stop existing containers
echo "Stopping existing containers..."
docker-compose down

# Build and start services
echo ""
echo "Building and starting services..."
docker-compose up --build -d

# Wait for services to be ready
echo ""
echo "Waiting for services to be ready..."
sleep 10

# Check service status
echo ""
echo "Service Status:"
docker-compose ps

echo ""
echo "======================================"
echo "✅ CloudBite is ready!"
echo "======================================"
echo ""
echo "Access the application:"
echo "  - Frontend: http://localhost:4200"
echo "  - API:      http://localhost:5000"
echo "  - Swagger:  http://localhost:5000/swagger"
echo ""
echo "To view logs:"
echo "  docker-compose logs -f"
echo ""
echo "To stop the application:"
echo "  docker-compose down"
echo ""
