/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Radial comet trails fly outward at warp speed from a central safe zone, leaving a pitch-black core preserved for foreground logos and text overlays.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.0, "MAX": 5.0 },
    { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 2.5 },
    { "NAME": "uTrailLength", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.1, "MAX": 1.2 },
    { "NAME": "uSpread", "TYPE": "float", "DEFAULT": 0.15, "MIN": 0.02, "MAX": 0.5 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
#ifdef GL_ES
precision mediump float;
#endif

vec3 acesApprox(vec3 x) {
  return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0);
}

float shapeAudio(float a) {
  return pow(clamp(a, 0.0, 1.0), 2.5);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * 0.785398;
  float beat = shapeAudio(uAudioLow);
  
  float r = length(uv);
  if (r < uSpread) {
    gl_FragColor = vec4(0.0);
    return;
  }
  
  float theta = atan(uv.y, uv.x);
  float id = floor(theta * uDensity * 5.0);
  float hash = fract(sin(id * 12.9898) * 43758.5453);
  
  float speedFactor = 1.0 + hash * 3.0 + beat * 2.0;
  float trailPhase = fract(r * 2.0 - t * speedFactor);
  float streak = smoothstep(uTrailLength, 0.0, trailPhase) * smoothstep(uSpread, uSpread + 0.1, r);
  
  vec3 col = vec3(0.1, 0.7, 1.0) * streak * (1.0 + hash);
  col += vec3(0.8, 0.2, 0.9) * streak * 0.5;
  
  col = acesApprox(col);
  
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  luma = smoothstep(0.02, 0.08, luma);
  col *= luma;
  
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
