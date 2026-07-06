import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ModalPhanMemComponent } from './modal-phan-mem.component';
import { BusyModule } from 'angular2-busy';
import { FormsModule } from '@angular/forms';
import { FocusModule } from '../../../core/common/forcus.module';
import { ModalModule } from 'ngx-bootstrap/modal';
import { AngularDraggableModule } from 'angular2-draggable';

@NgModule({
  imports: [
    CommonModule,
    BusyModule,
    FormsModule,
    FocusModule,
    ModalModule.forRoot(),
    AngularDraggableModule
  ],
  declarations: [ModalPhanMemComponent],
  exports: [ModalPhanMemComponent]
})
export class ModalPhanMemModule { }
