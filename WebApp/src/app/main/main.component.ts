import { Component, OnInit } from '@angular/core';
import { NavigationEnd, Router } from '@angular/router';
import { filter } from 'rxjs/operators';

@Component({
  selector: 'app-main',
  templateUrl: './main.component.html',
  styleUrls: ['./main.component.css']
})
export class MainComponent implements OnInit {

  constructor(private router: Router) { }
  public isShowLeft: boolean = true;
  ngOnInit() {
    let body = document.getElementsByTagName('body')[0];
    body.classList.add("sidebar-mini");
    body.classList.add("wysihtml5-supported");
    body.classList.add("skin-blue-light");
    body.classList.add("fixed");
    body.classList.remove("hold-transition");
    body.classList.remove("login-page");
    // AdminLTE.init();

    if (this.router.url.indexOf('/main/home') > -1) {
      this.isShowLeft = false;
    }
    else {
      this.isShowLeft = true;
    }

    this.router.events.pipe(filter(event => event instanceof NavigationEnd))
      .subscribe(event => {
        var uRL = (event as NavigationEnd).url
        if (uRL.indexOf('/main/home') > -1) {
          this.isShowLeft = false;
        }
        else {
          this.isShowLeft = true;
        }
      });
  }

}
