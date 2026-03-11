.PHONY: test build fetch-features e2e e2e-run

test:
	dotnet test tests/SwitchPost.Tests/

build:
	dotnet build

fetch-features:
	bash scripts/fetch-features.sh

e2e: fetch-features
	docker compose -f docker-compose.e2e.yml up -d --wait
	bash scripts/e2e-bootstrap.sh
	set -a && . .env.e2e && set +a && $(MAKE) e2e-run
	docker compose -f docker-compose.e2e.yml down -v

e2e-run:
	dotnet test tests/SwitchPost.E2E/ -v normal
