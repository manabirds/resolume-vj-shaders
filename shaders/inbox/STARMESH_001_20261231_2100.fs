/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Intricate symmetrical sacred-geometry star polygon wireframes frame a clean pitch-black center logo safe zone.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.35, "MAX": 0.7 },
    { "NAME": "uVertices", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 16.0 },
    { "NAME": "uChordStep", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 6.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
#ifdef GL_ES
precision highp float;
#endif

float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv /= uScale;
  float r = length(uv);
  float a = atan(uv.y, uv.x);
  float t = TIME * uSpeed * 0.4;
  float bass = shapeAudio(audioBass + uAudioLow);
  
  vec3 col = vec3(0.0);
  
  if (r > uCenterGap) {
    float segAngle = 6.2831853 / uVertices;
    float sector = mod(a + t, segAngle) - segAngle * 0.5;
    float polyEdge = abs(sector) * r;
    
    float mesh = smoothstep(0.012, 0.002, abs(polyEdge - 0.25)) + smoothstep(0.01, 0.001, abs(r - 0.75));
    vec3 meshColor = mix(vec3(0.0, 0.85, 1.0), vec3(0.8, 0.2, 0.9), sin(a * uChordStep + t) * 0.5 + 0.5);
    
    col += meshColor * mesh * uGlow * (1.2 + bass * 2.0);
  }
  
  col = col / (1.0 + col);
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
