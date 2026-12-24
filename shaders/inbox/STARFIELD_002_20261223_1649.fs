/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Radial Comet Warp Trails [Layer3 / Blend: Add or Screen]",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.0, "MAX": 5.0 },
    { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 2.5 },
    { "NAME": "uTrailLength", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.1, "MAX": 1.2 },
    { "NAME": "uSpread", "TYPE": "float", "DEFAULT": 0.15, "MIN": 0.02, "MAX": 0.5 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float hash12(vec2 p) {
  vec3 p3 = fract(vec3(p.xyx) * 0.1031);
  p3 += dot(p3, p3.yzx + 33.33);
  return fract((p3.x + p3.y) * p3.z);
}

float sdSeg(vec2 p, vec2 a, vec2 b) {
  vec2 pa = p - a, ba = b - a;
  float h = clamp(dot(pa, ba) / dot(ba, ba), 0.0, 1.0);
  return length(pa - ba * h);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv);
  float theta = atan(uv.y, uv.x);

  float kick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  float loopT = mod(TIME * uSpeed, 8.0) / 8.0;
  vec3 col = vec3(0.0);
  
  const int LAYERS = 4;
  for(int l = 0; l < LAYERS; l++) {
    float fl = float(l);
    float sectors = floor((36.0 + fl * 16.0) * uDensity);
    float sectorAngle = 6.2831853 / sectors;
    float sId = floor((theta + 3.14159265) / sectorAngle);
    float sectorCenter = (sId + 0.5) * sectorAngle - 3.14159265;
    
    float h1 = hash12(vec2(sId, fl * 17.3));
    float h2 = hash12(vec2(fl * 43.1, sId));
    
    // Progress along radial line from safe radius uSpread to outer perimeter
    float speedMod = 0.8 + 0.5 * h2 + kick * 0.8;
    float prog = fract(loopT * speedMod + h1);
    float radHead = uSpread + prog * prog * 1.5;
    float radTail = max(uSpread, radHead - uTrailLength * (0.2 + 0.8 * prog));
    
    vec2 dir = vec2(cos(sectorCenter), sin(sectorCenter));
    vec2 pHead = dir * radHead;
    vec2 pTail = dir * radTail;
    
    float d = sdSeg(uv, pTail, pHead);
    float dHead = length(uv - pHead);
    
    vec3 trailCol = mix(vec3(0.1, 0.8, 1.0), vec3(0.8, 0.3, 1.0), h1);
    if(h2 > 0.85) trailCol = vec3(0.9, 0.95, 1.0);
    
    float core = 1.0 - smoothstep(0.0, max(fwidth(d) * 1.2, 0.002), d);
    float glow = (0.0015 / (d + 0.003)) * smoothstep(radTail - 0.05, radHead, r);
    float spark = (0.0025 / (dHead + 0.003)) * (1.0 + kick * 1.5);
    
    float fade = smoothstep(uSpread, uSpread + 0.06, radHead) * (1.0 - smoothstep(1.3, 1.6, radHead));
    col += (trailCol * (core * 2.0 + glow) + vec3(1.0) * spark) * fade;
  }

  // Central safe zone protection
  col *= smoothstep(uSpread * 0.7, uSpread * 1.2, r);
  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
