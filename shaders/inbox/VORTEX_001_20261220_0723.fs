/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer4] Logarithmic Spiral Plasma Vortex",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uArms", "TYPE": "float", "DEFAULT": 4.0, "MIN": 2.0, "MAX": 8.0 },
    { "NAME": "uSpiral", "TYPE": "float", "DEFAULT": 3.5, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.3, "MIN": 0.4, "MAX": 2.8 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float hash(vec2 p) {
  return fract(sin(dot(p, vec2(17.1, 311.7))) * 43758.5453);
}

float noise(vec2 p) {
  vec2 i = floor(p);
  vec2 f = fract(p);
  vec2 u = f * f * (3.0 - 2.0 * f);
  return mix(mix(hash(i), hash(i + vec2(1.0, 0.0)), u.x),
             mix(hash(i + vec2(0.0, 1.0)), hash(i + vec2(1.0, 1.0)), u.x), u.y);
}

float ridgedFBM(vec2 p) {
  float v = 0.0;
  float a = 0.5;
  for (int i = 0; i < 4; i++) {
    float n = noise(p);
    v += a * pow(1.0 - abs(n * 2.0 - 1.0), 2.5);
    p *= 2.1;
    a *= 0.5;
  }
  return v;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = (mod(TIME * uSpeed, 8.0) / 8.0) * 6.2831853;
  float bass = pow(clamp(uAudioLow + audioBass, 0.0, 1.0), 2.5);

  float r = length(uv);
  float theta = atan(uv.y, uv.x);

  float spiralCoord = log(max(r, 0.001)) * uSpiral - theta * uArms + t;
  vec2 p = vec2(spiralCoord, r * 4.0 - t);
  float plasma = ridgedFBM(p);

  vec3 colCyan = vec3(0.0, 0.85, 1.0);
  vec3 colViolet = vec3(0.55, 0.1, 0.9);
  vec3 colGold = vec3(1.0, 0.75, 0.2);
  vec3 col = mix(colCyan, colViolet, sin(spiralCoord + hueShift * 6.28) * 0.5 + 0.5);
  col = mix(col, colGold, plasma * 0.7);
  col *= (plasma * uGlow + bass * 0.5);

  float centerFade = smoothstep(0.02, 0.2, r);
  float edgeFade = smoothstep(1.4, 0.4, r);
  col *= centerFade * edgeFade;

  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
