import { FormsModule } from '@angular/forms';
import { BusyModule } from 'angular2-busy';
import { ModalModule } from 'ngx-bootstrap/modal';
import { PaginationModule } from 'ngx-bootstrap/pagination';
import { FocusModule } from '../../core/common/forcus.module';
import { NgSelect2Module } from 'ng-select2';
import { AngularDraggableModule } from 'angular2-draggable';
import { NKDatetimeModule } from 'ng2-datetime/ng2-datetime';
import { TabsModule } from 'ngx-bootstrap/tabs';
import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';

import { CKEditorModule } from "ng2-ckeditor";
import { ModalimageModule } from "../../shared/modalimage/modalimage.module";
import { UploadService } from "../../core/services/upload.service";

import { DiendanRoutingModule } from './diendan-routing.module';
import { NhomchudeComponent } from './nhomchude/nhomchude.component';
import { ChudeComponent } from './chude/chude.component';
import { BaivietdiendanComponent } from './baivietdiendan/baivietdiendan.component';
import { BinhluandiendanComponent } from './binhluandiendan/binhluandiendan.component';
@NgModule({
  imports: [
    CKEditorModule,
    ModalimageModule,
    CommonModule,
    DiendanRoutingModule,
    FormsModule,
    AngularDraggableModule,
    BusyModule,
    ModalModule.forRoot(),
    FocusModule,
    NgSelect2Module,
    TabsModule.forRoot(),
    PaginationModule.forRoot(),
    NKDatetimeModule
  ],
  declarations: [NhomchudeComponent, ChudeComponent, BaivietdiendanComponent, BinhluandiendanComponent],
  providers: [UploadService],
})
export class DiendanModule { }
