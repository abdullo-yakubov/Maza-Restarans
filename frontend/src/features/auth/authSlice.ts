import { createSlice, type PayloadAction } from '@reduxjs/toolkit';

export interface AuthUser {
  id: string;
  nickname: string;
  level: number;
  locale: string;
  isNew: boolean;
}

export type AuthStatus = 'idle' | 'authenticated' | 'unauthenticated';

interface AuthState {
  user: AuthUser | null;
  accessToken: string | null;
  status: AuthStatus;
  isAuthenticated: boolean;
}

const initialState: AuthState = {
  user: null,
  accessToken: null,
  status: 'idle',
  isAuthenticated: false,
};

const authSlice = createSlice({
  name: 'auth',
  initialState,
  reducers: {
    credentialsReceived(state, action: PayloadAction<{ accessToken: string; user: AuthUser }>) {
      state.accessToken = action.payload.accessToken;
      state.user = action.payload.user;
      state.status = 'authenticated';
      state.isAuthenticated = true;
    },
    accessTokenRefreshed(state, action: PayloadAction<{ accessToken: string; user?: AuthUser }>) {
      state.accessToken = action.payload.accessToken;
      if (action.payload.user) {
        state.user = action.payload.user;
      }
      state.status = 'authenticated';
      state.isAuthenticated = true;
    },
    loggedOut(state) {
      state.accessToken = null;
      state.user = null;
      state.status = 'unauthenticated';
      state.isAuthenticated = false;
    },
  },
});

export const { credentialsReceived, accessTokenRefreshed, loggedOut } = authSlice.actions;
export default authSlice.reducer;
