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
import { FocusModule } from "../../core/common/forcus.module";
import { ModalimageModule } from "../../shared/modalimage/modalimage.module";
import { DataService } from "../../core/services/data.service";
import { NotificationService } from "../../core/services/notification.service";
import { UploadService } from "../../core/services/upload.service";
import { CSDLCONGBORoutingModule } from "./csdl-congbo-routing.module";
import { DinhMucComponent } from "./dinh-muc/dinh-muc.component";
import { DonGiaComponent } from "./don-gia/don-gia.component";
import { GiaVatLieuComponent } from "./gia-vat-lieu/gia-vat-lieu.component";
import { GiaNhanCongComponent } from "./gia-nhan-cong/gia-nhan-cong.component";
import { GiaMayThiCongComponent } from "./gia-may-thi-cong/gia-may-thi-cong.component";
import { ChiSoGiaComponent } from "./chi-so-gia/chi-so-gia.component";
import { SuatVonDauTuComponent } from "./suat-von-dau-tu/suat-von-dau-tu.component";
import { QuanlyhopdongComponent } from "./quanlyhopdong/quanlyhopdong.component";
import { DinhmucchiphiComponent } from "./dinhmucchiphi/dinhmucchiphi.component";
import { BsDropdownModule } from "ngx-bootstrap";
import { TypeaheadModule } from "ngx-bootstrap/typeahead";

@NgModule({
  imports: [
    CommonModule,
    CSDLCONGBORoutingModule,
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
    TypeaheadModule.forRoot(),
  ],
  declarations: [
    DinhMucComponent,
    DonGiaComponent,
    GiaVatLieuComponent,
    GiaNhanCongComponent,
    GiaMayThiCongComponent,
    ChiSoGiaComponent,
    SuatVonDauTuComponent,
    QuanlyhopdongComponent,
    DinhmucchiphiComponent,
  ],
  providers: [DataService, NotificationService, UploadService],
})
export class CSDLCONGBOModule {}
