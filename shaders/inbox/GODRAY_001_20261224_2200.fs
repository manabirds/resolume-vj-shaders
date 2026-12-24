/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "Single-pass volumetric crepuscular god rays piercing through atmospheric haze.",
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
  return fract(sin(dot(p, vec2(12.9898, 78.233))) * 43758.5453);
}

float noise(vec2 p) {
  vec2 i = floor(p);
  vec2 f = fract(p);
  f = f * f * (3.0 - 2.0 * f);
  return mix(
    mix(hash(i + vec2(0.0, 0.0)), hash(i + vec2(1.0, 0.0)), f.x),
    mix(hash(i + vec2(0.0, 1.0)), hash(i + vec2(1.0, 1.0)), f.x),
    f.y
  );
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
  
  uv.x += uv.y * uAngle;
  float theta = atan(uv.y - 0.8, uv.x);
  float r = length(uv - vec2(0.0, 0.8));
  
  float audioBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  
  float rays = sin(theta * uRayDensity + t * 2.0) * 0.5 + 0.5;
  rays = pow(rays, 3.0);
  
  float hazeNoise = noise(uv * 3.0 + vec2(0.0, t)) * uHaze;
  float finalRays = rays * (1.0 / (r + 0.2)) * (0.5 + hazeNoise);
  
  vec3 col = vec3(0.05, 0.2, 0.5) * finalRays;
  col += vec3(0.0, 0.7, 1.0) * finalRays * 0.8;
  col += vec3(1.0, 0.9, 0.7) * finalRays * audioBoost * 1.5;
  
  col = col / (col + vec3(1.0));
  gl_FragColor = vec4(col, 1.0);
}
