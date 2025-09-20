# GitHub Push Guide

## What to Commit
- Source code for all services and shared libraries
- Protobuf contracts in `/libs/shared/protos`
- Docker Compose files in `/deploy/docker-compose`
- Admin UI source (not `node_modules` or `dist`)
- Documentation and diagrams
- CI/CD workflows

## What NOT to Commit
- Build artifacts (`bin/`, `obj/`, `dist/`, `node_modules/`)
- Secrets, .env files, local config overrides
- Test output, logs

## How to Push
1. Initialize git repo if needed:
   ```sh
   git init
   git remote add origin <your-repo-url>
   ```
2. Add all files:
   ```sh
   git add .
   ```
3. Commit:
   ```sh
   git commit -m "Initial commit: Kafka microservices demo"
   ```
4. Push:
   ```sh
   git push -u origin main
   ```

---
Your `.gitignore` is set up to exclude unnecessary files. Only source, configs, and docs will be pushed.
