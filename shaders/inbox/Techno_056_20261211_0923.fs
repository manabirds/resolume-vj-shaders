/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Architectural Brutalist Heavy Blast Gates VJ Visual",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "gateOpening", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.1, "MAX": 0.9 },
    { "NAME": "metalRoughness", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 2.0 },
    { "NAME": "laserGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.6 },
    { "NAME": "trussDensity", "TYPE": "float", "DEFAULT": 6.0, "MIN": 3.0, "MAX": 12.0 }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float sdGate(vec2 p, float open) {
  vec2 ap = abs(p);
  float gateLeft = max(ap.x - open, -p.x);
  float slabs = abs(fract(ap.y * 5.0) - 0.5) - 0.35;
  float frame = max(ap.x - 0.85, ap.y - 0.85);
  return max(frame, min(gateLeft, slabs));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * 0.3 + audioBass * 0.4;
  
  float open = gateOpening + 0.2 * sin(t) + beat * 0.1;
  float d = sdGate(uv, open);
  
  vec2 e = vec2(0.003, 0.0);
  vec3 n = normalize(vec3(
    sdGate(uv + e.xy, open) - sdGate(uv - e.xy, open),
    sdGate(uv + e.yx, open) - sdGate(uv - e.yx, open),
    0.05
  ));
  
  vec3 lightPos = vec3(0.0, sin(t * 2.0) * 0.5, 0.5);
  vec3 lDir = normalize(lightPos - vec3(uv, 0.0));
  float diff = max(dot(n, lDir), 0.0);
  float spec = pow(max(dot(reflect(-lDir, n), vec3(0.0, 0.0, 1.0)), 0.0), 16.0) * metalRoughness;
  
  vec3 gunmetal = vec3(0.1, 0.12, 0.15) * (diff + 0.2) + vec3(spec * 0.5);
  float laserCore = smoothstep(0.015, 0.0, abs(abs(uv.x) - open));
  vec3 laserCol = hsv2rgb(vec3(fract(0.02 + hueShift), 0.95, 1.0));
  
  float truss = smoothstep(0.02, 0.0, abs(sin(uv.x * trussDensity + uv.y * trussDensity))) * 0.25;
  
  vec3 col = mix(vec3(0.01), gunmetal + truss, smoothstep(0.01, -0.01, d));
  col += laserCol * laserCore * (1.5 + beat * 2.0) * laserGlow;
  col += laserCol * (0.01 / (abs(uv.x - open) + 0.01)) * 0.4 * laserGlow;
  
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
