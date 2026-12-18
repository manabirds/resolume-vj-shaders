/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Industrial brutalist blast gate and structural panels",
  "CREDIT": "Resolume Expert",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "uGateOpen", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uLightAngle", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 6.28 },
    { "NAME": "uAudioBass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float map(vec2 p, float open) {
  vec2 gp = fract(p) - 0.5;
  vec2 id = floor(p);
  float gate = abs(gp.x) - (0.2 + open * 0.25);
  float rib = abs(fract(p.y * 4.0) - 0.5) - 0.1;
  float frame = min(abs(gp.x) - 0.45, abs(gp.y) - 0.45);
  return max(max(-gate, rib), -frame);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  float bass = pow(clamp(uAudioBass + audioBass, 0.0, 1.0), 2.5);

  float open = uGateOpen + sin(t) * 0.15 + bass * 0.2;
  vec2 p = uv * uScale;
  float eps = 0.02;
  float d = map(p, open);
  float dx = map(p + vec2(eps, 0.0), open) - d;
  float dy = map(p + vec2(0.0, eps), open) - d;
  vec3 n = normalize(vec3(dx / eps, dy / eps, 0.3));

  vec3 lightPos = vec3(cos(t + uLightAngle) * 2.0, sin(t + uLightAngle) * 2.0, 1.5);
  vec3 lDir = normalize(lightPos - vec3(p, 0.0));
  float diff = max(dot(n, lDir), 0.0);
  float spec = pow(max(dot(reflect(-lDir, n), vec3(0.0, 0.0, 1.0)), 0.0), 16.0);
  float edge = smoothstep(0.04, 0.0, abs(d));

  vec3 base = vec3(0.12, 0.14, 0.16) * diff + vec3(0.9) * spec * 0.7;
  vec3 neon = vec3(0.0, 0.95, 1.0) * edge * 1.8;
  vec3 col = base + neon;

  float luma = max(col.r, max(col.g, col.b));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
