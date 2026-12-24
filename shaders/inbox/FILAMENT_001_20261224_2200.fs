/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Branching plasma filaments and electric arc discharge veins on pure black.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.0,
      "MAX": 4.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 2.5,
      "MIN": 0.5,
      "MAX": 8.0
    },
    {
      "NAME": "uTightness",
      "TYPE": "float",
      "DEFAULT": 10.0,
      "MIN": 3.0,
      "MAX": 24.0
    },
    {
      "NAME": "uSymmetry",
      "TYPE": "float",
      "DEFAULT": 4.0,
      "MIN": 1.0,
      "MAX": 8.0
    },
    {
      "NAME": "uAudioHigh",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "uAlphaMode",
      "TYPE": "bool",
      "DEFAULT": true
    }
  ]
}*/
float hash(vec2 p) {
  return fract(sin(dot(p, vec2(12.9898, 78.233))) * 43758.5453);
}

float noise(vec2 p) {
  vec2 i = floor(p);
  vec2 f = fract(p);
  f = f * f * (3.0 - 2.0 * f);
  float res = mix(
    mix(hash(i + vec2(0.0, 0.0)), hash(i + vec2(1.0, 0.0)), f.x),
    mix(hash(i + vec2(0.0, 1.0)), hash(i + vec2(1.0, 1.0)), f.x),
    f.y
  );
  return res;
}

float ridgedNoise(vec2 p) {
  float n = 0.0;
  float amp = 0.5;
  for (int i = 0; i < 4; i++) {
    n += (1.0 - abs(noise(p) * 2.0 - 1.0)) * amp;
    p *= 2.0;
    amp *= 0.5;
  }
  return n;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
  
  float a = atan(uv.y, uv.x);
  float r = length(uv);
  a = mod(a, 6.2831853 / uSymmetry) - 3.14159265 / uSymmetry;
  uv = vec2(cos(a), sin(a)) * r;
  
  vec2 p = uv * uScale + vec2(cos(t), sin(t)) * 0.5;
  float n = ridgedNoise(p + vec2(0.0, t));
  
  float audioBoost = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
  float intensity = pow(clamp(1.0 - abs(n * 2.0 - 1.0), 0.0, 1.0), uTightness);
  intensity *= (1.0 + audioBoost * 2.0);
  
  vec3 col = vec3(0.1, 0.6, 1.0) * intensity * 1.5;
  col += vec3(0.8, 0.9, 1.0) * pow(intensity, 4.0);
  
  col = col / (col + vec3(1.0));
  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = 1.0;
  if (uAlphaMode) {
    alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  }
  
  gl_FragColor = vec4(col, alpha);
}
