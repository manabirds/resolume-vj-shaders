/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "Liquid chrome metaballs with analytical normals and neon rim lighting for Layer 4.",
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
float shapeAudio(float a) {
  return pow(clamp(a, 0.0, 1.0), 2.5);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
  float audioBoost = shapeAudio(uAudioLow);

  float phi = 0.0;
  vec2 grad = vec2(0.0);
  int activeCount = int(uBlobCount + 0.5);

  for (int i = 0; i < 10; i++) {
    if (i >= activeCount) continue;
    float fi = float(i);
    float angle = t * (0.5 + fi * 0.15) + fi * 1.2;
    vec2 center = vec2(cos(angle), sin(angle * 0.8)) * (0.25 + 0.1 * sin(fi));
    vec2 d = uv - center;
    float distSq = dot(d, d) + 0.001;
    float r2 = 0.015 + 0.005 * audioBoost;
    float term = r2 / distSq;
    phi += term;
    grad += -2.0 * term * d / distSq;
  }

  float threshold = 1.0 - uSmoothness;
  float mask = smoothstep(threshold - 0.05, threshold + 0.05, phi);

  vec3 col = vec3(0.02);
  if (phi > threshold - 0.2) {
    vec3 N = normalize(vec3(grad, -1.0));
    vec3 lightDir = normalize(vec3(cos(t), sin(t), 1.0));
    float ndl = max(dot(N, lightDir), 0.0);
    vec3 R = reflect(vec3(0.0, 0.0, -1.0), N);
    float spec = pow(max(dot(R, lightDir), 0.0), 16.0);
    
    vec3 palette = 0.5 + 0.5 * cos(6.28318 * (vec3(0.0, 0.33, 0.67) + phi * 0.2 + vec3(0.0, 0.1, 0.2)));
    col = palette * (ndl * uChromeContrast + 0.2) + spec * 1.5;
    
    float rim = 1.0 - max(dot(N, vec3(0.0, 0.0, -1.0)), 0.0);
    col += vec3(0.0, 0.8, 1.0) * pow(rim, 3.0) * (1.0 + audioBoost * 2.0);
  }

  gl_FragColor = vec4(col, 1.0);
}
