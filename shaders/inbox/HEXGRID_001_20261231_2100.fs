/*{
  "ISFVSN": "2.0",
  "TARGET": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Glowing hexagonal cells light up sequentially as energy waves ripple outward across the tessellated field.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 7.0, "MIN": 3.0, "MAX": 18.0 },
    { "NAME": "uEdgeWidth", "TYPE": "float", "DEFAULT": 0.04, "MIN": 0.01, "MAX": 0.12 },
    { "NAME": "uWaveMode", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float shapeAudio(float a) {
  return pow(clamp(a, 0.0, 1.0), 2.5);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = TIME * uSpeed;
  float audioMod = shapeAudio(uAudioMid);

  vec2 p = uv * uScale;
  p.x *= 1.15;
  
  vec2 q = vec2(p.x * 1.5, p.y * 1.7320508);
  vec2 f = fract(q) - 0.5;
  
  float hexSdf = max(abs(f.x), abs(f.x * 0.5 + f.y * 0.8660254));
  float edge = smoothstep(0.5 - uEdgeWidth, 0.5, hexSdf);

  float wave = sin(length(uv) * 10.0 - t * 3.0);
  float cellGlow = smoothstep(0.2, 0.8, wave) * (1.0 + audioMod * 2.0);

  vec3 col = mix(vec3(0.0, 0.5, 1.0), vec3(0.8, 0.1, 0.9), uWaveMode);
  col *= (1.0 - edge) * cellGlow * 1.5;

  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = 1.0;
  if (uAlphaMode) {
    alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
  }
  gl_FragColor = vec4(col, alpha);
}
