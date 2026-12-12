/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "pillarCount", "TYPE": "float", "DEFAULT": 4.0, "MIN": 2.0, "MAX": 8.0 },
    { "NAME": "metallic", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.1, "MAX": 1.5 },
    { "NAME": "rimGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "laserColor", "TYPE": "color", "DEFAULT": [1.0, 0.05, 0.2, 1.0] }
  ]
}*/
float sdBox(vec2 p, vec2 b) {
  vec2 d = abs(p) - b;
  return length(max(d, 0.0)) + min(max(d.x, d.y), 0.0);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) * 0.785398163;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);

  vec2 st = uv;
  st.x = abs(st.x);
  float gateMotion = sin(t) * 0.2;
  float dPillar = 1e5;

  for (float i = 1.0; i <= 4.0; i += 1.0) {
    if (i > pillarCount) break;
    vec2 p = st - vec2(0.35 * i + gateMotion * (i * 0.2), 0.0);
    float d = sdBox(p, vec2(0.12, 0.75 + sin(i * 1.5 + t) * 0.1));
    dPillar = min(dPillar, d);
  }

  vec2 lightPos = vec2(sin(t * 2.0) * 0.6, cos(t * 1.5) * 0.4);
  vec2 toLight = lightPos - uv;
  vec2 n = normalize(vec2(dFdx(dPillar), dFdy(dPillar)) + 0.001);
  float diff = max(dot(n, normalize(toLight)), 0.0) / (1.0 + dot(toLight, toLight) * 3.0);
  vec2 ref = reflect(-normalize(toLight), n);
  float spec = pow(max(dot(ref, vec2(0.0, 1.0)), 0.0), 16.0) * metallic;

  vec3 metalCol = mix(vec3(0.03, 0.04, 0.05), vec3(0.4, 0.45, 0.5), diff) + spec * 0.6;
  float mask = 1.0 - smoothstep(0.0, 0.005, dPillar);
  float edge = smoothstep(0.015, 0.0, abs(dPillar)) * (0.8 + beat * 0.5);

  vec3 lCol = laserColor.rgb;
  if (hueShift > 0.01) {
    lCol = mix(lCol, vec3(0.0, 0.9, 1.0), hueShift);
  }

  vec3 col = metalCol * mask;
  col += lCol * edge * rimGlow;
  col += lCol * (0.02 / (abs(dPillar) + 0.05)) * (0.5 + 0.5 * beat);
  col = col / (1.0 + col * 0.4);

  gl_FragColor = vec4(col, 1.0);
}
