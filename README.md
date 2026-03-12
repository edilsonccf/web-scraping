# 📊 Sistema Automatizado de Coleta e Exposição de Dados – RPA + API (.NET 8)

![GitHub last commit](https://img.shields.io/github/last-commit/usuario/projeto-rpa-dados)
![GitHub repo size](https://img.shields.io/github/repo-size/usuario/projeto-rpa-dados)
![Docker](https://img.shields.io/badge/docker-ready-blue)

---

## 📌 Visão Geral

Sistema completo composto por:

- **RPA Worker**: coleta a cada 5 minutos a cotação USD/BRL.
- **SQLite**: banco embutido compartilhado via volume Docker.
- **Web API**: expõe endpoints REST para consulta das cotações.

### Arquitetura (ASCII)

+---------------------+
|     RPA Worker      |
|  (BackgroundService)|
+----------+----------+
|
| grava
v
+---------------------+
|      SQLite DB      |
+----------+----------+
|
| lê
v
+---------------------+
|       Web API       |
|   (Minimal APIs)    |
+---------------------+


---

## 🚀 Execução

### 1. Clonar o repositório
```bash
git clone https://github.com/usuario/projeto-rpa-dados.git
cd projeto-rpa-dados


### 2. Subir com Docker Compose
docker compose up -d

### 3. Testar a API

### Última cotação:
curl http://localhost:8080/api/cotacoes/latest

### Cotação por data:
curl http://localhost:8080/api/cotacoes/2024-01-01


### 4. Logs dos serviços
	docker logs rpa-worker
	docker logs dados-api

# Decisões Arquiteturais
## Por que BackgroundService?
	Permite execução contínua, leve e integrada ao pipeline de DI do .NET, ideal para robôs simples.

## Por que Polly?
	Garante resiliência com retry exponencial, evitando falhas temporárias da API externa.

## Por que SQLite?
	Banco leve, embutido, sem necessidade de servidor, perfeito para containers e persistência simples.

## Por que Minimal APIs?
	Menos boilerplate, mais rápido para expor endpoints REST.

### Melhorias Futuras
	Publicação de eventos em Kafka para processamento assíncrono.

	Armazenamento histórico em Azure Blob Storage.

	Testes unitários e E2E com xUnit + Testcontainers.

	Dashboard em Grafana com métricas Prometheus.
	
## Build local sem Docker

### API
	cd DadosApi
	dotnet run
	
### Worker
	cd RPA.Worker
	dotnet run

	