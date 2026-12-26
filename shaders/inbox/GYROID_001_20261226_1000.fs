/*{
  "ISFVSN": "2.0",
  "TARGET": "FF_SOURCE",
  "DESCRIPTION": "A raymarched thin-shell triply periodic gyroid lattice floats weightlessly across pure pitch black, glowing brightly exclusively along grazing Fresnel saddle rims. [Layer3 / Blend: Add or Screen]",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.45,
      "MIN": 0.0,
      "MAX": 2.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 2.2,
      "MIN": 1.0,
      "MAX": 4.5
    },
    {
      "NAME": "uThickness",
      "TYPE": "float",
      "DEFAULT": 0.12,
      "MIN": 0.04,
      "MAX": 0.32
    },
    {
      "NAME": "uCenterGap",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 0.65
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 0.85,
      "MIN": 0.0,
      "MAX": 1.5
    },
    {
      "NAME": "uAudioGain",
      "TYPE": "float",
      "DEFAULT": 0.7,
      "MIN": 0.0,
      "MAX": 2.0
    }
  ]
}*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapedFft(float rawFft, float timeVal, float freqHz) { float idleLfo = 0.22 + 0.14 * sin(timeVal * freqHz * 6.2831853); return clamp(max(rawFft, idleLfo), 0.0, 1.0); }

float gyroidField(vec3 p, float scale) {
  vec3 q = p * scale;
  return abs(dot(sin(q), cos(q.zxy))) / max(scale, 0.5);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  float bass = shapedFft(audioBass, TIME, 1.0) * uAudioGain;
  
  vec3 ro = vec3(sin(t * 0.5) * 0.8, cos(t * 0.3) * 0.8, TIME * 0.2);
  vec3 rd = normalize(vec3(uv, 1.0 - dot(uv, uv) * 0.25));
  
  float d = 0.0;
  float th = uThickness + bass * 0.04;
  for (int i = 0; i < 48; i++) {
    vec3 p = ro + rd * d;
    float dist = gyroidField(p, uScale) - th;
    if (abs(dist) < 0.002 || d > 12.0) break;
    d += dist * 0.6;
  }
  
  vec3 p = ro + rd * d;
  float rim = 1.0 - clamp(d / 12.0, 0.0, 1.0);
  vec3 col = vec3(0.2, 0.7, 1.0) * rim * uGlow * (1.0 - smoothstep(0.0, uCenterGap, length(uv)));
  col = acesApprox(col);
  
  float lum = dot(col, vec3(0.2126, 0.7152, 0.0722));
  float alpha = smoothstep(0.02, 0.08, lum);
  
  gl_FragColor = vec4(col * alpha, alpha);
}
