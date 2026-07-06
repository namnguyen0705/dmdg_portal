import { AuthenService } from './../core/services/authen.service';
import { Routes, RouterModule } from '@angular/router';
import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { WelcomeComponent } from './welcome.component';

export const routes: Routes = [
  { path: '', component: WelcomeComponent },
]

@NgModule({
  imports: [
    CommonModule,
    RouterModule.forChild(routes)
  ],
  providers: [AuthenService],
  declarations: [WelcomeComponent]
})
export class WelcomeModule { }
