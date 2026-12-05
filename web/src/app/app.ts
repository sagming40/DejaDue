import { Component } from '@angular/core';
import { RouterOutlet } from '@angular/router';

@Component({
  imports: [RouterOutlet],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App {
  // class 이름을 문자열 그대로 둬야 Tailwind가 소스에서 찾아 CSS를 만든다
  protected readonly categories = [
    'bg-cat-coral',
    'bg-cat-rose',
    'bg-cat-orchid',
    'bg-cat-violet',
    'bg-cat-indigo',
    'bg-cat-blue',
    'bg-cat-green',
    'bg-cat-lime',
  ];
}
