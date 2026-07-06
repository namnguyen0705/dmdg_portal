import { Injectable, Inject } from "@angular/core";
import { Subject } from "rxjs/Subject";
import { Observable } from "rxjs/Rx";
@Injectable()
export class SelectService {
  private notify = new Subject<any[]>();
  notifyObservable$ = this.notify.asObservable();

  private _coSo = new Subject<string>();
  coSo$ = this._coSo.asObservable();

  private _thongBao = new Subject<any>();
  thongBao$ = this._thongBao.asObservable();

  private _linkHetHan = new Subject<any[]>();
  linkHetHan$ = this._linkHetHan.asObservable();

  private notifyHome = new Subject<any[]>();
  notifyHomes$ = this.notifyHome.asObservable();

  public notifyOther(data: any[]) {
    if (data) {
      this.notify.next(data);
    }
  }

  public CoSo(data: string) {
    if (data) {
      this._coSo.next(data);
    }
  }

  public ThongBao(date: any) {
    if (date) {
      this._thongBao.next(date);
    }
  }

  public LinkHetHan(data: any[]) {
    if (data) {
      this._linkHetHan.next(data);
    }
  }

  public notifyHomes(data: any[]) {
    if (data) {
      this.notifyHome.next(data);
    }
  }
}
