# SunShop.Grpc.Orders

Servicio gRPC para la gestión de órdenes en SunShop.

## Descripción
Este servicio implementa una API gRPC para la administración de órdenes, utilizando .NET 8. Se integra con RabbitMQ para mensajería y SQL Server para persistencia de datos.

## Requisitos
- Docker
- Docker Compose

## Levantar el entorno
Ejecuta el siguiente comando en la raíz del proyecto:

```bash
docker-compose up -d
```

Esto iniciará los siguientes servicios:
- **RabbitMQ**: Mensajería y Pub/Sub
- **SQL Server**: Base de datos de órdenes
- **sunshop.grpc.orders**: Servicio gRPC principal

## Configuración de conexiones
Las conexiones a RabbitMQ y SQL Server están definidas en `docker-compose.yml` y las variables de entorno:
- RabbitMQ: Host `rabbitmq`, usuario `admin`, contraseña `admin123`
- SQL Server: Host `sqlserver`, usuario `sa`, contraseña `Password123!`

## Puertos expuestos
- gRPC Orders: `7004`
- RabbitMQ: `5672` (AMQP), `15672` (UI)
- SQL Server: `1437`

## Protocolo gRPC
El contrato gRPC se encuentra en `Protos/Orders.proto`.

## Logs
Los logs del servicio se almacenan en el directorio `logs` dentro del contenedor.

## Notas
- Para desarrollo, las conexiones usan los nombres de los servicios Docker (`sqlserver`, `rabbitmq`).
- El servicio depende de que SQL Server esté saludable antes de iniciar.

## Autor
SunShopDev
