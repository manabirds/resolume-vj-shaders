/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "symmetry", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 16.0 },
    { "NAME": "lineGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "rings", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 10.0 },
    { "NAME": "hueOffset", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "pulseScale", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 hsv(float h, float s, float v) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(vec3(h) + K.xyz) * 6.0 - K.www);
  return v * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), s);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed * 0.125, 1.0) * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 5.0) * pulseScale + audioHigh * 0.3;

  float r = length(uv);
  float a = atan(uv.y, uv.x);

  float sym = floor(symmetry);
  float sector = 6.2831853 / sym;
  a = mod(a, sector) - sector * 0.5;
  a = abs(a);

  vec2 p = vec2(cos(a), sin(a)) * r;
  vec3 col = vec3(0.0);

  for (float i = 1.0; i <= 10.0; i += 1.0) {
    if (i > rings) break;
    float rad = i * 0.08 * (1.0 + beat * 0.2);
    float spin = (mod(i, 2.0) == 0.0 ? 1.0 : -1.0) * t * 0.5;
    vec2 pRot = vec2(cos(spin) * p.x - sin(spin) * p.y, sin(spin) * p.x + cos(spin) * p.y);

    // Geometric intersecting circles and petals
    float d1 = abs(length(pRot - vec2(rad, 0.0)) - rad * 0.6);
    float d2 = abs(length(pRot) - rad);
    float d = min(d1, d2);

    float beam = 0.0025 / (d + 0.0035);
    float h = fract(hueOffset + i * 0.1 + t * 0.05);
    col += hsv(h, 0.85, 1.0) * beam * lineGlow;
  }

  // Center sacred starburst
  float star = abs(p.y) / (r + 0.01);
  col += vec3(0.9, 0.95, 1.0) * (0.002 / (star + 0.02)) * lineGlow * (1.0 + beat);

  col = col / (1.0 + col * 0.6);
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
