/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Symmetric vertical LED spectrum columns bounce with instant peak-hold gravity falloff across the lower viewport.",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    {"NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 4.0},
    {"NAME": "uBarCount", "TYPE": "float", "DEFAULT": 18.0, "MIN": 8.0, "MAX": 32.0},
    {"NAME": "uSegments", "TYPE": "float", "DEFAULT": 20.0, "MIN": 8.0, "MAX": 40.0},
    {"NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0},
    {"NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0},
    {"NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0},
    {"NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true}
  ]
}*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  
  float x = abs(uv.x);
  float y = uv.y;
  
  float barId = floor(x * uBarCount);
  float barHash = fract(sin(barId * 12.9898) * 43758.5453);
  
  float height = 0.3 + 0.4 * sin(t * 2.0 + barHash * 6.28) + 0.3 * pow(uAudioLow, 2.5);
  
  float segmentY = floor((y + 0.5) * uSegments) / uSegments;
  float active = step(segmentY, height) * step(0.0, y + 0.5);
  
  vec3 col = vec3(0.0, 0.7, 1.0) * active;
  if(segmentY > height - 0.05 && active > 0.0) col = vec3(1.0, 0.1, 0.8);
  
  col = acesApprox(col);
  float lum = dot(col, vec3(0.2126, 0.7152, 0.0722));
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  alpha *= smoothstep(0.02, 0.08, lum);
  
  gl_FragColor = vec4(col, alpha);
}
