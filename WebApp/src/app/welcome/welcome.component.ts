import { Router } from '@angular/router';
import { UrlConstants } from './../core/common/url.constants';
import { AuthenService } from './../core/services/authen.service';
import { Component, OnInit } from '@angular/core';

@Component({
  selector: 'app-welcome',
  templateUrl: './welcome.component.html',
  styleUrls: ['./welcome.component.css']
})
export class WelcomeComponent implements OnInit {

  constructor(private authenService: AuthenService, private router: Router) { }

  ngOnInit() {
    var token = this.authenService.getLoggedInUser();
    if (token != null) {
      this.router.navigate([UrlConstants.MAIN]);
    }
    else {
      this.router.navigate([UrlConstants.LOGIN]);
    }
  }

}
