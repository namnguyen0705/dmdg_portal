import { DinhmucchiphiComponent } from "./dinhmucchiphi/dinhmucchiphi.component";
import { QuanlyhopdongComponent } from "./quanlyhopdong/quanlyhopdong.component";
import { NgModule } from "@angular/core";
import { Routes, RouterModule } from "@angular/router";
import { DinhMucComponent } from "./dinh-muc/dinh-muc.component";
import { ChiSoGiaComponent } from "./chi-so-gia/chi-so-gia.component";
import { DonGiaComponent } from "./don-gia/don-gia.component";
import { GiaVatLieuComponent } from "./gia-vat-lieu/gia-vat-lieu.component";
import { GiaMayThiCongComponent } from "./gia-may-thi-cong/gia-may-thi-cong.component";
import { GiaNhanCongComponent } from "./gia-nhan-cong/gia-nhan-cong.component";
import { SuatVonDauTuComponent } from "./suat-von-dau-tu/suat-von-dau-tu.component";

const routes: Routes = [
  { path: "", redirectTo: "dm" },
  { path: "dm", component: DinhMucComponent },
  { path: "dg", component: DonGiaComponent },
  { path: "gvl", component: GiaVatLieuComponent },
  { path: "GVL", component: GiaVatLieuComponent },
  { path: "csgxd", component: ChiSoGiaComponent },
  { path: "gcm", component: GiaMayThiCongComponent },
  { path: "gnc", component: GiaNhanCongComponent },
  { path: "hdxd", component: QuanlyhopdongComponent },
  { path: "svdt", component: SuatVonDauTuComponent },
  { path: "hopdongxaydung", component: QuanlyhopdongComponent },
  { path: "dinhmucchiphi", component: DinhmucchiphiComponent },
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule],
})
export class CSDLCONGBORoutingModule {}
