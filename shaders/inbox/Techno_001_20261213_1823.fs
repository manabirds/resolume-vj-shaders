/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "monolithColumns", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 16.0 },
    { "NAME": "specularPower", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "laserY", "TYPE": "float", "DEFAULT": 0.0, "MIN": -0.5, "MAX": 0.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "accentColor", "TYPE": "color", "DEFAULT": [1.0, 0.1, 0.1, 1.0] }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = fract(TIME * speed * 0.125) * 6.2831853;
  vec2 tCircle = vec2(cos(t), sin(t));
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * 0.4 + audioBass * 0.3;

  // Brutalist column repetition
  float xGrid = uv.x * monolithColumns;
  float colId = floor(xGrid);
  float fx = fract(xGrid) - 0.5;

  // Gate slide offset (cyclic)
  float slide = sin(colId * 1.5 + tCircle.x * 2.0) * 0.25;
  float monolithSDF = max(abs(fx) - 0.35, abs(uv.y + slide) - (0.65 + beat * 0.1));

  // 2.5D Normal Lighting (brushed steel aesthetic)
  vec2 grad = vec2(dFdx(monolithSDF), dFdy(monolithSDF));
  vec3 N = normalize(vec3(-grad * 8.0, 0.4));
  vec3 lightPos = vec3(tCircle.x * 0.8, tCircle.y * 0.5 + laserY, 0.6);
  vec3 L = normalize(lightPos - vec3(uv, 0.0));
  float diff = max(dot(N, L), 0.0);
  float spec = pow(max(dot(reflect(-L, N), vec3(0.0, 0.0, 1.0)), 0.0), 16.0) * specularPower;

  // Monolith gunmetal base
  vec3 gunmetal = vec3(0.2, 0.22, 0.25);
  vec3 col = vec3(0.03);
  if (monolithSDF < 0.0) {
    col = gunmetal * (0.3 + diff * 0.8) + vec3(spec * 0.6);
    // Industrial bevel edge
    col += vec3(0.5) * smoothstep(0.04, 0.0, abs(monolithSDF));
  }

  // Heavy Cyber Laser Scanner Beam
  vec3 laserCol = hsv2rgb(vec3(fract(accentColor.r + hueShift), 0.95, 1.0));
  float laserBeam = 0.01 / (abs(uv.y - laserY - tCircle.y * 0.2) + 0.005);
  col += laserCol * laserBeam * (1.0 + beat * 1.5);

  col = col / (1.0 + col * 0.3);
  gl_FragColor = vec4(col, 1.0);
}
