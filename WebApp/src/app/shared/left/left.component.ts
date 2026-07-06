import { Component, OnInit, OnDestroy } from "@angular/core";
import { DataService } from "./../../core/services/data.service";
import { SelectService } from "../../core/services/common/select.service";
import {
  Router,
  ActivatedRoute,
  NavigationStart,
  NavigationEnd,
} from "@angular/router";
import { SystemConstants } from "../../core/common/system.constants";
import { filter } from "rxjs/operators";

@Component({
  selector: "app-left",
  templateUrl: "./left.component.html",
  styleUrls: ["./left.component.css"],
})
export class LeftComponent implements OnInit {
  public functions: any[];
  arrowIcon: boolean = false;
  constructor(
    private _dataService: DataService,
    private _selectService: SelectService,
    private route: Router,
    private activatedRoute: ActivatedRoute
  ) {}
  private previousUrl: string;
  private currentUrl: string;
  ngOnInit() {
    // this._selectService.notifyObservable$.subscribe((res) => {
    //   console.log(res);
    //   this.functions = res.sort((n1, n2) => {
    //     if (n1.DisplayOrder > n2.DisplayOrder) return 1;
    //     else if (n1.DisplayOrder < n2.DisplayOrder) return -1;
    //     return 0;
    //   });
    //   this.functions.forEach((item) => {
    //     item.children = item.children.sort((n1, n2) => {
    //       if (n1.DisplayOrder > n2.DisplayOrder) return 1;
    //       else if (n1.DisplayOrder < n2.DisplayOrder) return -1;
    //       return 0;
    //     });
    //     item.active = this.isRouteActice(item.Url);
    //   });
    // });
    this.currentUrl = this.route.url;
    this.route.events.subscribe((url) => {
      if (url instanceof NavigationEnd) {
        this.previousUrl = this.currentUrl;
        this.currentUrl = url.urlAfterRedirects;
        let sPrev = this.previousUrl.split("/");
        let sCurr = this.currentUrl.split("/");
        if (sPrev[1] + sPrev[2] != sCurr[1] + sCurr[2]) this.loadMenuP(url.url);
      }
    });
    this.loadMenuP(this.route.url);
  }

  isRouteActice(url: string) {
    return this.route.url.indexOf(url) > -1;
  }
  // private loadMenu(url: any) {
  //   this._dataService.get("/api/function/getlisthierarchy").subscribe(
  //     (response: any[]) => {
  //       this.functions = this.BuildTree(response).sort((n1, n2) => {
  //         if (n1.DisplayOrder > n2.DisplayOrder) return 1;
  //         else if (n1.DisplayOrder < n2.DisplayOrder) return -1;
  //         return 0;
  //       });
  //     },
  //     (error) => this._dataService.handleError(error)
  //   );
  // }

  private loadMenuP(url: any) {
    let path = url.replace("/", ",");
    this._dataService.get("/api/function/getallbyurl?path=" + path).subscribe(
      (response: any) => {
        if (response.parent != "") {
          this.functions = this.BuildTree(response.data, response.parent).sort(
            (n1, n2) => {
              if (n1.DisplayOrder > n2.DisplayOrder) return 1;
              else if (n1.DisplayOrder < n2.DisplayOrder) return -1;
              return 0;
            }
          );
        }
      },
      (error) => this._dataService.handleError(error)
    );
  }

  BuildTree = (arr: any[], url: any): any[] => {
    let roots: any[] = [];
    roots = arr.filter((x) => x.ParentId == url);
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
