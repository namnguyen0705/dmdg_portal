import { NgModule } from '@angular/core';
import { Routes, RouterModule } from '@angular/router';
import { HuongdanComponent } from './huongdan/huongdan.component';
import { DanhmuchuongdanComponent } from './danhmuchuongdan/danhmuchuongdan.component';

const routes: Routes = [
  { path: '', redirectTo: 'huongdan' },
  { path: 'huongdan', component: HuongdanComponent },
  { path: 'danhmuchuongdan', component: DanhmuchuongdanComponent }
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class HuongdanRoutingModule { }
