/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Right-angle copper traces form a symmetrical network while bright data packets race along the pathways.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uTraceDensity", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 14.0 },
    { "NAME": "uPacketRate", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.2, "MAX": 5.0 },
    { "NAME": "uCenterDim", "TYPE": "float", "DEFAULT": 0.2, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float hash12(vec2 p) {
  p = fract(p * vec2(123.34, 456.21));
  p += dot(p, p + 34.45);
  return fract(p.x * p.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv *= uScale;
  vec2 auv = abs(uv);
  
  float t = mod(TIME * uSpeed * 0.5, 100.0);
  vec2 gridUV = auv * uTraceDensity;
  vec2 cellID = floor(gridUV);
  vec2 cellF = fract(gridUV) - 0.5;
  
  float h = hash12(cellID);
  float trace = min(abs(cellF.x), abs(cellF.y));
  if (h > 0.6) trace = abs(abs(cellF.x + cellF.y) * 0.7071 - 0.25);
  
  float d = trace;
  float aa = max(fwidth(d), 1e-4);
  float line = smoothstep(0.06 + aa, 0.02, d);
  
  float audioBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  float packetPos = fract(h * 7.23 + t * uPacketRate + audioBoost);
  float packet = smoothstep(0.15, 0.0, abs(cellF.x - (packetPos - 0.5))) * line;
  
  vec3 col = vec3(0.0, 0.85, 1.0) * line * uGlow;
  col += vec3(1.0, 0.1, 0.8) * packet * (1.0 + audioBoost * 2.0);
  
  float centerMask = smoothstep(0.1, 0.45, length(uv));
  col *= mix(1.0, centerMask, uCenterDim);
  
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
