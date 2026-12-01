# 0004. 백엔드 부품 — 예약 작업은 BackgroundService + PostgreSQL 표로 직접 짠다

- 상태: 채택
- 날짜: 2026-12-01

## 맥락
서버([0002](0002-server-aspnet-core.md))에는 세 가지 예약 작업이 있다: 결제 회차 만들기 · 환율 받기 · 알림 보내기. 셋 다 **빠지지도 두 번 되지도 않아야** 한다(REQUIREMENTS 4장 "회차 만들기" · "알림 중복"). 사용자는 백엔드를 잘 몰라서 추천대로 가고, 개발하다 의문이 생기면 묻기로 했다(2026-12-01).

## 결정
버전 · 날짜는 NuGet 2026-12-01.

- **DB**: PostgreSQL 18(Docker, 노트북 5432 서비스와 다른 포트 — 포트는 M1에서). EF Core 11.0.0 + Npgsql.EntityFrameworkCore.PostgreSQL 11.0.0.
- **예약 작업**: 라이브러리 없이 **`BackgroundService` + PostgreSQL 표**로 짠다.
  - 회차는 (구독, 예정일)에 유일 제약을 걸어 두 번 생기지 않게 한다.
  - 보낼 알림은 표(outbox)에 먼저 쌓고 (회차, 채널, 종류)에 유일 제약 · 시도 횟수 · 다음 시도 시각을 둔다.
  - 여러 인스턴스가 떠도 같은 줄을 두 번 잡지 않게 `FOR UPDATE SKIP LOCKED`를 쓴다 *(판단, M1 설계에서 확정)*.
  - 이유: 작업이 셋뿐이고, 신뢰성을 DB 제약으로 설계하는 것이 이 프로젝트의 목적(정교한 설계)과 맞는다 *(판단)*.
- **시간 · 날짜**: NodaTime 3.3.7 + Npgsql.EntityFrameworkCore.PostgreSQL.NodaTime 11.0.0 — 날짜만(결제일) · 시간대(알림 시각) · N개월 뒤를 타입으로 나눈다.
- **검증**: 프레임워크 기본 검증(.NET 11 Minimal API). 모자라면 FluentValidation 12.2.0.
- **API 문서**: Microsoft.AspNetCore.OpenApi 11.0.0 + Scalar.AspNetCore 3.4.0(net11 대상). 이 문서가 프론트 클라이언트 생성의 원본이다([0003](0003-frontend-angular.md)).
- **테스트**: xUnit v3 4.0.3 + Testcontainers.PostgreSql 4.17.0 — 회차 · 중복 방지는 진짜 PostgreSQL로 시험한다(Docker Desktop 필요).

## 검토한 대안
- **Quartz 4.9.0**(2026-11-30, net10 · net11, Apache-2.0): 영속 저장 · 클러스터 · cron이 다 있다. 직접 짠 것이 막히면 이것으로 바꾼다.
- **Hangfire**: Hangfire.Core 1.8.25는 살아 있지만 PostgreSQL 저장소 패키지(Hangfire.PostgreSql 1.20.0)가 2023-07 뒤 릴리스가 없다.
- **TickerQ 11.6.0**: net11만 대상, 새 라이브러리. 라이선스 파일을 확인하지 않았다.
- **.NET 기본 `DateOnly` · `TimeZoneInfo`**: 의존성이 없지만 "N개월 뒤" · 날짜와 시각의 구분을 우리가 더 조심해야 한다.

## 감수할 것
- 재시도 · 백오프 · 멈춘 작업 감지를 직접 짠다. 작업 상태를 보는 대시보드가 없다(필요하면 화면 하나를 만든다).
- NodaTime 타입을 API(JSON) · EF Core에서 다루는 설정이 따로 든다.
- Testcontainers는 Docker가 켜져 있어야 테스트가 돈다.
