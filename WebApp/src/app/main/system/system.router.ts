import { LinhvuchoatdongComponent } from "./linhvuchoatdong/linhvuchoatdong.component";
import { Routes, RouterModule } from "@angular/router";
import { FunctionComponent } from "./function/function.component";
import { RoleComponent } from "./role/role.component";
import { UserComponent } from "./user/user.component";
import { SettingComponent } from "./setting/setting.component";
import { ActivityComponent } from "./activity/activity.component";
import { ErrorComponent } from "./error/error.component";
import { TaikhoanComponent } from "./taikhoan/taikhoan.component";
import { YeucauphanmemComponent } from "./yeucauphanmem/yeucauphanmem.component";
import { SystemhistoryComponent } from "./systemhistory/systemhistory.component";
import { DMTinhComponent } from "./dmtinh/dmtinh.component";
import { CauhinhsiteComponent } from "./cauhinhsite/cauhinhsite.component";
import { DMKhuVucComponent } from "./dmkhuvuc/dmkhuvuc.component";
import { TencongviecComponent } from "./tencongviec/tencongviec.component";
import { TunhaycamComponent } from "./tunhaycam/tunhaycam.component";
import { GiaidoanduanComponent } from "./giaidoanduan/giaidoanduan.component";
import { PhanmemComponent } from "./phanmem/phanmem.component";

const routes: Routes = [
  { path: "", redirectTo: "phanmem", pathMatch: "full" },
  { path: "function", component: FunctionComponent },
  { path: "role", component: RoleComponent },
  { path: "user", component: UserComponent },
  { path: "setting", component: SettingComponent },
  { path: "activity", component: ActivityComponent },
  { path: "error", component: ErrorComponent },
  { path: "taikhoan", component: TaikhoanComponent },
  { path: "phanmem", component: PhanmemComponent },
  { path: "yeucauphanmem", component: YeucauphanmemComponent },
  { path: "systemhistory", component: SystemhistoryComponent },
  { path: "danhmuctinh", component: DMTinhComponent },
  { path: "danhmuckhuvuc", component: DMKhuVucComponent },
  { path: "giaidoanduan", component: GiaidoanduanComponent },
  { path: "cauhinhsite", component: CauhinhsiteComponent },
  { path: "tencongviec", component: TencongviecComponent },
  { path: "tunhaycam", component: TunhaycamComponent },
  { path: "linhvuchoatdong", component: LinhvuchoatdongComponent },
];
export const SystemRouter = RouterModule.forChild(routes);
