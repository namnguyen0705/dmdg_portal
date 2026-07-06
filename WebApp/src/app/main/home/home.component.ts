import {
  Component,
  OnDestroy,
  OnInit,
  ViewChild,
  ViewChildren,
} from "@angular/core";
import { DataService } from "../../core/services/data.service";
import { NotificationService } from "../../core/services/notification.service";
import { AuthenService } from "../../core/services/authen.service";
import { UtilityService } from "../../core/services/utility.service";
import { Subscription } from "rxjs";
import { SelectService } from "../../core/services/common/select.service";
import { ActivatedRoute, Router } from "@angular/router";

@Component({
  selector: "app-home",
  templateUrl: "./home.component.html",
  styleUrls: ["./home.component.css"],
})
export class HomeComponent implements OnInit {
  public busy: Subscription;
  public LuotTruyCap: any = {};

  constructor(
    private _dataService: DataService,
    private _notificationService: NotificationService,
    private _selectService: SelectService,
    private router: Router,
    public _authenService: AuthenService,
    private _utilityService: UtilityService
  ) {}
  public tinBaiChuaDuyet: number = 0;
  public binhLuanChuaDuyet: number = 0;
  public yKienDongGop: number = 0;
  public nSDLienHe: number = 0;
  public dangKyNhanTin: number = 0;
  public linkWeb: number = 0;
  public chuDeCanDuyet: number = 0;
  public vanBanChuaDuyet: number = 0;

  public dinhMuc: number = 0;
  public donGia: number = 0;
  public giaVatLieu: number = 0;
  public giaNhanCong: number = 0;
  public giaMayThiCong: number = 0;
  public chiSoGia: number = 0;
  public suatVonDauTu: number = 0;
  public hopDong: number = 0;
  public dinhMucChiPhi: number = 0;

  public dx_dinhMuc: number = 0;
  public dx_donGia: number = 0;
  public dx_giaVatLieu: number = 0;
  public dx_giaNhanCong: number = 0;
  public dx_giaMayThiCong: number = 0;
  public dx_chiSoGia: number = 0;
  public dx_suatVonDauTu: number = 0;
  public dx_hopDong: number = 0;
  public duAnCongTrinh: number = 0;

  public doanhNghiepGuiBaoGia: number = 0;
  public baiVietChuDe: number = 0;

  public contactView: any[];
  public feedBackView: any[];

  public tinTucViPham: number = 0;
  public binhLuanViPham: number = 0;
  public dienDanBaiVietViPham: number = 0;
  public dienDanBinhLuanViPham: number = 0;

  ngOnInit() {
    this._dataService.get("/api/function/getlisthierarchy").subscribe(
      (response: any[]) => {
        this.functions = [];
        this.functions = this.BuildTree(response).sort((n1, n2) => {
          if (n1.DisplayOrder > n2.DisplayOrder) return 1;
          else if (n1.DisplayOrder < n2.DisplayOrder) return -1;
          return 0;
        });
      },
      (error) => this._dataService.handleError(error)
    );
    this._dataService.get(`/api/dashboard/getall`).subscribe(
      (response: any) => {
        this.tinBaiChuaDuyet = response.TinBaiChuaDuyet;
        this.binhLuanChuaDuyet = response.BinhLuanChuaDuyet;
        this.yKienDongGop = response.YKienDongGop;
        this.nSDLienHe = response.NSDLienHe;
        this.dangKyNhanTin = response.DangKyNhanTin;
        this.linkWeb = response.LinkWeb;
        this.chuDeCanDuyet = response.ChuDeCanDuyet;
        this.vanBanChuaDuyet = response.VanBanChuaDuyet;

        this.dinhMuc = response.DinhMuc;
        this.donGia = response.DonGia;
        this.giaVatLieu = response.GiaVatLieu;
        this.giaNhanCong = response.GiaNhanCong;
        this.giaMayThiCong = response.GiaMayThiCong;
        this.chiSoGia = response.ChiSoGia;
        this.suatVonDauTu = response.SuatVonDauTu;
        this.hopDong = response.HopDong;
        this.dinhMucChiPhi = response.DinhMucChiPhi;

        this.dx_dinhMuc = response.DX_DinhMuc;
        this.dx_donGia = response.DX_DonGia;
        this.dx_giaVatLieu = response.DX_GiaVatLieu;
        this.dx_giaNhanCong = response.DX_GiaNhanCong;
        this.dx_giaMayThiCong = response.DX_GiaMayThiCong;
        this.dx_chiSoGia = response.DX_ChiSoGia;
        this.dx_suatVonDauTu = response.DX_SuatVonDauTu;
        this.dx_hopDong = response.DX_HopDong;
        this.duAnCongTrinh = response.DuAnCongTrinh;

        this.doanhNghiepGuiBaoGia = response.DoanhNghiepGuiBaoGia;
        this.baiVietChuDe = response.BaiVietChuDe;

        this.contactView = response.contactView;
        this.feedBackView = response.feedBackView;

        this.tinTucViPham = response.TinBaiViPham;
        this.binhLuanViPham = response.BinhLuanViPham;
        this.dienDanBaiVietViPham = response.DienDanBaiVietViPham;
        this.dienDanBinhLuanViPham = response.DienDanBinhLuanViPham;
      },
      (error) => this._dataService.handleError(error)
    );
    if (localStorage.getItem("trangthai") != null) {
      localStorage.removeItem("trangthai");
    }
    if (localStorage.getItem("congbo") != null) {
      localStorage.removeItem("congbo");
    }
    if (localStorage.getItem("thoigian") != null) {
      localStorage.removeItem("thoigian");
    }
  }
  functions: any[];
  functionsChild: any[];

