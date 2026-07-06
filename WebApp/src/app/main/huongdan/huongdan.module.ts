import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';

import { HuongdanRoutingModule } from './huongdan-routing.module';
import { DanhmuchuongdanComponent } from './danhmuchuongdan/danhmuchuongdan.component';
import { HuongdanComponent } from './huongdan/huongdan.component';
import { FormsModule } from '@angular/forms';
import { BusyModule } from 'angular2-busy';
import { ModalModule } from 'ngx-bootstrap/modal';
import { PaginationModule } from 'ngx-bootstrap/pagination';
import { FocusModule } from '../../core/common/forcus.module';
import { NgSelect2Module } from 'ng-select2';
import { AngularDraggableModule } from 'angular2-draggable';
import { NKDatetimeModule } from 'ng2-datetime/ng2-datetime';
import { TextMaskModule } from 'angular2-text-mask';
import { TabsModule } from 'ngx-bootstrap/tabs';
import { CKEditorModule } from 'ng2-ckeditor';
import { ModalimageModule } from '../../shared/modalimage/modalimage.module';
import { UploadService } from '../../core/services/upload.service';
import { NotificationService } from '../../core/services/notification.service';
import { DataService } from '../../core/services/data.service';

@NgModule({
  imports: [
    CommonModule,
    HuongdanRoutingModule,
    FormsModule,
    AngularDraggableModule,
    BusyModule,
    ModalModule.forRoot(),
    FocusModule,
    NgSelect2Module,
    PaginationModule.forRoot(),
    NKDatetimeModule,
    TextMaskModule,
    CKEditorModule,
    TabsModule.forRoot(),
    ModalimageModule
  ],
  declarations: [DanhmuchuongdanComponent, HuongdanComponent],
  providers: [DataService, NotificationService, UploadService]
})
export class HuongdanModule { }
