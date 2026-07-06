import { ModalPhanMemModule } from "./../../shared/system/modal-phan-mem/modal-phan-mem.module";
import { PhanmemComponent } from "./phanmem/phanmem.component";
import { NgModule, LOCALE_ID } from "@angular/core";
import localeGB from "@angular/common/locales/vi";
import { CommonModule, registerLocaleData } from "@angular/common";
import { FormsModule } from "@angular/forms";
import { SystemRouter } from "./system.router";
import { FunctionComponent } from "./function/function.component";
import { AngularDraggableModule } from "angular2-draggable";
import { BusyModule } from "angular2-busy";
import { DataService } from "../../core/services/data.service";
import { NotificationService } from "../../core/services/notification.service";
import { ModalModule } from "ngx-bootstrap/modal";
import { PaginationModule } from "ngx-bootstrap/pagination";
import { UploadService } from "../../core/services/upload.service";
import { FocusModule } from "../../core/common/forcus.module";
import { RoleComponent } from "./role/role.component";
import { UserComponent } from "./user/user.component";
import { NgSelect2Module } from "ng-select2";
import { ColorPickerModule } from "ngx-color-picker";
import { TypeaheadModule } from "ngx-bootstrap/typeahead";
import { SettingComponent } from "./setting/setting.component";
import { ActivityComponent } from "./activity/activity.component";
import { ErrorComponent } from "./error/error.component";
import { TaikhoanComponent } from "./taikhoan/taikhoan.component";
import { NKDatetimeModule } from "ng2-datetime/src/ng2-datetime/ng2-datetime.module";
import { YeucauphanmemComponent } from "./yeucauphanmem/yeucauphanmem.component";
import { SystemhistoryComponent } from "./systemhistory/systemhistory.component";
import { TabsModule } from "ngx-bootstrap/tabs";
import { DMTinhComponent } from "./dmtinh/dmtinh.component";
import { DMKhuVucComponent } from "./dmkhuvuc/dmkhuvuc.component";
import { GiaidoanduanComponent } from "./giaidoanduan/giaidoanduan.component";
import { BsDropdownModule } from "ngx-bootstrap";
import { CauhinhsiteComponent } from './cauhinhsite/cauhinhsite.component';
import { CKEditorModule } from "ng2-ckeditor";
import { TencongviecComponent } from './tencongviec/tencongviec.component';
import { TunhaycamComponent } from './tunhaycam/tunhaycam.component';
import { LinhvuchoatdongComponent } from './linhvuchoatdong/linhvuchoatdong.component';

registerLocaleData(localeGB);

@NgModule({
  imports: [
    CommonModule,
    FormsModule,
    SystemRouter,
    AngularDraggableModule,
    BusyModule,
    ModalModule.forRoot(),
    FocusModule,
    NgSelect2Module,
    ColorPickerModule,
    PaginationModule.forRoot(),
    TypeaheadModule.forRoot(),
    NKDatetimeModule,
    ModalPhanMemModule,
    TabsModule,
    BsDropdownModule.forRoot(),
    CKEditorModule
  ],
  declarations: [
    DMTinhComponent,
    DMKhuVucComponent,
    FunctionComponent,
    RoleComponent,
    UserComponent,
    SettingComponent,
    ActivityComponent,
    ErrorComponent,
    TaikhoanComponent,
    PhanmemComponent,
    YeucauphanmemComponent,
    SystemhistoryComponent,
    CauhinhsiteComponent,
    GiaidoanduanComponent,
    DMKhuVucComponent,
    TencongviecComponent,
    TunhaycamComponent,
    LinhvuchoatdongComponent
  ],
  providers: [
    DataService,
    NotificationService,
    UploadService,
    {
      provide: LOCALE_ID,
      useValue: "vi_VN",
    },
  ],
})
export class SystemModule { }
