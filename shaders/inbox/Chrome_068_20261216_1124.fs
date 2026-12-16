/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "liquidFluidity", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.5, "MAX": 2.5 },
    { "NAME": "specularGleam", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.3, "MAX": 2.5 },
    { "NAME": "iridescence", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "mercuryGloss", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float chromeHeight(vec2 p, float t) {
  vec2 tCirc = vec2(cos(t), sin(t)) * 0.7;
  float h1 = sin(p.x * 2.8 + tCirc.x) * cos(p.y * 2.8 + tCirc.y);
  float h2 = sin((p.x + p.y) * 3.5 - tCirc.y * 1.4) * 0.5;
  float h3 = sin(length(p) * 5.0 - t * 2.0) * 0.35;
  return (h1 + h2 + h3) * 0.55;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tLoop = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  float beatPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);
  
  vec2 p = uv * liquidFluidity;
  
  // Analytical 2.5D Height Gradient Normal
  float eps = 0.008;
  float hCenter = chromeHeight(p, tLoop);
  float hX = chromeHeight(p + vec2(eps, 0.0), tLoop);
  float hY = chromeHeight(p + vec2(0.0, eps), tLoop);
  
  vec3 N = normalize(vec3((hCenter - hX) / eps, (hCenter - hY) / eps, 0.45));
  vec3 V = vec3(0.0, 0.0, 1.0);
  vec3 R = reflect(-V, N);
  
  // Directional Studio Lighting
  vec3 L1 = normalize(vec3(cos(tLoop), sin(tLoop), 0.8));
  vec3 L2 = normalize(vec3(-sin(tLoop * 0.7), -cos(tLoop * 0.7), 0.6));
  
  float diff1 = max(dot(N, L1), 0.0);
  float diff2 = max(dot(N, L2), 0.0);
  float spec1 = pow(max(dot(reflect(-L1, N), V), 0.0), 32.0 * mercuryGloss);
  float spec2 = pow(max(dot(reflect(-L2, N), V), 0.0), 24.0 * mercuryGloss);
  
  // Fresnel Rim Sheen
  float fresnel = pow(1.0 - max(dot(N, V), 0.0), 2.8);
  
  // Thin-Film Iridescent Rainbow Sheen
  vec3 iridCol = hsv2rgb(vec3(fract(fresnel * 1.5 + R.y * 0.8 + hueShift + tLoop * 0.15), 0.85, 1.0));
  
  // Silver Liquid Chrome Composition
  vec3 chrome = vec3(0.18, 0.20, 0.23) + vec3(0.55, 0.58, 0.62) * (diff1 * 0.7 + diff2 * 0.4);
  chrome += vec3(0.95, 0.98, 1.0) * (spec1 * 1.4 + spec2 * 0.8) * specularGleam;
  chrome = mix(chrome, iridCol, fresnel * iridescence);
  
  // Liquid Drop Threshold Masking for High Contrast Floating Form
  float shapeMask = smoothstep(-0.35, 0.2, hCenter);
  vec3 col = chrome * shapeMask;
  
  // Soft Rim Glow
  col += iridCol * fresnel * 0.3 * (1.0 + beatPulse);
  
  col = col / (1.0 + col * 0.3);
  gl_FragColor = vec4(col, 1.0);
}
