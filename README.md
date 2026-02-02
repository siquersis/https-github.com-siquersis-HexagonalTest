# Hexagonal Test – INDT

## Tecnologias
- .NET 8
- Arquitetura Hexagonal (Ports & Adapters)
- EF Core + SQLite
- APIs REST

## Estrutura
Cada microserviço possui:
- Domain
- Application
- Infrastructure
- Api

## Como Executar

### PropostaService
cd src/PropostaService/PropostaService.Api  
dotnet restore  
dotnet run  

### ContratacaoService
cd src/ContratacaoService/ContratacaoService.Api  
dotnet restore  
dotnet run  

## Endpoints

POST /api/propostas  
GET /api/propostas  
PUT /api/propostas/{id}/status  

POST /api/contratacoes/{propostaId}

## Arquitetura
- Domain não depende de frameworks
- Application define portas e casos de uso
- Infrastructure implementa EF Core e integrações
- Api expõe controllers REST
