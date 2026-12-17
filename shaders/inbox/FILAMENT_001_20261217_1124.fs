/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.5, "MIN": 0.5, "MAX": 8.0 },
    { "NAME": "uTightness", "TYPE": "float", "DEFAULT": 10.0, "MIN": 3.0, "MAX": 24.0 },
    { "NAME": "uSymmetry", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float hash(vec2 p) {
  return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453123);
}

float vnoise(vec2 p) {
  vec2 i = floor(p);
  vec2 f = fract(p);
  vec2 u = f * f * (3.0 - 2.0 * f);
  return mix(mix(hash(i + vec2(0.0,0.0)), hash(i + vec2(1.0,0.0)), u.x),
             mix(hash(i + vec2(0.0,1.0)), hash(i + vec2(1.0,1.0)), u.x), u.y);
}

float ridgedFBM(vec2 p) {
  float sum = 0.0;
  float amp = 1.0;
  float freq = 1.0;
  for(int i = 0; i < 4; i++) {
    float n = abs(vnoise(p * freq) * 2.0 - 1.0);
    n = 1.0 - n;
    sum += n * amp;
    amp *= 0.5;
    freq *= 2.02;
  }
  return sum;
}

vec3 acesTonemap(vec3 x) {
  float a = 2.51; float b = 0.03; float c = 2.43; float d = 0.59; float e = 0.14;
  return clamp((x*(a*x+b))/(x*(c*x+d)+e), 0.0, 1.0);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv);
  float theta = atan(uv.y, uv.x);

  float sym = max(1.0, floor(uSymmetry));
  theta = mod(theta, 6.2831853 / sym) - 3.1415926 / sym;
  vec2 p = vec2(cos(theta), sin(theta)) * r * uScale;

  float tLoop = fract(TIME * uSpeed / 8.0) * 6.2831853;
  vec2 tVec = vec2(cos(tLoop), sin(tLoop)) * 0.7;
  float hi = pow(clamp(max(uAudioHigh, audioHigh), 0.0, 1.0), 2.0);

  vec2 warp1 = vec2(ridgedFBM(p + tVec), ridgedFBM(p - tVec + 1.7));
  vec2 warp2 = vec2(ridgedFBM(p + 1.4 * warp1 + tVec * 0.5), ridgedFBM(p - 1.4 * warp1 - tVec * 0.5));
  float filament = ridgedFBM(p + warp2 * 1.8);
  filament = pow(filament * 0.45, uTightness * 0.35);

  float centerFade = smoothstep(0.08, 0.25, r);
  float edgeFade = smoothstep(1.1, 0.35, r);
  float totalGlow = (filament * 2.5 + pow(filament, 2.0) * 4.0) * centerFade * edgeFade * (1.0 + hi * 1.8);

  vec3 coreCol = vec3(0.9, 0.95, 1.0) * pow(filament, 1.5) * 3.0;
  vec3 plasmaCol = mix(vec3(0.1, 0.5, 1.0), vec3(0.9, 0.2, 0.9), sin(theta * 2.0 + tLoop) * 0.5 + 0.5);
  vec3 col = acesTonemap(coreCol + plasmaCol * totalGlow);

  float luma = max(col.r, max(col.g, col.b));
  col *= smoothstep(0.02, 0.09, luma);
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
