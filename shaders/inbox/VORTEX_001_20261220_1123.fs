/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uArms", "TYPE": "float", "DEFAULT": 4.0, "MIN": 2.0, "MAX": 8.0 },
    { "NAME": "uSpiral", "TYPE": "float", "DEFAULT": 3.5, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.3, "MIN": 0.4, "MAX": 2.8 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 1.5 }
  ]
}*/
float hash(vec2 p) {
  return fract(sin(dot(p, vec2(131.7, 57.3))) * 43758.5453);
}

float noise(vec2 p) {
  vec2 i = floor(p);
  vec2 f = fract(p);
  f = f * f * (3.0 - 2.0 * f);
  return mix(mix(hash(i), hash(i + vec2(1.0, 0.0)), f.x),
             mix(hash(i + vec2(0.0, 1.0)), hash(i + vec2(1.0, 1.0)), f.x), f.y);
}

float ridgedFBM(vec2 p) {
  float v = 0.0;
  float a = 0.5;
  for(int i = 0; i < 4; i++) {
    float n = noise(p);
    v += a * pow(1.0 - abs(n * 2.0 - 1.0), 2.5);
    p *= 2.04;
    a *= 0.5;
  }
  return v;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv);
  float theta = atan(uv.y, uv.x);

  float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
  float t = loopProgress * 6.2831853;
  float kick = pow(clamp(max(uAudioLow, audioBass), 0.0, 1.0), 2.5);

  float spiralCoord = log(max(r, 0.001)) * uSpiral - theta * uArms + t;
  vec2 sampleUV = vec2(spiralCoord, r * 3.0 - t * 0.5);

  float plasma = ridgedFBM(sampleUV);
  float coreEye = smoothstep(0.04, 0.35, r);
  plasma *= coreEye * uGlow;
  plasma += (0.04 / (r + 0.02)) * (1.0 + kick * 2.0);

  vec3 cCyan = vec3(0.0, 0.9, 1.0);
  vec3 cSapphire = vec3(0.1, 0.2, 0.8);
  vec3 cViolet = vec3(0.65, 0.1, 0.95);
  vec3 cGold = vec3(1.0, 0.85, 0.4);

  vec3 col = mix(cSapphire, cViolet, sin(spiralCoord) * 0.5 + 0.5);
  col = mix(col, cCyan, plasma * 0.8);
  col = mix(col, cGold, pow(clamp(plasma * 0.7, 0.0, 1.0), 3.0));
  col *= (1.0 + kick * 0.8) * glowIntensity;

  if (hueShift > 0.001) {
    col = fract(col + hueShift);
  }
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
