/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Mainstage EDM Neon Gate Rush (Layer 3 Overlay)",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uGateSides", "TYPE": "float", "DEFAULT": 6.0, "MIN": 3.0, "MAX": 8.0 },
    { "NAME": "uTwist", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.3, "MAX": 1.5 },
    { "NAME": "uAudioBass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float polygonSDF(vec2 p, float n) {
  float a = atan(p.x, p.y) + 3.14159265;
  float r = 6.2831853 / n;
  return cos(floor(0.5 + a / r) * r - a) * length(p);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tLoop = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
  float kick = pow(clamp(uAudioBass > 0.0 ? uAudioBass : audioBass, 0.0, 1.0), 2.5);

  vec3 col = vec3(0.0);
  float zSpeed = TIME * speed * 3.0;

  for (int i = 1; i <= 14; i++) {
    float fi = float(i);
    float z = mod(fi * 0.7 - zSpeed, 9.8) + 0.1;
    float scale = 1.0 / z;
    vec2 p = uv / scale;

    float rotAngle = z * uTwist + sin(tLoop) * 0.5;
    mat2 rot = mat2(cos(rotAngle), -sin(rotAngle), sin(rotAngle), cos(rotAngle));
    p = rot * p;

    float d = abs(polygonSDF(p, floor(uGateSides)) - 1.2);
    float lineGlow = (0.018 * scale) / (d + 0.02);

    vec3 gateColor = mix(vec3(0.0, 0.95, 1.0), vec3(1.0, 0.05, 0.65), fract(fi * 0.15 + tLoop * 0.1));
    col += lineGlow * gateColor * smoothstep(10.0, 3.0, z) * (1.0 + 1.5 * kick);
  }

  col *= glowIntensity;
  float luma = max(col.r, max(col.g, col.b));
  col *= smoothstep(0.02, 0.08, luma);
  col = col / (col + vec3(1.0));

  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
