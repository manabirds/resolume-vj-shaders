/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Kinetic Stage Lighting Rig Glowing Bars",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uBarCount", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 12.0 },
    { "NAME": "uSpread", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.3, "MAX": 1.4 },
    { "NAME": "uStrobe", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float segDist(vec2 p, vec2 a, vec2 b) {
  vec2 pa = p - a, ba = b - a;
  float h = clamp(dot(pa, ba) / dot(ba, ba), 0.0, 1.0);
  return length(pa - ba * h);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = (mod(TIME * uSpeed, 8.0) / 8.0) * 6.2831853;
  float hFlash = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5) + pow(clamp(audioHigh, 0.0, 1.0), 2.5) * 0.8;

  vec2 p = vec2(abs(uv.x), uv.y);
  vec3 col = vec3(0.0);

  for (int i = 0; i < 12; i++) {
    if (float(i) >= uBarCount) continue;
    float fi = float(i);
    float xPos = (fi + 0.5) / uBarCount * uSpread;
    
    // Kinetic tilt and vertical slide phase
    float phaseOff = fi * 0.785398;
    float yOff = sin(t + phaseOff) * 0.22;
    float tilt = cos(t * 1.5 + phaseOff) * 0.18;
    
    // Segment endpoints
    vec2 pA = vec2(xPos - tilt, -0.22 + yOff);
    vec2 pB = vec2(xPos + tilt, 0.22 + yOff);
    
    float d = segDist(p, pA, pB);
    
    // Chase blink duty
    float chase = sin(t * 3.0 - fi * 0.9);
    float activeBar = mix(1.0, step(0.0, chase), uStrobe);
    
    float glow = (0.0055 * (1.0 + hFlash * 1.2)) / (d + 0.002) * activeBar;
    vec3 barCol = mix(vec3(0.0, 0.85, 1.0), vec3(1.0, 0.7, 0.1), fi / 12.0);
    vec3 coreCol = vec3(1.0) * pow(clamp(1.0 - d / 0.012, 0.0, 1.0), 3.0) * (1.0 + hFlash * 2.0);
    
    col += (barCol * glow + coreCol) * activeBar;
  }

  // ACES style tonemapping
  col = (col * (2.51 * col + 0.03)) / (col * (2.43 * col + 0.59) + 0.14);
  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = 1.0;
  if (uAlphaMode) {
    alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  }
  gl_FragColor = vec4(col, alpha);
}
