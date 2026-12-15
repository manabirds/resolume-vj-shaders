/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "lightAngle", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 6.2831853 },
    { "NAME": "metalness", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.1, "MAX": 1.0 },
    { "NAME": "accentHue", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "gridDensity", "TYPE": "float", "DEFAULT": 4.0, "MIN": 2.0, "MAX": 8.0 },
    { "NAME": "laserGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 2.0 }
  ]
}*/
float boxSDF(vec2 p, vec2 b) {
  vec2 d = abs(p) - b;
  return length(max(d, 0.0)) + min(max(d.x, d.y), 0.0);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed * 0.125, 1.0) * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 5.0) * 0.1 + audioBass * 0.15;

  vec2 gv = fract(uv * gridDensity) - 0.5;
  vec2 id = floor(uv * gridDensity);

  float slide = sin(t + (id.x + id.y) * 0.8) * 0.12;
  gv.y += slide;

  float dBox = boxSDF(gv, vec2(0.38, 0.38));
  float dHole = length(gv) - 0.22;
  float shape = max(dBox, -dHole);

  // Calculate normal via partial derivatives
  float h = 0.005;
  float d1 = max(boxSDF(gv + vec2(h, 0.0), vec2(0.38, 0.38)), -(length(gv + vec2(h, 0.0)) - 0.22));
  float d2 = max(boxSDF(gv + vec2(0.0, h), vec2(0.38, 0.38)), -(length(gv + vec2(0.0, h)) - 0.22));
  vec3 n = normalize(vec3((d1 - shape) / h, (d2 - shape) / h, 0.25));

  // 3D Point Light
  vec3 lightPos = vec3(cos(t + lightAngle) * 0.6, sin(t + lightAngle) * 0.6, 0.5);
  vec3 p3D = vec3(uv, 0.0);
  vec3 lDir = normalize(lightPos - p3D);
  vec3 vDir = vec3(0.0, 0.0, 1.0);
  vec3 hDir = normalize(lDir + vDir);

  float diff = max(dot(n, lDir), 0.0);
  float spec = pow(max(dot(n, hDir), 0.0), 32.0) * metalness;

  vec3 metalCol = vec3(0.12, 0.13, 0.15) + diff * vec3(0.4, 0.42, 0.45) + spec * vec3(0.9);

  float mask = smoothstep(0.01, -0.01, shape);
  vec3 col = metalCol * mask;

  // Industrial red/cyan edge lasers
  float edge = 0.006 / (abs(shape) + 0.008);
  vec3 accent = mix(vec3(1.0, 0.08, 0.05), vec3(0.05, 0.9, 1.0), fract(accentHue + id.x * 0.2));
  col += accent * edge * laserGlow * (0.8 + beat * 2.0);

  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
