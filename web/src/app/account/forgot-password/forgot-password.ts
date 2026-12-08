import { Component } from '@angular/core';
import { RecoveryMail } from '../recovery-mail/recovery-mail';

// ID 찾기와 같은 틀 ─ 문구 · API만 다르다
@Component({
  imports: [RecoveryMail],
  selector: 'app-forgot-password',
  templateUrl: './forgot-password.html',
})
export class ForgotPassword {}
