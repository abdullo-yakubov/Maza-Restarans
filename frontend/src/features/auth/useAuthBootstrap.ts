import { useEffect } from 'react';
import { useDispatch, useSelector, useStore } from 'react-redux';
import type { RootState } from '../../app/store';
import { useRefreshMutation } from './authApi';
import { accessTokenRefreshed, loggedOut } from './authSlice';

// Runs once at the app root so any page (not just RequireAuth-gated ones) can react to
// session state after a hard navigation/reload, where the in-memory access token is lost
// but a valid httpOnly refresh cookie may still exist.
export function useAuthBootstrap() {
  const status = useSelector((s: RootState) => s.auth.status);
  const [refresh] = useRefreshMutation();
  const dispatch = useDispatch();
  const store = useStore<RootState>();

  useEffect(() => {
    if (status !== 'idle') return;
    refresh()
      .unwrap()
      .then((data) => {
        // Only apply if nothing else (e.g. a login that happened while this request was
        // in flight) has already moved auth state away from 'idle' — otherwise this stale
        // background refresh could clobber a freshly established session or vice versa.
        if (store.getState().auth.status === 'idle') {
          dispatch(accessTokenRefreshed({ accessToken: data.accessToken, user: data.user }));
        }
      })
      .catch(() => {
        if (store.getState().auth.status === 'idle') {
          dispatch(loggedOut());
        }
      });
  }, [status, refresh, dispatch, store]);
}
