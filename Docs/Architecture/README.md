# Arquitectura - SubastasYa (Modelo C4)

Documentación visual de la arquitectura de la plataforma siguiendo el **Modelo C4**. Representa el sistema desde distintos niveles de abstraccion.

## 1. Contexto (Nivel 1)
Vista de alto nivel del sistema, los usuarios que interactúan con él y los sistemas externos.

![Diagram Context](./01-context.svg)

## 2. Contenedores (Nivel 2)
Describe las principales aplicaciones y almacenes de datos que conforman la solución, sus responsabilidades y los mecanismos de comunicación entre ellos.

![Diagram Containers](./02-containers.svg)

## 3. Componentes (Nivel 3)
Detalla la organización interna de los componentes de la aplicación, haciendo énfasis en la separación de responsabilidades mediante Clean Architecture y el patrón CQRS con MediatR.

![Diagram Components](./03-components.svg)

## 4. Diagrama Dinámico
Representan el comportamiento del sistema en tiempo de ejecución mediante secuencias de interacción entre sus componentes para procesos relevantes, como la realización de pujas y la emisión de notificaciones en tiempo real.

![Diagram Dynamic](./04-dynamic.svg)

## 5. Despliegue
Topología de infraestructura y orquestación de servicios mediante Docker Compose.

![Diagram Deployment](./05-deployment.svg)