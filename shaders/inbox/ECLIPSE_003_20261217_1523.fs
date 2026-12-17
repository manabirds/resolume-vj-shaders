/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Black Hole Corona Accretion Disk for Layer 3 LED Overlay",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uRadius", "TYPE": "float", "DEFAULT": 0.28, "MIN": 0.1, "MAX": 0.5 },
    { "NAME": "uSwirl", "TYPE": "float", "DEFAULT": 1.8, "MIN": 0.0, "MAX": 5.0 },
    { "NAME": "uCorona", "TYPE": "float", "DEFAULT": 7.5, "MIN": 2.0, "MAX": 20.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float hash(vec2 p) {
  return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453123);
}

float noise(vec2 p) {
  vec2 i = floor(p);
  vec2 f = fract(p);
  vec2 u = f * f * (3.0 - 2.0 * f);
  return mix(mix(hash(i + vec2(0.0, 0.0)), hash(i + vec2(1.0, 0.0)), u.x),
             mix(hash(i + vec2(0.0, 1.0)), hash(i + vec2(1.0, 1.0)), u.x), u.y);
}

float fbm(vec2 p) {
  float v = 0.0;
  float a = 0.5;
  mat2 rot = mat2(0.8, 0.6, -0.6, 0.8);
  for (int i = 0; i < 4; i++) {
    v += a * noise(p);
    p = rot * p * 2.0;
    a *= 0.5;
  }
  return v;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv);
  float theta = atan(uv.y, uv.x);

  float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
  float tLoop = loopProgress * 6.2831853;
  vec2 tCircle = vec2(cos(tLoop), sin(tLoop));

  float audioBoost = pow(clamp(max(uAudioLow, audioBass), 0.0, 1.0), 2.5);
  float rHorizon = uRadius * (1.0 + audioBoost * 0.15);

  float swirl = theta + (uSwirl / max(r, 0.05)) + tCircle.x * 1.5;
  vec2 polarCoords = vec2(swirl * 2.0, r * 12.0) + tCircle * 1.8;

  float filaments = fbm(polarCoords);
  filaments += 0.5 * fbm(polarCoords * 2.2 - tCircle.yx);

  float corona = exp(-abs(r - rHorizon) * (uCorona / (1.0 + audioBoost * 1.2)));
  float diskGlow = smoothstep(rHorizon, rHorizon + 0.03, r) * exp(-(r - rHorizon) * 4.0);

  vec3 colCyan = vec3(0.0, 0.85, 1.0);
  vec3 colGold = vec3(1.0, 0.72, 0.2);
  vec3 colWhite = vec3(1.0, 1.0, 1.0);

  vec3 col = mix(colCyan, colGold, filaments);
  col = mix(col, colWhite, pow(corona * filaments, 1.8));
  col *= (corona * 1.2 + diskGlow * filaments * 2.2);

  float horizonMask = smoothstep(rHorizon, rHorizon + 0.02, r);
  col *= horizonMask;

  if (hueShift > 0.001) {
    vec3 hsv = vec3(fract(hueShift + 0.55), 0.85, length(col));
    col = hsv2rgb(hsv) * (col.r + col.g + col.b) * 0.45;
  }

  float luma = max(col.r, max(col.g, col.b));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = uAlphaMode ? clamp(luma * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
