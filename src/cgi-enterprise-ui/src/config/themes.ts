// One entry per theme file in src/themes/. The id must match the
// data-theme="..." selector in that file.
export const THEMES = [
  { id: 'default', label: 'Default', mode: 'light' },
  { id: 'cgi', label: 'CGI', mode: 'light' },
  { id: 'cgi-dark', label: 'CGI Dark', mode: 'dark' },
  { id: 'midnight', label: 'Midnight', mode: 'dark' },
  { id: 'nimbus', label: 'Nimbus', mode: 'light' },
  { id: 'ocean', label: 'Ocean', mode: 'light' },
] as const

export type ThemeId = (typeof THEMES)[number]['id']

export const DEFAULT_THEME: ThemeId = 'default'

// localStorage key that remembers the user's choice between visits
export const THEME_STORAGE_KEY = 'cgi-theme'
