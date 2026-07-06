import { QuanlyfilemauComponent } from "./quanlyfilemau/quanlyfilemau.component";
import { NgModule } from "@angular/core";
import { Routes, RouterModule } from "@angular/router";
import { DeXuatDinhMucComponent } from "./dinhmuc/de-xuat-dinh-muc.component";
import { DeXuatComponent } from "./de-xuat/de-xuat.component";
import { DuancongtrinhComponent } from "./duan/duan.component";
import { DonGiaComponent } from "./don-gia/don-gia.component";
import { GiaVatLieuComponent } from "./gia-vat-lieu/gia-vat-lieu.component";
import { ChiSoGiaComponent } from "./chi-so-gia/chi-so-gia.component";
import { GiaMayThiCongComponent } from "./gia-may-thi-cong/gia-may-thi-cong.component";
import { GiaNhanCongComponent } from "./gia-nhan-cong/gia-nhan-cong.component";
import { SuatVonDauTuComponent } from "./suat-von-dau-tu/suat-von-dau-tu.component";
import { QuanLyHopDongComponent } from "./quan-ly-hop-dong/quan-ly-hop-dong.component";
const routes: Routes = [
  { path: "", redirectTo: "dm" },
  { path: "dm", component: DeXuatDinhMucComponent },
  { path: "dg", component: DonGiaComponent },
  { path: "gvl", component: GiaVatLieuComponent },
  { path: "csg", component: ChiSoGiaComponent },
  { path: "gcm", component: GiaMayThiCongComponent },
  { path: "gnc", component: GiaNhanCongComponent },
  { path: "hdxd", component: QuanLyHopDongComponent },
  { path: "svdt", component: SuatVonDauTuComponent },
  { path: "duan", component: DuancongtrinhComponent },
  { path: "quanlyfilemau", component: QuanlyfilemauComponent },
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule],
})
export class QuanLyDeXuatRoutingModule {}
