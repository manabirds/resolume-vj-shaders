/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "DESCRIPTION": "Radial plasma sphere with lightning discharge arcs [Layer3 / Blend: Add or Screen]",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.0, "MAX": 5.0 },
    { "NAME": "uArcCount", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 10.0 },
    { "NAME": "uTurbulence", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "uRadius", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.3, "MAX": 1.2 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float hash11(float p) {
  p = fract(p * 0.1031);
  p *= p + 33.33;
  p *= p + p;
  return fract(p);
}

vec3 rgbHue(vec3 c, float h) {
  vec3 k = vec3(0.57735, 0.57735, 0.57735);
  float cosA = cos(h * 6.2831853);
  return c * cosA + cross(k, c) * sin(h * 6.2831853) + k * dot(k, c) * (1.0 - cosA);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv);
  float theta = atan(uv.y, uv.x);

  float tLoop = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  float spark = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);

  vec3 col = vec3(0.0);
  for (int i = 0; i < 10; i++) {
    if (float(i) >= uArcCount) continue;
    float fi = float(i);
    float baseAngle = fi * (6.2831853 / uArcCount) + sin(tLoop * 0.5 + fi) * 0.2;
    float noise = sin(r * 22.0 - tLoop * 3.0 + fi * 2.1) * 0.15 
                + sin(r * 48.0 + tLoop * 5.0) * 0.08;
    noise *= uTurbulence * (1.0 + spark * 1.2);
    float angDist = abs(mod(theta - baseAngle + 3.14159265, 6.2831853) - 3.14159265);
    float arcDist = angDist * r + abs(noise) * (r + 0.15);
    float arc = (0.0022 / (arcDist + 0.0028)) * smoothstep(uRadius + 0.05, 0.05, r);
    vec3 arcColor = mix(vec3(0.1, 0.7, 1.0), vec3(0.7, 0.15, 1.0), hash11(fi * 7.7));
    col += arcColor * arc;
  }

  float core = (0.012 / (r + 0.012)) * (1.0 + spark * 2.0);
  col += vec3(1.0, 0.95, 1.0) * core * 1.5 + vec3(0.2, 0.5, 1.0) * core;
  col *= smoothstep(uRadius, uRadius * 0.65, r);
  col = rgbHue(col, hueShift);
  col = col / (col + vec3(0.8));

  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
