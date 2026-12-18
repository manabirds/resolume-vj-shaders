/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Topographic Elevation Contour Lines for Layer 3 LED Overlay",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uLevels", "TYPE": "float", "DEFAULT": 16.0, "MIN": 4.0, "MAX": 40.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.2, "MIN": 0.5, "MAX": 6.0 },
    { "NAME": "uTilt", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 0.8 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float noise(vec2 p) {
  return sin(p.x) * cos(p.y) + 0.5 * sin(p.x * 2.1 + p.y * 1.7) * cos(p.y * 2.3);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
  vec2 tCirc = vec2(cos(t), sin(t));
  
  // Perspective tilt
  vec2 p = uv;
  p.y /= max(1.0 - p.y * uTilt, 0.1);
  p = p * uScale + tCirc * 0.8;
  
  // Elevation height field
  float h = noise(p) + 0.5 * noise(p * 2.3 + vec2(1.2, 3.4));
  h = h * 0.5 + 0.5;
  
  // Screen-space derivative uniform-thickness contour lines
  float lines = h * uLevels;
  float fw = max(fwidth(lines), 0.0001);
  float lineShape = 1.0 - smoothstep(0.0, fw * 1.5, abs(fract(lines) - 0.5));
  
  // Elevation coloring (Cyan low, Gold peaks)
  float boost = pow(clamp(uAudioMid, 0.0, 1.0), 2.5) * 1.5 + (audioMed * 0.8);
  vec3 colLow = vec3(0.0, 0.85, 1.0);
  vec3 colHigh = vec3(1.0, 0.8, 0.2);
  vec3 col = mix(colLow, colHigh, smoothstep(0.4, 0.85, h)) * lineShape;
  col += colHigh * lineShape * smoothstep(0.7, 0.9, h) * boost;
  
  // Black floor clipping and pure black background
  float luma = max(col.r, max(col.g, col.b));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