  clickItem(uRL: any, filter: any) {
    localStorage.setItem("trangthai", "0");
    setTimeout(() => {
      let data = this.functions
        .filter((x) => x.IdFunction == filter)[0]
        .children.sort((n1, n2) => {
          if (n1.DisplayOrder > n2.DisplayOrder) return 1;
          else if (n1.DisplayOrder < n2.DisplayOrder) return -1;
          return 0;
        });
      this._selectService.notifyOther(data);
      this.router.navigate([uRL], { skipLocationChange: false });
    });
  }

  clickItemCongBo(uRL: any, filter: any) {
    localStorage.setItem("congbo", "0");
    this._dataService.get("/api/function/getlisthierarchy").subscribe(
      (response: any[]) => {
        this.functions = this.BuildTree(response).sort((n1, n2) => {
          if (n1.DisplayOrder > n2.DisplayOrder) return 1;
          else if (n1.DisplayOrder < n2.DisplayOrder) return -1;
          return 0;
        });
        setTimeout(() => {
          let u = this.functions.filter((x) => x.IdFunction == filter)[0];
          if (u != undefined) {
            this._selectService.notifyOther(u.children);
          }
          this.router.navigate([uRL], { skipLocationChange: false });
        }, 100);
      },
      (error) => this._dataService.handleError(error)
    );
  }

  public linkWebHetHan: any[];
  clickThoiGian(uRL: any, filter: any) {
    localStorage.setItem("thoigian", "1");
  }

  clickIsView(uRL: any, filter: any, id: number) {
    if (id == 1) {
      localStorage.setItem("isView", JSON.stringify(this.feedBackView));
    }
    if (id == 2) {
      localStorage.setItem("isView", JSON.stringify(this.contactView));
    }
    this._dataService.get("/api/function/getlisthierarchy").subscribe(
      (response: any[]) => {
        this.functions = this.BuildTree(response).sort((n1, n2) => {
          if (n1.DisplayOrder > n2.DisplayOrder) return 1;
          else if (n1.DisplayOrder < n2.DisplayOrder) return -1;
          return 0;
        });
        setTimeout(() => {
          let u = this.functions.filter((x) => x.IdFunction == filter)[0];
          if (u != undefined) this._selectService.notifyOther(u.children);
          this.router.navigate([uRL], { skipLocationChange: false });
        }, 100);
      },
      (error) => this._dataService.handleError(error)
    );
  }

  BuildTree = (arr: any[]): any[] => {
    let roots: any[] = [];
    roots = arr.filter((x) => x.ParentId == null);
    for (var i = 0; i < roots.length; i++) {
      this.Tree(arr, roots[i]);
    }
    return roots;
  };

  Tree(arr: any[], list: any) {
    let childs = arr.filter((x) => x.ParentId == list.IdFunction);
    list.children = childs;
    for (var i = 0; i < childs.length; i++) {
      this.Tree(arr, childs[i]);
    }
  }
}
