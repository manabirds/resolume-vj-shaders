/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Interlocking Brutalist Monolith & Heavy Metal Gate",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "gateWidth", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "metalReflect", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "laserColor", "TYPE": "color", "DEFAULT": [1.0, 0.1, 0.1, 1.0] },
    { "NAME": "accentColor", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] },
    { "NAME": "lightAngle", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float boxSDF(vec2 p, vec2 b) {
  vec2 d = abs(p) - b;
  return length(max(d, 0.0)) + min(max(d.x, d.y), 0.0);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProg = mod(TIME * speed, 8.0) / 8.0;
  float loopAngle = loopProg * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);

  float slide = sin(loopAngle) * 0.35;
  vec2 leftGate = uv - vec2(-0.4 - slide, 0.0);
  vec2 rightGate = uv - vec2(0.4 + slide, 0.0);

  float dLeft = boxSDF(leftGate, vec2(0.35 * gateWidth, 0.8));
  float dRight = boxSDF(rightGate, vec2(0.35 * gateWidth, 0.8));
  float dGate = min(dLeft, dRight);

  float truss = abs(fract(uv.y * 8.0) - 0.5) - 0.04;
  float panelGroove = smoothstep(0.02, 0.0, abs(fract(uv.y * 12.0) - 0.5) - 0.02);

  vec2 grad = vec2(dFdx(dGate), dFdy(dGate)) * 25.0;
  vec3 norm = normalize(vec3(-grad, 0.65));
  vec3 lightDir = normalize(vec3(cos(loopAngle + lightAngle * 6.2831853), sin(loopAngle), 0.7));
  vec3 viewDir = vec3(0.0, 0.0, 1.0);
  vec3 halfVec = normalize(lightDir + viewDir);

  float diff = max(dot(norm, lightDir), 0.0);
  float spec = pow(max(dot(norm, halfVec), 0.0), 32.0) * metalReflect;
  float rim = pow(1.0 - max(dot(norm, viewDir), 0.0), 4.0);

  vec3 metal = vec3(0.12, 0.13, 0.15) * (diff * 0.8 + 0.25);
  metal += spec * vec3(0.9, 0.95, 1.0);
  metal *= (1.0 - panelGroove * 0.5);

  float gateMask = smoothstep(0.01, -0.01, dGate);
  vec3 col = metal * gateMask;

  float edgeLine = smoothstep(0.025, 0.0, abs(dGate)) * (1.0 - gateMask);
  col += laserColor.rgb * edgeLine * 1.5;

  float centerLaser = smoothstep(0.02, 0.0, abs(uv.x)) * (1.0 + beat * 2.0);
  col += mix(laserColor.rgb, accentColor.rgb, hueShift) * centerLaser * 1.2;

  float bgTruss = smoothstep(0.05, 0.0, truss) * (1.0 - gateMask) * 0.15;
  col += vec3(bgTruss);

  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
