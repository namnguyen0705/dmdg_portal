import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ModalimageComponent } from './modalimage.component';
import { FormsModule } from '@angular/forms';
import { BusyModule } from 'angular2-busy';
import { FocusModule } from '../../core/common/forcus.module';
import { ModalModule } from 'ngx-bootstrap/modal';
import { AngularDraggableModule } from 'angular2-draggable';
import { TreeModule } from 'angular-tree-component';
import { FileUploadModule } from 'ng2-file-upload';
import { PaginationModule } from 'ngx-bootstrap/pagination';

@NgModule({
  imports: [
    CommonModule,
    FormsModule,
    AngularDraggableModule,
    BusyModule,
    ModalModule.forRoot(),
    FocusModule,
    TreeModule.forRoot(),
    FileUploadModule,
    PaginationModule.forRoot()
  ],
  declarations: [ModalimageComponent],
  exports: [ModalimageComponent]
})
export class ModalimageModule { }
