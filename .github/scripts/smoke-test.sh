#!/usr/bin/env bash
# Checks that a running Cafebee instance serves the website and a working API + database.
# Usage: smoke-test.sh <base-url> <admin-key>
set -euo pipefail
BASE="$1"
KEY="$2"
BODY="$(mktemp)"
PY=python3; $PY -c "" 2>/dev/null || PY=python

echo "Waiting for $BASE ..."
for i in $(seq 1 60); do
  if curl -fs "$BASE/api/health" > /dev/null; then break; fi
  if [ "$i" = 60 ]; then echo "App did not start"; exit 1; fi
  sleep 2
done

check() { # name, expected status, curl args...
  local name="$1" expected="$2"; shift 2
  local status
  status=$(curl -s -o "$BODY" -w "%{http_code}" "$@")
  if [ "$status" != "$expected" ]; then
    echo "FAIL $name: expected $expected, got $status"; cat "$BODY"; exit 1
  fi
  echo "ok   $name ($status)"
}

check "home page"        200 "$BASE/"
check "admin page"       200 "$BASE/admin.html"
check "categories"       200 "$BASE/api/categories"
check "menu"             200 "$BASE/api/menuitems"
items=$($PY -c "import json,sys;print(len(json.load(sys.stdin)))" < "$BODY")
[ "$items" -ge 30 ] || { echo "FAIL menu has $items items"; exit 1; }
echo "ok   menu has $items items"

check "stock snapshot"   200 "$BASE/api/menuitems/stock"
first_event=$(curl -sN --max-time 5 "$BASE/api/menuitems/stock/stream" | head -n 1 || true)
[ "$first_event" = "event: snapshot" ] || { echo "FAIL live stock stream: got '$first_event'"; exit 1; }
echo "ok   live stock stream (event: snapshot)"

check "place order"      201 -X POST "$BASE/api/orders" -H "Content-Type: application/json" \
  -d '{"customerName":"CI Test","customerPhone":"555-0000","items":[{"menuItemId":1,"quantity":2}]}'
code=$($PY -c "import json,sys;print(json.load(sys.stdin)['trackingCode'])" < "$BODY")
check "track order"      200 "$BASE/api/orders/track/$code"
check "leave review"     201 -X POST "$BASE/api/reviews" -H "Content-Type: application/json" \
  -d '{"authorName":"CI Test","rating":5,"comment":"Automated check from CI."}'
check "stats without key" 401 "$BASE/api/stats"
check "stats with key"   200 -H "X-Admin-Key: $KEY" "$BASE/api/stats"
echo "All smoke tests passed."
