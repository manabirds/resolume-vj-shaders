/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Black Hole Eclipse Accretion Disk & Corona",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uRadius", "TYPE": "float", "DEFAULT": 0.28, "MIN": 0.1, "MAX": 0.5 },
    { "NAME": "uSwirl", "TYPE": "float", "DEFAULT": 1.8, "MIN": 0.0, "MAX": 5.0 },
    { "NAME": "uCorona", "TYPE": "float", "DEFAULT": 7.5, "MIN": 2.0, "MAX": 20.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float hash(vec2 p) { return fract(sin(dot(p, vec2(17.1, 83.3))) * 43758.5453); }
float noise(vec2 p) {
  vec2 i = floor(p); vec2 f = fract(p);
  vec2 u = f * f * (3.0 - 2.0 * f);
  return mix(mix(hash(i + vec2(0,0)), hash(i + vec2(1,0)), u.x),
             mix(hash(i + vec2(0,1)), hash(i + vec2(1,1)), u.x), u.y);
}
float fbm(vec2 p) {
  float v = 0.0; float a = 0.5; mat2 rot = mat2(0.8, -0.6, 0.6, 0.8);
  for (int i = 0; i < 4; i++) { v += a * noise(p); p = rot * p * 2.05; a *= 0.5; }
  return v;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv);
  float theta = atan(uv.y, uv.x);
  
  float t = (mod(TIME * uSpeed, 8.0) / 8.0) * 6.2831853;
  vec2 loopMod = vec2(cos(t), sin(t));
  
  float swirlTheta = theta + (uSwirl / max(r, 0.05)) - t;
  vec2 polarCoords = vec2(swirlTheta * 1.5, r * 8.0) + loopMod * 0.5;
  float gas = fbm(polarCoords);
  
  float audioPulse = pow(clamp(uAudioLow + audioBass, 0.0, 1.0), 2.5) * 1.6;
  float corona = exp(-abs(r - uRadius) * (uCorona - audioPulse * 1.8));
  float horizonMask = smoothstep(uRadius, uRadius + 0.02, r);
  
  vec3 palCyan = vec3(0.0, 0.85, 1.0);
  vec3 palGold = vec3(1.0, 0.72, 0.2);
  vec3 palWhite = vec3(1.0, 1.0, 1.0);
  
  vec3 filamentCol = mix(palCyan, palGold, 0.5 + 0.5 * sin(theta * 2.0 + t + hueShift * 6.28318));
  filamentCol = mix(filamentCol, palWhite, pow(gas, 2.0));
  
  vec3 col = filamentCol * corona * (0.6 + 0.8 * gas) * horizonMask;
  col += palWhite * exp(-abs(r - uRadius) * 45.0) * horizonMask * (1.0 + audioPulse);
  
  float luma = max(col.r, max(col.g, col.b));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = uAlphaMode ? clamp(luma * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
