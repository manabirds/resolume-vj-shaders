/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "Glossy liquid-chrome metallic spheres merge and stretch organically across the frame, reflecting simulated environment horizons.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.9,
      "MIN": 0.0,
      "MAX": 4.0
    },
    {
      "NAME": "uBlobCount",
      "TYPE": "float",
      "DEFAULT": 7.0,
      "MIN": 3.0,
      "MAX": 10.0
    },
    {
      "NAME": "uSmoothness",
      "TYPE": "float",
      "DEFAULT": 0.14,
      "MIN": 0.05,
      "MAX": 0.35
    },
    {
      "NAME": "uChromeContrast",
      "TYPE": "float",
      "DEFAULT": 1.4,
      "MIN": 0.5,
      "MAX": 3.0
    },
    {
      "NAME": "uAudioLow",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
  float t = loopProgress * 6.2831853;
  float audioBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);

  float phi = 0.0;
  vec2 grad = vec2(0.0);
  int activeBlobs = int(uBlobCount + 0.5);

  for (int i = 0; i < 10; i++) {
    if (i >= activeBlobs) continue;
    float fi = float(i);
    float ang = t + fi * 1.15 + sin(t * 0.5 + fi) * 0.4;
    float rad = 0.35 + 0.15 * sin(t * 0.7 + fi * 2.1);
    vec2 center = vec2(cos(ang), sin(ang * 0.8)) * rad;
    vec2 d = uv - center;
    float r2 = dot(d, d) + 0.001;
    float bRadius = (0.04 + 0.02 * audioBoost);
    float pot = bRadius / r2;
    phi += pot;
    grad -= d * (2.0 * pot / r2);
  }

  float threshold = 1.2 / uSmoothness;
  float field = phi - threshold;
  vec3 col = vec3(0.0);

  if (field > 0.0) {
    vec3 N = normalize(vec3(grad, 0.18));
    vec3 I = normalize(vec3(uv, -1.0));
    vec3 R = reflect(I, N);
    
    float spec = pow(clamp(dot(R, normalize(vec3(0.5, 0.7, -0.5))), 0.0, 1.0), 16.0);
    vec3 palette = 0.5 + 0.5 * cos(6.2831853 * (R.z * 0.5 + vec3(0.0, 0.33, 0.67)));
    col = mix(palette, vec3(0.05, 0.85, 1.0), spec * uChromeContrast);
    
    float rim = 1.0 - max(dot(-I, N), 0.0);
    col += vec3(0.1, 0.6, 0.9) * pow(rim, 3.0) * (1.0 + 2.0 * audioBoost);
  } else {
    float ambientGlow = clamp(phi * 0.25, 0.0, 1.0);
    col = vec3(0.02, 0.04, 0.08) * ambientGlow;
  }

  col = col / (1.0 + col);
  gl_FragColor = vec4(col, 1.0);
}
