# Recharge API Provider Setup Guide

In Phase 1, the system runs in **Sandbox Test Mode** and does not invent or hardcode any provider URLs or credentials.

To integrate your real Recharge API Provider in **Phase 3 & Phase 4**, please provide:
1. API Base URL (production & sandbox if available)
2. Authentication method (Bearer Token, API Key header, Username/Password, HMAC signature, etc.)
3. Endpoints and exact JSON/form request & response formats for:
   - Check Balance
   - Submit Mobile Recharge (Prepaid & Postpaid)
   - Check Transaction Status
   - Webhook / Callback payload (if supported)
4. Exact operator codes expected by your provider for GP, Robi, Banglalink, Airtel, and Teletalk.
