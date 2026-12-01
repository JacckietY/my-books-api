#!/bin/bash
# Build: load env vars and print the build config
set -a; source .env; set +a
echo "Build config:"
env | grep -E "^(FAKE_|APP_|NODE_ENV)" | sort
echo "Build OK"