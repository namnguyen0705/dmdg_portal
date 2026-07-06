import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ModalvideoComponent } from './modalvideo.component';
import { FormsModule } from '@angular/forms';
import { BusyModule } from 'angular2-busy';
import { FocusModule } from '../../core/common/forcus.module';
import { ModalModule } from 'ngx-bootstrap/modal';
import { AngularDraggableModule } from 'angular2-draggable';
import { FileUploadModule } from 'ng2-file-upload';
import { NgSelect2Module } from "ng-select2";

@NgModule({
  imports: [
    CommonModule,
    FormsModule,
    AngularDraggableModule,
    BusyModule,
    ModalModule.forRoot(),
    FocusModule,
    FileUploadModule,
    NgSelect2Module
  ],
  declarations: [ModalvideoComponent],
  exports: [ModalvideoComponent]
})
export class ModalvideoModule { }
