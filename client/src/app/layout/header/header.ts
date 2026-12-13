import { Component } from '@angular/core';
import { MatBadge } from '@angular/material/badge';
import { MatIconModule } from '@angular/material/icon';
import { MatButton } from '@angular/material/button';

@Component({
  imports: [MatBadge, MatIconModule, MatButton],
  selector: 'app-header',
  styleUrl: './header.css',
  templateUrl: './header.html',
})
export class Header {}
