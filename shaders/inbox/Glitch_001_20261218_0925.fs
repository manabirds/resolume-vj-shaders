/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Dynamic RGB shift slice waves and neon datastream",
  "CREDIT": "Resolume Expert",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uDisplace", "TYPE": "float", "DEFAULT": 0.08, "MIN": 0.0, "MAX": 0.3 },
    { "NAME": "uStreamDensity", "TYPE": "float", "DEFAULT": 24.0, "MIN": 6.0, "MAX": 60.0 },
    { "NAME": "uAudioFFT", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float hash11(float p) { return fract(sin(p * 127.1) * 43758.5453123); }

float stream(vec2 uv, float t) {
  vec2 id = floor(uv);
  vec2 gv = fract(uv);
  float speed = hash11(id.x * 23.4) * 2.0 + 1.0;
  float head = fract(t * speed * 0.2 + hash11(id.x));
  float trail = smoothstep(0.8, 0.0, abs(gv.y - head));
  float line = smoothstep(0.15, 0.0, abs(gv.x - 0.5));
  return trail * line;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  float fft = pow(clamp(uAudioFFT + audioHigh, 0.0, 1.0), 2.5);

  // Horizontal slice displacement
  float sliceId = floor(uv.y * 14.0);
  float sliceOffset = (hash11(sliceId + floor(sin(t * 8.0) * 4.0)) - 0.5) * (uDisplace + fft * 0.2);
  uv.x += sliceOffset;

  vec2 p = uv * vec2(uStreamDensity, uStreamDensity * 0.5);
  float shift = 0.04 * (1.0 + fft * 2.0);

  float r = stream(p + vec2(shift, 0.0), t);
  float g = stream(p, t);
  float b = stream(p - vec2(shift, 0.0), t);

  vec3 col = vec3(r * 1.2, g * 0.9, b * 1.5);
  col += vec3(0.0, 1.0, 0.8) * g * 0.5;

  float luma = max(col.r, max(col.g, col.b));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
