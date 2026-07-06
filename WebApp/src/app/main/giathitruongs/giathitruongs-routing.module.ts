import { NgModule } from '@angular/core';
import { Routes, RouterModule } from '@angular/router';
import { GiathitruongcategoryComponent } from './giathitruongcategory/giathitruongcategory.component';
import { GiathitruonglistComponent } from './giathitruonglist/giathitruonglist.component';
import { GiathitruongtiepnhanComponent } from './giathitruongtiepnhan/giathitruongtiepnhan.component';

const routes: Routes = [
  { path: '', redirectTo: 'giathitruonglist' },
  { path: 'giathitruonglist', component: GiathitruonglistComponent },
  { path: 'giathitruongcategory', component: GiathitruongcategoryComponent },
  { path: 'giathitruongtiepnhan', component: GiathitruongtiepnhanComponent }
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class GiathitruongsRoutingModule { }
