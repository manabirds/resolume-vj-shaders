/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "zoom", "TYPE": "float", "DEFAULT": 2.2, "MIN": 0.8, "MAX": 5.0 },
    { "NAME": "viscosity", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "iridescence", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "specularGloss", "TYPE": "float", "DEFAULT": 32.0, "MIN": 4.0, "MAX": 64.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "glow", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 1.5 }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float heightField(vec2 p, vec2 tCirc) {
  float h = 0.0;
  vec2 shift = tCirc * 0.75;
  for(int i = 0; i < 4; i++) {
    float f = float(i + 1);
    vec2 q = p * (1.2 * f) + shift * 0.4;
    float wave = sin(q.x * 1.5 + cos(q.y * 1.2 + tCirc.x * 1.5)) * cos(q.y * 1.3 - sin(q.x * 0.9 + tCirc.y * 1.5));
    h += wave / f;
    p = mat2(0.8, -0.6, 0.6, 0.8) * p * 1.35;
  }
  return h * 0.5;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed * 0.785398, 6.2831853);
  vec2 tCirc = vec2(cos(t), sin(t));
  
  float bassBoost = 1.0 + audioBass * 0.4;
  vec2 p = uv * zoom * bassBoost;
  
  // Analytical 2.5D normal from heightfield
  float eps = 0.012;
  float hC = heightField(p, tCirc);
  float hR = heightField(p + vec2(eps, 0.0), tCirc);
  float hU = heightField(p + vec2(0.0, eps), tCirc);
  vec3 n = normalize(vec3((hC - hR) * viscosity, (hC - hU) * viscosity, eps));
  
  // Light & View setup
  vec3 viewDir = vec3(0.0, 0.0, 1.0);
  vec3 lightDir = normalize(vec3(tCirc.x * 0.8, tCirc.y * 0.8, 1.2));
  vec3 halfVec = normalize(lightDir + viewDir);
  
  float diff = max(dot(n, lightDir), 0.0);
  float spec = pow(max(dot(n, halfVec), 0.0), specularGloss);
  float fresnel = pow(1.0 - max(dot(n, viewDir), 0.0), 3.0);
  
  // Spherical environment iridescent sheen
  vec3 refVec = reflect(-viewDir, n);
  float rainbowPhase = refVec.x * 1.2 + refVec.y * 0.9 + tCirc.y * 0.5 + hueShift;
  vec3 rainbow = 0.5 + 0.5 * cos(rainbowPhase * 6.2831853 + vec3(0.0, 2.094, 4.188));
  
  // Liquid silver core & color blend
  vec3 chrome = vec3(0.18, 0.22, 0.28) * diff;
  chrome += rainbow * (fresnel * iridescence + 0.15);
  chrome += vec3(1.0) * spec * (1.2 + audioHigh * 0.8);
  chrome += rainbow * glow * (hC * 0.3 + 0.3);
  
  // Deep liquid contrast
  chrome = smoothstep(0.08, 0.95, chrome);
  gl_FragColor = vec4(chrome, 1.0);
}
