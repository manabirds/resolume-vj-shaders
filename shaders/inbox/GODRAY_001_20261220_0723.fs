/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer4] Atmospheric Volumetric Crepuscular God Rays",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uRayDensity", "TYPE": "float", "DEFAULT": 10.0, "MIN": 3.0, "MAX": 24.0 },
    { "NAME": "uAngle", "TYPE": "float", "DEFAULT": -0.4, "MIN": -1.0, "MAX": 1.0 },
    { "NAME": "uHaze", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.8 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float hash(vec2 p) {
  return fract(sin(dot(p, vec2(12.9898, 78.233))) * 43758.5453);
}

float noise(vec2 p) {
  vec2 i = floor(p);
  vec2 f = fract(p);
  vec2 u = f * f * (3.0 - 2.0 * f);
  return mix(mix(hash(i), hash(i + vec2(1.0, 0.0)), u.x),
             mix(hash(i + vec2(0.0, 1.0)), hash(i + vec2(1.0, 1.0)), u.x), u.y);
}

float smokeFBM(vec2 p) {
  float v = 0.0;
  float a = 0.5;
  for (int i = 0; i < 4; i++) {
    v += a * noise(p);
    p *= 2.02;
    a *= 0.5;
  }
  return v;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = (mod(TIME * uSpeed, 8.0) / 8.0) * 6.2831853;
  float bass = pow(clamp(uAudioLow + audioBass, 0.0, 1.0), 2.5);

  vec2 lightPos = vec2(uAngle, 0.85);
  vec2 toLight = uv - lightPos;
  float r = length(toLight);
  float theta = atan(toLight.y, toLight.x);

  float ray = sin(theta * uRayDensity + sin(t) * 0.5) * 0.5 + 0.5;
  ray += sin(theta * (uRayDensity * 1.6) - cos(t) * 0.4) * 0.3;
  ray = pow(ray, 2.2);

  vec2 sUv = uv * 2.0 + vec2(cos(t), sin(t)) * 0.3;
  float haze = smokeFBM(sUv) * uHaze;

  float distFalloff = 1.0 / (r * 1.8 + 0.25);
  float total = ray * distFalloff * haze * (1.0 + bass * 0.8);

  vec3 colIndigo = vec3(0.03, 0.08, 0.22);
  vec3 colCyan = vec3(0.1, 0.8, 0.95);
  vec3 colGold = vec3(1.0, 0.92, 0.75);
  vec3 col = mix(colIndigo, colCyan, clamp(total * 0.7, 0.0, 1.0));
  col = mix(col, colGold, clamp(pow(total * 0.6, 2.0), 0.0, 1.0));
  col = mix(col, col.grb, hueShift);

  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
