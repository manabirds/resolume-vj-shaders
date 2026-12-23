/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Sacred kaleidoscopic mandala geometry with neon laser contours.",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "foldCount", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 16.0 },
    { "NAME": "ringScale", "TYPE": "float", "DEFAULT": 3.5, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "sharpness", "TYPE": "float", "DEFAULT": 15.0, "MIN": 5.0, "MAX": 30.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "audioBoost", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 1.5 }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loop = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  float bass = shapeAudio(audioBass) * audioBoost;
  
  float r = length(uv);
  float a = atan(uv.y, uv.x) + loop * 0.25;
  
  float seg = 6.2831853 / floor(foldCount);
  a = abs(mod(a, seg) - seg * 0.5);
  vec2 p = vec2(cos(a), sin(a)) * r;
  
  float rings = sin(log(r + 0.001) * ringScale - loop * 1.5);
  float petals = cos(p.x * 24.0 * (1.0 + 0.2 * bass)) * sin(p.y * 24.0);
  float d = abs(rings * petals) - 0.08;
  
  float beam = exp(-abs(d) * sharpness);
  beam /= max(fwidth(d) * 2.0, 0.01);
  beam = clamp(beam * 0.08, 0.0, 1.5);
  
  vec3 colA = vec3(0.0, 0.9, 1.0);
  vec3 colB = vec3(1.0, 0.3, 0.7);
  vec3 col = mix(colA, colB, sin(r * 5.0 - loop + hueShift * 6.2831853) * 0.5 + 0.5) * beam;
  col += vec3(1.0) * pow(beam, 4.0) * (0.8 + 1.5 * bass);
  
  float luma = max(col.r, max(col.g, col.b));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
