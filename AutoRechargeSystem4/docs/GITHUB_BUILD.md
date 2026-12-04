# GitHub Actions দিয়ে Windows `.exe` বিল্ড করার নির্দেশনা

## ১. কি কি টোকেন বা অ্যাকাউন্ট লাগবে?
- **কোনো পেইড টোকেন লাগবে না।** শুধুমাত্র একটি ফ্রি **GitHub অ্যাকাউন্ট** লাগবে।
- যদি AI Studio বা আপনার পিসি থেকে GitHub-এ কোড Push করতে চান:
  - AI Studio-র উপরের Settings/GitHub মেনু থেকে **Push to GitHub** অপশনে গিয়ে আপনার GitHub অ্যাকাউন্ট কানেক্ট করুন।
  - অথবা GitHub-এ গিয়ে একটি **Personal Access Token (Classic)** তৈরি করে (`repo` এবং `workflow` পারমিশন সহ) `git push` করুন।

## ২. GitHub কিভাবে অ্যাপ বানাবে?
`.github/workflows/build-windows.yml` ফাইলটি ইতিমধ্যেই যোগ করা হয়েছে। কোড GitHub-এ Push করার সাথে সাথেই:
1. আপনার GitHub Repository-র **Actions** ট্যাবে যান।
2. **"Build Auto Recharge System 4.0 (Windows x64)"** রান দেখতে পাবেন।
3. রান শেষ হলে (সবুজ টিক চিহ্ন এলে) নিচে **Artifacts** সেকশনে দুটি ZIP পাবেন:
   - `AutoRechargeSystem4-Desktop-win-x64` (এর ভেতরে সরাসরি চালানোর জন্য `AutoRechargeSystem4.exe` থাকবে)
   - `AutoRechargeSystem4-Api-win-x64` (এর ভেতরে ব্যাকএন্ড API সার্ভার থাকবে)
