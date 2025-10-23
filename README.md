# SignalWire IVR Demo (.NET 8 Minimal API)

## What it does
- Voice webhook endpoint `/voice/ivr` returns LaML-compatible XML.
- Main menu: 1 Sales, 2 Support, 3 Hours. Press 9 to return to main menu.
- Healthcheck at `/healthz`.
- Supports `X-Forwarded-Proto` and `X-Forwarded-Host` headers for proper URL generation.

## Acceptance Criteria
- ✅ App returns SWML/XML with absolute `action` URL based on `X-Forwarded-*` headers
- ✅ Menus: 1 Sales, 2 Support, 3 Hours, 9 Back to Main
- ✅ `GET /healthz` returns `{status: "ok"}`
- ✅ Console logs show DTMF input and errors
- ✅ Unit and integration tests pass

## Run
```bash
dotnet restore
dotnet run
```

## Expose webhook
```bash
ngrok http 5000
# copy https URL like https://abcd.ngrok.io
```

## Wire number (SignalWire)
1. Go to SignalWire Console → Phone Numbers
2. Select your number → Voice → Webhook (POST)
3. URL: `https://abcd.ngrok.io/voice/ivr`
4. **Important**: Keep both ngrok and app running during calls

## SignalWire Call Flow Setup
1. **Answer Call** → 
2. **Request** (POST to ngrok URL, Save Variables: ON, `Accept: application/xml`) → 
3. **Execute SWML** with `{{request_response.body}}` → 
4. **Hang Up**

## Test
Call your SignalWire number, press 1, 2, 3, and 9.

## Local Testing
Use VS Code REST Client or curl with `tests/Smoke.http`:
```bash
# Health check
curl http://localhost:5000/healthz

# IVR test
curl -X POST http://localhost:5000/voice/ivr \
  -H "Content-Type: application/x-www-form-urlencoded" \
  -H "X-Forwarded-Proto: https" \
  -H "X-Forwarded-Host: test.ngrok.app" \
  -d "Digits=1"
```

## Run Tests
```bash
dotnet test
```

## Logs
Console logs show received DTMF and errors.

## Notes
- No DB, auth, or recording, per test scope.
- Add Relay SDK later if requested.
- Keep ngrok and app running during SignalWire calls.
