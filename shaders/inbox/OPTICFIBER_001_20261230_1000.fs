/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Delicate optical fiber strands sway gently outward from a guaranteed pitch-black central disk, carrying pinpoint light sparks that flare sharply at each outer tip.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.35, "MAX": 0.7 },
    { "NAME": "uFiberCount", "TYPE": "float", "DEFAULT": 48.0, "MIN": 24.0, "MAX": 72.0 },
    { "NAME": "uTipCurl", "TYPE": "float", "DEFAULT": 0.25, "MIN": 0.0, "MAX": 0.8 },
    { "NAME": "uPulseRate", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 5.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv /= max(uScale, 0.1);
  float r = length(uv);
  float phi = atan(uv.y, uv.x);
  
  float tLoop = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
  float kick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  
  float strandSector = 6.2831853 / floor(uFiberCount);
  float strandIdx = floor((phi + 3.14159265) / strandSector);
  float strandPhi = (strandIdx + 0.5) * strandSector - 3.14159265;
  
  float sway = sin(tLoop + strandIdx * 0.7) * 0.05 * (r - uCenterGap) * uTipCurl;
  float dTheta = (phi - strandPhi) - sway;
  float distStrand = abs(dTheta * r);
  
  float lineAA = fwidth(distStrand);
  float strandCore = 1.0 - smoothstep(0.001, max(lineAA * 1.5, 0.0035), distStrand);
  float strandGlow = exp(-distStrand * 45.0) * uGlow;
  
  float pulsePhase = mod(r * 3.5 - tLoop * uPulseRate + strandIdx * 0.35, 1.0);
  float pulse = exp(-pulsePhase * 9.0) * (1.0 + kick * 2.5);
  
  float tipDist = length(uv - vec2(cos(strandPhi + sway), sin(strandPhi + sway)) * 0.72);
  float tipSpark = exp(-tipDist * 60.0) * (1.5 + 2.0 * kick);
  
  vec3 cyan = vec3(0.0, 0.85, 1.0);
  vec3 emerald = vec3(0.05, 1.0, 0.65);
  vec3 white = vec3(1.0, 1.0, 1.0);
  
  vec3 strandCol = mix(cyan, emerald, sin(strandIdx * 0.5) * 0.5 + 0.5);
  vec3 col = strandCol * (strandCore * 1.8 + strandGlow * 0.8) * (0.4 + pulse * 1.2);
  col += white * tipSpark;
  
  float mask = smoothstep(uCenterGap, uCenterGap + 0.04, r);
  col *= mask;
  
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
