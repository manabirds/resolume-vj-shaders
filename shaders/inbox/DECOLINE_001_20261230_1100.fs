/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Sleek stepped Art Deco ziggurat arches and razor-fine diagonal chevrons frame a generous pitch-black center marquee sanctuary, glimmering as synchronized gilded light trims climb smoothly toward the crown.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.4, "MAX": 2.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.42, "MIN": 0.35, "MAX": 0.7 },
    { "NAME": "uStepCount", "TYPE": "float", "DEFAULT": 5.0, "MIN": 3.0, "MAX": 8.0 },
    { "NAME": "uRayCount", "TYPE": "float", "DEFAULT": 9.0, "MIN": 4.0, "MAX": 16.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

float sdSeg(vec2 p, vec2 a, vec2 b) {
  vec2 pa = p - a, ba = b - a;
  float h = clamp(dot(pa, ba) / max(dot(ba, ba), 1e-5), 0.0, 1.0);
  return length(pa - ba * h);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * 0.78539816339;
  float aLow = shapeAudio(uAudioLow);
  
  vec2 p = vec2(abs(uv.x), uv.y);
  vec3 col = vec3(0.0);
  
  const int MAX_STEPS = 6;
  for (int i = 0; i < MAX_STEPS; i++) {
    if (float(i) >= uStepCount) break;
    float fi = float(i);
    float xStep = (uCenterGap + fi * 0.06) * uScale;
    float yCeil = (0.2 + fi * 0.05) * uScale;
    
    // Stepped vertical column and horizontal lintel
    float dVert = sdSeg(p, vec2(xStep, -0.6), vec2(xStep, yCeil));
    float dHoriz = sdSeg(p, vec2(xStep, yCeil), vec2(xStep + 0.06 * uScale, yCeil));
    float dStep = min(dVert, dHoriz);
    
    float climb = fract(t * 0.8 - fi * 0.15 + aLow * 0.3);
    float chase = exp(-abs(p.y - (-0.6 + climb * (yCeil + 0.6))) * 18.0);
    
    float aa = max(fwidth(dStep), 0.001);
    float line = smoothstep(aa * 1.5, 0.0, dStep);
    float glow = exp(-dStep * 60.0) * uGlow;
    
    vec3 gold = mix(vec3(0.9, 0.75, 0.4), vec3(0.4, 0.9, 1.0), fi * 0.15);
    col += (gold * line * 1.8 + gold * glow * (0.8 + chase * 1.5));
  }
  
  // Corner sunburst rays
  const int MAX_RAYS = 12;
  for (int j = 0; j < MAX_RAYS; j++) {
    if (float(j) >= uRayCount) break;
    float ang = float(j) * (1.5707963 / uRayCount);
    vec2 rayDir = vec2(cos(ang), sin(ang));
    vec2 origin = vec2(uCenterGap * uScale, -0.55);
    float dRay = sdSeg(p, origin, origin + rayDir * 0.45 * uScale);
    
    float rayLine = smoothstep(0.002, 0.0, dRay);
    col += vec3(0.95, 0.9, 0.7) * rayLine * 0.7 * uGlow;
  }
  
  // Center safe zone mask
  col *= smoothstep(uCenterGap * uScale - 0.02, uCenterGap * uScale + 0.04, p.x);
  
  col = col / (1.0 + col);
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
