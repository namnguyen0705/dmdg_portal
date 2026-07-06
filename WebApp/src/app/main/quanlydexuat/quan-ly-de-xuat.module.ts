import { NgModule } from "@angular/core";
import { CommonModule } from "@angular/common";
import { FormsModule } from "@angular/forms";
import { BusyModule } from "angular2-busy";
import { ModalModule } from "ngx-bootstrap/modal";
import { PaginationModule } from "ngx-bootstrap/pagination";
import { NgSelect2Module } from "ng-select2";
import { AngularDraggableModule } from "angular2-draggable";
import { NKDatetimeModule } from "ng2-datetime/ng2-datetime";
import { TextMaskModule } from "angular2-text-mask";
import { TabsModule } from "ngx-bootstrap/tabs";
import { CKEditorModule } from "ng2-ckeditor";
import { QuanLyDeXuatRoutingModule } from "./quanlydexuat-routing.module";
import { FocusModule } from "../../core/common/forcus.module";
import { ModalimageModule } from "../../shared/modalimage/modalimage.module";
import { DeXuatDinhMucComponent } from "./dinhmuc/de-xuat-dinh-muc.component";
import { DataService } from "../../core/services/data.service";
import { NotificationService } from "../../core/services/notification.service";
import { UploadService } from "../../core/services/upload.service";
import { DeXuatComponent } from "./de-xuat/de-xuat.component";
import { BsDropdownModule } from "ngx-bootstrap";
import { DuancongtrinhComponent } from './duan/duan.component';
import { QuanlyfilemauComponent } from './quanlyfilemau/quanlyfilemau.component';
import { DonGiaComponent } from './don-gia/don-gia.component';
import { GiaVatLieuComponent } from './gia-vat-lieu/gia-vat-lieu.component';
import { ChiSoGiaComponent } from './chi-so-gia/chi-so-gia.component';
import { GiaMayThiCongComponent } from './gia-may-thi-cong/gia-may-thi-cong.component';
import { GiaNhanCongComponent } from './gia-nhan-cong/gia-nhan-cong.component';
import { SuatVonDauTuComponent } from './suat-von-dau-tu/suat-von-dau-tu.component';
import { QuanLyHopDongComponent } from './quan-ly-hop-dong/quan-ly-hop-dong.component';
@NgModule({
  imports: [
    CommonModule,
    QuanLyDeXuatRoutingModule,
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
    ModalimageModule,
    BsDropdownModule.forRoot(),
  ],
  declarations: [DeXuatDinhMucComponent, DeXuatComponent, DuancongtrinhComponent, QuanlyfilemauComponent, DonGiaComponent, GiaVatLieuComponent, ChiSoGiaComponent, GiaMayThiCongComponent, GiaNhanCongComponent, SuatVonDauTuComponent, QuanLyHopDongComponent],
  providers: [DataService, NotificationService, UploadService],
})
export class QuanLyDeXuatModule { }
