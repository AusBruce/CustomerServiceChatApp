import { inject } from '@angular/core';
import { CanActivateFn } from '@angular/router';
import { AccountService } from '../_services/account.service';
import { Notifications } from '../notifications';

export const authGuard: CanActivateFn = (route, state) => {

  const accountService = inject(AccountService);
  const notifications = inject(Notifications);


  if(accountService.currentUser()){
    return true;
  }else{
    notifications.error('You shall not pass!');
  }
  return false;
};
