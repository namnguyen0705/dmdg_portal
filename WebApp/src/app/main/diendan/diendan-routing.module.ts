import { NhomchudeComponent } from './nhomchude/nhomchude.component';
import { ChudeComponent } from './chude/chude.component';
import { BaivietdiendanComponent } from './baivietdiendan/baivietdiendan.component';
import { BinhluandiendanComponent } from './binhluandiendan/binhluandiendan.component';
import { NgModule } from '@angular/core';
import { Routes, RouterModule } from '@angular/router';

const routes: Routes = [
  { path: '', redirectTo: 'diendanbaiviet', pathMatch: 'full' },
  { path: 'diendanbaiviet', component: BaivietdiendanComponent },
  { path: 'binhluandiendan', component: BinhluandiendanComponent },
  { path: 'chude', component: ChudeComponent },
  { path: 'nhomchude', component: NhomchudeComponent }
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class DiendanRoutingModule { }
