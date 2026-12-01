# 0006. 알림은 웹 푸시(WebPush + SwPush)와 메일(MailKit SMTP), 메일 업체는 나중에

- 상태: 채택
- 날짜: 2026-12-01

## 맥락
결제일 알림은 앱이 켜져 있든 꺼져 있든 와야 하고, 채널은 웹 푸시 + 메일이다(사용자 결정 2026-12-01, REQUIREMENTS F-10). 보내는 일 자체는 예약 작업과 보낼 일 표([0004](0004-backend-parts-jobs.md))가 맡는다.

## 결정
버전은 NuGet · npm 2026-12-01.

- **웹 푸시 — 서버**: WebPush 1.0.13(web-push-csharp, 2026-04-28, net8 ~ net10 대상 — net11에서는 돌려 보고 확인). VAPID 키는 서버 비밀값으로 둔다.
- **웹 푸시 — 브라우저**: Angular `@angular/service-worker`의 `SwPush`로 구독을 받고 알림 클릭을 처리한다([0003](0003-frontend-angular.md)). 브라우저가 거부한 구독(만료)은 지운다.
- **메일**: MailKit 5.0.0(MIT)으로 **SMTP**만 쓴다 — 발송 업체를 바꿔도 코드를 안 고치게.
- **메일 업체는 M4에서** 고른다. 후보 Resend(.NET SDK 0.29.0, 0.x) · Amazon SES(INFRA의 AWS 계정, 시드니). 무료 한도 · 발신 도메인 인증(sagming.com, Cloudflare DNS)을 공식 페이지로 확인한 뒤 정한다.

## 검토한 대안
- **Lib.Net.Http.WebPush 3.3.1**: 2025-03 뒤 릴리스가 없다.
- **업체 SDK로 직접(Resend · AWS SDK)**: 업체에 묶인다. SMTP가 막히는 업체를 고르면 그때 다시 본다.

## 감수할 것
- WebPush의 라이선스 파일을 아직 열어 보지 않았다(NuGet에는 GitHub LICENSE 링크만 있다) — M4에서 넣기 전에 확인한다.
- Android Chrome 웹 푸시 조건(PWA 설치 필요 여부 등)은 확인 전이다(REQUIREMENTS 5장).
- 메일은 스팸함으로 갈 수 있다 — SPF · DKIM 설정이 업체마다 다르다.
