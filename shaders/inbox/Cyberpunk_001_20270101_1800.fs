/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "A mainstage EDM festival neon gate frames volumetric laser light ribbons rushing down an infinite corridor. [Layer3 / Blend: Add or Screen]",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    {"NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 4.0},
    {"NAME": "uScale", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.5, "MAX": 3.0},
    {"NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0},
    {"NAME": "uAudioBass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0},
    {"NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true}
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * 0.785398;
  
  // Perspective corridor tunnel
  vec2 p = uv * uScale;
  float r = max(abs(p.x), abs(p.y));
  float z = fract(1.0 / (r + 0.01) - t);
  
  float audioMod = pow(clamp(audioBass, 0.0, 1.0), 2.5) * uAudioBass;
  float gate = smoothstep(0.05, 0.0, abs(r - 0.5)) * z;
  
  vec3 col = vec3(1.0, 0.1, 0.5) * gate * uGlow * (1.0 + audioMod * 2.0);
  col += vec3(0.1, 0.8, 1.0) * smoothstep(0.02, 0.0, abs(r - 0.3)) * z;
  
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
