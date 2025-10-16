# Hashicorp Vault

## Youtube Videosu
```dash
https://youtu.be/t-A9WSJ-Eek
```

## Docker Development
```powershell
docker run -d --name vault -p 8200:8200 --cap-add=IPC_LOCK -e VAULT_DEV_ROOT_TOKEN_ID=root -e VAULT_ADDR=http://0.0.0.0:8200 hashicorp/vault:latest server -dev
```

## NuGet Package
```dash
VaultSharp
```

## Docker Production
```powershell
docker run -d --name vault -p 8200:8200 --cap-add=IPC_LOCK -v "${PWD}\vault-data:/vault/data" -v "${PWD}\vault.hcl:/vault/config/vault.hcl" hashicorp/vault server -config=vault.hcl
```

## vault.hcl file
```hcl
ui = true

# Bu iki satır eklendi 👇
api_addr    = "http://127.0.0.1:8200"
cluster_addr = "http://127.0.0.1:8201"

storage "raft" {
  path    = "/vault/data"
  node_id = "vault-1"
}

listener "tcp" {
  address          = "0.0.0.0:8200"
  tls_disable      = 1           # test için; prod'da kaldır
  cluster_address  = "0.0.0.0:8201"  # opsiyonel ama eklemek iyi
}

disable_mlock = true
```
