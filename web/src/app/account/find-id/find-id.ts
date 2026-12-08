import { Component } from '@angular/core';
import { RecoveryMail } from '../recovery-mail/recovery-mail';

// 비밀번호 찾기와 같은 틀 ─ 문구 · API만 다르다
@Component({
  imports: [RecoveryMail],
  selector: 'app-find-id',
  templateUrl: './find-id.html',
})
export class FindId {}
