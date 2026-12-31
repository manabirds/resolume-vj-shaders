/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Microscopic standing-wave nodal filaments vibrate along high-frequency grid intersections on a pitch-black stage field.",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    {"NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 3.0},
    {"NAME": "uModeN", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 12.0},
    {"NAME": "uModeM", "TYPE": "float", "DEFAULT": 5.0, "MIN": 1.0, "MAX": 12.0},
    {"NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 3.0},
    {"NAME": "uLineWidth", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.005, "MAX": 0.1},
    {"NAME": "uAudioSub", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0}
  ]
}*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv *= uScale;
  
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  float audioMod = pow(clamp(uAudioSub, 0.0, 1.0), 2.5);
  
  float n = uModeN + floor(audioMod * 2.0);
  float m = uModeM;
  
  float x = uv.x * 3.14159265;
  float y = uv.y * 3.14159265;
  
  float f = cos(n * x) * cos(m * y) - cos(m * x) * cos(n * y + t);
  float grad = length(vec2(-n * sin(n*x)*cos(m*y) + m*sin(m*x)*cos(n*y), -m * cos(n*x)*sin(m*y) + n*cos(m*x)*sin(n*y)));
  float filament = abs(f) / max(grad, 0.0001);
  
  float intensity = smoothstep(uLineWidth, 0.001, filament);
  
  vec3 col = vec3(0.1, 0.8, 1.0) * intensity + vec3(0.8, 0.2, 0.9) * intensity * 0.5;
  col = acesApprox(col);
  
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  alpha *= smoothstep(0.02, 0.08, dot(col, vec3(0.2126, 0.7152, 0.0722)));
  
  gl_FragColor = vec4(col, alpha);
}
