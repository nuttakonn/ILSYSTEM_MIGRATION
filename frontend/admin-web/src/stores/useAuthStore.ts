import { create } from 'zustand';

interface User {
  id: string;
  username: string;
  branchId: string;
  roles: string[];
}

interface AuthState {
  isAuthenticated: boolean;
  user: User | null;
  accessToken: string | null;
  login: (token: string, user: User) => void;
  logout: () => void;
  setAccessToken: (token: string) => void;
}

export const useAuthStore = create<AuthState>((set) => ({
  isAuthenticated: false,
  user: null,
  accessToken: null,
  login: (token, user) => set({ isAuthenticated: true, accessToken: token, user }),
  logout: () => set({ isAuthenticated: false, accessToken: null, user: null }),
  setAccessToken: (token) => set({ accessToken: token }),
}));
