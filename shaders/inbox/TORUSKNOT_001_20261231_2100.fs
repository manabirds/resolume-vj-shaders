/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] An interwoven 3D parametric torus knot neon tube loops continuously through space with smooth chromatic rim glow.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uKnotP", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 7.0 },
    { "NAME": "uKnotQ", "TYPE": "float", "DEFAULT": 5.0, "MIN": 1.0, "MAX": 9.0 },
    { "NAME": "uTubeRadius", "TYPE": "float", "DEFAULT": 0.015, "MIN": 0.005, "MAX": 0.04 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.4, "MAX": 1.6 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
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
  float t = TIME * uSpeed * 0.4;
  float midPulse = shapeAudio(audioMid + uAudioMid);
  
  vec3 col = vec3(0.0);
  float minDist = 10.0;
  float colorIndex = 0.0;
  
  // 40-segment parametric torus knot constant loop
  for (int i = 0; i < 40; i++) {
    float phi = float(i) * 0.15707963;
    float r0 = 0.35 + 0.1 * cos(uKnotQ * phi + t);
    float x = r0 * cos(uKnotP * phi);
    float y = r0 * sin(uKnotP * phi);
    float z = 0.15 * sin(uKnotQ * phi);
    
    // 3-axis rotation
    float ca = cos(t), sa = sin(t);
    float cb = cos(t * 0.7), sb = sin(t * 0.7);
    vec3 p3 = vec3(x * ca - y * sa, x * sa + y * ca, z);
    p3.xy *= cb;
    
    vec2 p2 = p3.xy;
    float dist = length(uv - p2);
    if (dist < minDist) {
      minDist = dist;
      colorIndex = float(i) / 40.0;
    }
  }
  
  float tube = smoothstep(uTubeRadius * (1.0 + midPulse * 0.5), 0.001, minDist);
  vec3 tubeColor = mix(vec3(0.0, 0.85, 1.0), vec3(0.9, 0.15, 0.9), colorIndex);
  col += tubeColor * tube * (1.5 + midPulse * 2.0);
  
  col = col / (1.0 + col);
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
