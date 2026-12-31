/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "Luminous ionized gas clouds and delicate stardust filaments drift across an infinite cosmic expanse.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.2, "MIN": 0.8, "MAX": 6.0 }, { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 1.3, "MIN": 0.4, "MAX": 2.5 }, { "NAME": "uStarfield", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
vec2 hash2(vec2 p) { p = vec2(dot(p, vec2(127.1, 311.7)), dot(p, vec2(269.5, 183.3))); return -1.0 + 2.0 * fract(sin(p) * 43758.5453123); }
float noise(vec2 p) { vec2 i = floor(p), f = fract(p); vec2 u = f * f * (3.0 - 2.0 * f); return mix(mix(dot(hash2(i + vec2(0.0, 0.0)), f - vec2(0.0, 0.0)), dot(hash2(i + vec2(1.0, 0.0)), f - vec2(1.0, 0.0)), u.x), mix(dot(hash2(i + vec2(0.0, 1.0)), f - vec2(0.0, 1.0)), dot(hash2(i + vec2(1.0, 1.0)), f - vec2(1.0, 1.0)), u.x), u.y); }
float fbm(vec2 p) { float v = 0.0, a = 0.5; mat2 rot = mat2(cos(0.5), sin(0.5), -sin(0.5), cos(0.5)); for (int i = 0; i < 4; ++i) { v += a * noise(p); p = rot * p * 2.0; a *= 0.5; } return v; }
vec3 palette(float t) { vec3 a = vec3(0.2, 0.1, 0.4), b = vec3(0.5, 0.4, 0.5), c = vec3(1.0, 1.0, 1.0), d = vec3(0.0, 0.33, 0.67); return a + b * cos(6.28318 * (c * t + d)); }
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float lp = mod(TIME * uSpeed, 8.0) / 8.0;
  float t = lp * 6.2831853;
  vec2 p = uv * uScale + vec2(sin(t * 0.5), cos(t * 0.3)) * 0.2;
  float n1 = fbm(p);
  float n2 = fbm(p * 1.5 - vec2(t * 0.1));
  float filament = pow(1.0 - abs(n2), 3.0) * uDensity;
  float audioBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  vec3 col = palette(n1 + filament * 0.5 + audioBoost * 0.2);
  col *= filament;
  vec2 st_id = floor(uv * 120.0);
  float star = pow(fract(sin(dot(st_id, vec2(12.9898, 78.233))) * 43758.5453), 20.0) * uStarfield;
  col += vec3(star);
  col = col / (1.0 + col);
  gl_FragColor = vec4(col, 1.0);
}
