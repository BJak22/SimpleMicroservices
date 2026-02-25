\# Simple Microservices Architecture



This project demonstrates a basic microservices architecture using ASP.NET Core and Docker. It consists of two services communicating with each other via HTTP.



\## Architecture



\* \*\*ProductService\*\*: A catalog service that returns product details. Runs on port 5001.

\* \*\*OrderService\*\*: An order processing service that verifies product availability with ProductService before creating an order. Runs on port 5002.



\## Technologies



\* C#

\* .NET 10

\* ASP.NET Core Web API

\* Docker \& Docker Compose



\## How to run



Run the following command in the root directory:



docker-compose up -d



\## Testing



Send a POST request to create an order:



curl -X POST http://localhost:5002/orders/1

