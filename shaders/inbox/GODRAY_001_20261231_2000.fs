/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "Volumetric light shafts pierce through dense atmospheric particulate clouds with dynamic multi-octave raymarching across the full display frame.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.4,
      "MIN": 0.0,
      "MAX": 2.0
    },
    {
      "NAME": "uRayDensity",
      "TYPE": "float",
      "DEFAULT": 10.0,
      "MIN": 3.0,
      "MAX": 24.0
    },
    {
      "NAME": "uAngle",
      "TYPE": "float",
      "DEFAULT": -0.4,
      "MIN": -1.0,
      "MAX": 1.0
    },
    {
      "NAME": "uHaze",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.2,
      "MAX": 1.8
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
float hash(vec2 p) {
  return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453);
}

float noise(vec2 p) {
  vec2 i = floor(p);
  vec2 f = fract(p);
  f = f * f * (3.0 - 2.0 * f);
  float a = hash(i);
  float b = hash(i + vec2(1.0, 0.0));
  float c = hash(i + vec2(0.0, 1.0));
  float d = hash(i + vec2(1.0, 1.0));
  return mix(mix(a, b, f.x), mix(c, d, f.x), f.y);
}

float fbm(vec2 p) {
  float v = 0.0;
  float a = 0.5;
  for (int i = 0; i < 4; i++) {
    v += a * noise(p);
    p *= 2.0;
    a *= 0.5;
  }
  return v;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * 0.785398;
  
  vec2 lightPos = vec2(uAngle * 1.5, 1.2);
  vec2 dir = uv - lightPos;
  float r = length(dir);
  float theta = atan(dir.y, dir.x);
  
  float rays = 0.0;
  for (int i = 1; i <= 6; i++) {
    float fi = float(i);
    rays += sin(theta * uRayDensity * fi + t * fi * 0.5 + noise(uv * fi + t * 0.2) * 2.0) / fi;
  }
  
  float falloff = clamp(1.0 - r * 0.6, 0.0, 1.0);
  float hazeVal = fbm(uv * 3.0 + vec2(0.0, t * 0.2)) * uHaze;
  
  float audioBoost = pow(clamp(audioBass, 0.0, 1.0), 2.5) * 1.5 + pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  
  float intensity = (rays * 0.5 + 0.5) * falloff * (1.0 + hazeVal) * (1.0 + audioBoost * 0.8);
  
  vec3 col = vec3(0.05, 0.1, 0.3) * intensity;
  col += vec3(0.0, 0.6, 0.9) * intensity * intensity;
  col += vec3(0.9, 0.8, 0.6) * max(intensity - 1.2, 0.0);
  
  col = col / (col + vec3(1.0));
  gl_FragColor = vec4(col, 1.0);
}
