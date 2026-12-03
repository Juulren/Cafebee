#!/usr/bin/env bash
# Checks that a running Cafebee instance serves the website and a working API + database.
# Usage: smoke-test.sh <base-url> <admin-key>
set -euo pipefail
BASE="$1"
KEY="$2"

echo "Waiting for $BASE ..."
for i in $(seq 1 60); do
  if curl -fs "$BASE/api/health" > /dev/null; then break; fi
  if [ "$i" = 60 ]; then echo "App did not start"; exit 1; fi
  sleep 2
done

check() { # name, expected status, curl args...
  local name="$1" expected="$2"; shift 2
  local status
  status=$(curl -s -o /tmp/body -w "%{http_code}" "$@")
  if [ "$status" != "$expected" ]; then
    echo "FAIL $name: expected $expected, got $status"; cat /tmp/body; exit 1
  fi
  echo "ok   $name ($status)"
}

check "home page"        200 "$BASE/"
check "admin page"       200 "$BASE/admin.html"
check "categories"       200 "$BASE/api/categories"
check "menu"             200 "$BASE/api/menuitems"
items=$(python3 -c "import json;print(len(json.load(open('/tmp/body'))))")
[ "$items" -ge 30 ] || { echo "FAIL menu has $items items"; exit 1; }
echo "ok   menu has $items items"

check "place order"      201 -X POST "$BASE/api/orders" -H "Content-Type: application/json" \
  -d '{"customerName":"CI Test","customerPhone":"555-0000","items":[{"menuItemId":1,"quantity":2}]}'
code=$(python3 -c "import json;print(json.load(open('/tmp/body'))['trackingCode'])")
check "track order"      200 "$BASE/api/orders/track/$code"
check "leave review"     201 -X POST "$BASE/api/reviews" -H "Content-Type: application/json" \
  -d '{"authorName":"CI Test","rating":5,"comment":"Automated check from CI."}'
check "stats without key" 401 "$BASE/api/stats"
check "stats with key"   200 -H "X-Admin-Key: $KEY" "$BASE/api/stats"
echo "All smoke tests passed."
