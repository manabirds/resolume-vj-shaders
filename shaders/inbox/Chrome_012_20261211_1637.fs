/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Futuristic Y2K Liquid Chrome Mercury Background",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "fluidScale", "TYPE": "float", "DEFAULT": 2.8, "MIN": 1.0, "MAX": 6.0 },
    { "NAME": "viscosity", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "iridescence", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "specularGloss", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "tintColor", "TYPE": "color", "DEFAULT": [0.85, 0.92, 1.0, 1.0] }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float heightField(vec2 p, vec2 loopVec) {
  vec2 q = p;
  float h = 0.0;
  float a = 0.5;
  for(int i = 0; i < 4; i++) {
    vec2 shift = loopVec * (float(i) * 0.4 + 0.8);
    h += a * sin(q.x * 1.5 + shift.x + cos(q.y * 1.3 + shift.y));
    q = q * 1.85 + vec2(q.y * 0.4, -q.x * 0.4);
    a *= 0.55;
  }
  return h;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = fract(TIME * speed * 0.125 + phase * 0.25) * 6.2831853;
  vec2 loopVec = vec2(cos(t), sin(t)) * (1.2 + audioBass * 0.35);
  vec2 p = uv * fluidScale;

  float e = 0.015;
  float h0 = heightField(p, loopVec);
  float hx = heightField(p + vec2(e, 0.0), loopVec);
  float hy = heightField(p + vec2(0.0, e), loopVec);
  vec3 normal = normalize(vec3((hx - h0) * viscosity / e, (hy - h0) * viscosity / e, 1.0));

  vec3 lightDir = normalize(vec3(cos(t * 0.5), sin(t * 0.5), 0.75));
  vec3 viewDir = vec3(0.0, 0.0, 1.0);
  vec3 halfVec = normalize(lightDir + viewDir);

  float diff = max(dot(normal, lightDir), 0.0) * 0.4 + 0.1;
  float spec = pow(max(dot(normal, halfVec), 0.0), 32.0) * specularGloss;
  float fresnel = pow(1.0 - max(dot(normal, viewDir), 0.0), 2.5);

  vec3 envRefl = reflect(-viewDir, normal);
  float rainbowPhase = envRefl.x * 1.5 + envRefl.y * 1.5 + h0 * 0.8 + hueShift;
  vec3 iridescent = 0.5 + 0.5 * cos(6.2831853 * (vec3(0.0, 0.33, 0.67) + rainbowPhase));

  vec3 baseChrome = tintColor.rgb * (diff * 0.7 + 0.1);
  vec3 col = baseChrome + mix(vec3(spec), iridescent * (spec * 1.2 + fresnel), iridescence);
  col += fresnel * 0.45 * tintColor.rgb;
  col *= 1.0 + audioMed * 0.4;

  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
