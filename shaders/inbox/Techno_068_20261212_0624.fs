/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.1, "MAX": 2.0 },
    { "NAME": "gateOpening", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 0.8 },
    { "NAME": "specularIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "rimGlow", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "accentColor", "TYPE": "color", "DEFAULT": [1.0, 0.1, 0.05, 1.0] }
  ]
}*/
float sdBox(vec2 p, vec2 b) {
  vec2 d = abs(p) - b;
  return length(max(d, 0.0)) + min(max(d.x, d.y), 0.0);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProgress = mod(TIME * speed, 8.0) / 8.0;
  float t = loopProgress * 6.2831853;
  
  // Beat-synced mechanical gate sliding
  float beatBounce = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * 0.15 + audioBass * 0.2;
  float slide = sin(t) * 0.25 + gateOpening + beatBounce;
  
  // Interlocking heavy monolith blast panels
  vec2 p = abs(uv);
  float gateL = sdBox(vec2(uv.x + slide + 0.65, uv.y), vec2(0.55, 0.9));
  float gateR = sdBox(vec2(uv.x - slide - 0.65, uv.y), vec2(0.55, 0.9));
  float frame = sdBox(uv, vec2(1.15, 0.75));
  
  float d = min(gateL, gateR);
  d = max(d, -frame);
  
  // Industrial ribbed texture profile
  float ribs = sin(uv.y * 36.0) * 0.015;
  d += (d < 0.0) ? ribs : 0.0;
  
  // 2.5D normal reconstruction
  vec2 eps = vec2(0.008, 0.0);
  vec3 n = normalize(vec3(
    (sdBox(vec2(uv.x + eps.x + slide + 0.65, uv.y), vec2(0.55, 0.9)) - gateL) / eps.x,
    (sdBox(vec2(uv.x, uv.y + eps.x), vec2(0.55, 0.9)) - gateL) / eps.x,
    0.28
  ));
  
  // Moving 3D industrial work-light
  vec3 lightPos = vec3(cos(t) * 0.9, sin(t * 0.5) * 0.6, 0.8);
  vec3 l = normalize(lightPos - vec3(uv, 0.0));
  vec3 v = vec3(0.0, 0.0, 1.0);
  vec3 r = reflect(-l, n);
  
  float diff = max(dot(n, l), 0.0);
  float spec = pow(max(dot(v, r), 0.0), 24.0) * specularIntensity;
  float edge = 0.007 / (abs(d) + 0.005);
  
  // Gunmetal metallic base
  vec3 gunmetal = vec3(0.08, 0.09, 0.1) * (diff * 0.7 + 0.3) + vec3(spec * 0.65);
  vec3 accent = accentColor.rgb;
  if (hueShift > 0.01) {
    accent = 0.5 + 0.5 * cos(6.2831853 * (vec3(0.0, 0.33, 0.67) + hueShift));
  }
  
  // Combine metal body, laser warning seams, and center infinite depth
  vec3 col = (d < 0.0) ? gunmetal : vec3(0.01, 0.01, 0.02);
  col += accent * edge * (rimGlow * (0.8 + beatBounce * 0.5));
  
  // Laser grid beam down center gap
  float centerLaser = 0.003 / (abs(uv.x) + 0.008);
  col += accent * centerLaser * smoothstep(0.4, 0.0, abs(uv.x)) * 0.7;
  
  col = col / (1.0 + col * 0.2);
  gl_FragColor = vec4(col, 1.0);
}
