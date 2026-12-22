#!/usr/bin/env bash
set -euo pipefail

sudo install -d -m 0755 /etc/apt/keyrings
sudo apt-get update
sudo DEBIAN_FRONTEND=noninteractive apt-get install -y --no-install-recommends ca-certificates curl gnupg

curl -fsSL https://hub.unity3d.com/linux/keys/public \
  | gpg --dearmor \
  | sudo tee /etc/apt/keyrings/Unity_Technologies_ApS.gpg >/dev/null

echo "deb [signed-by=/etc/apt/keyrings/Unity_Technologies_ApS.gpg] https://hub.unity3d.com/linux/repos/deb stable main" \
  | sudo tee /etc/apt/sources.list.d/unityhub.list >/dev/null

sudo apt-get update
sudo DEBIAN_FRONTEND=noninteractive apt-get install -y --no-install-recommends unityhub
sudo apt-get clean
sudo rm -rf /var/lib/apt/lists/*
