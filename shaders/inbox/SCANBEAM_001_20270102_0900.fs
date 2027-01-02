/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Razor-focused volumetric laser curtains slice diagonally across a pitch-black void, leaving stretched horizontal anamorphic light streaks at every peak flash.",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 5.0 },
    { "NAME": "uBeamCount", "TYPE": "float", "DEFAULT": 6.0, "MIN": 1.0, "MAX": 16.0 },
    { "NAME": "uSpread", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uSharpness", "TYPE": "float", "DEFAULT": 18.0, "MIN": 4.0, "MAX": 40.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
const int MAX_BEAMS = 16;

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  float lowKick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5) + pow(clamp(audioBass, 0.0, 1.0), 2.5);
  
  int activeCount = int(clamp(uBeamCount, 1.0, float(MAX_BEAMS)));
  vec3 accumCol = vec3(0.0);
  
  for (int i = 0; i < MAX_BEAMS; i++) {
    if (i >= activeCount) break;
    float fi = float(i);
    float phase = fi * (6.2831853 / float(activeCount));
    
    // Rapid whipping scan motion with snappy direction reversal
    float scanAngle = sin(t * 1.5 + phase) * uSpread + 0.45 * cos(t * 0.8 + fi);
    vec2 beamDir = vec2(cos(scanAngle), sin(scanAngle));
    vec2 beamNorm = vec2(-beamDir.y, beamDir.x);
    
    // Beam line distance
    float dist = abs(dot(uv, beamNorm));
    float beamCore = exp(-dist * uSharpness * 3.5);
    float volumetric = exp(-dist * (uSharpness * 0.45)) * 0.35;
    
    // Horizontal anamorphic flare streak
    float horizDist = abs(uv.y - beamDir.y * uv.x);
    float anamorphic = exp(-horizDist * 12.0) * exp(-abs(uv.x) * 1.4) * 0.28;
    
    // Cyan to electric cobalt and hot white flashes
    vec3 beamCol = mix(vec3(0.0, 0.85, 1.0), vec3(0.35, 0.4, 1.0), float(i) / float(activeCount));
    beamCol = mix(beamCol, vec3(1.0, 1.0, 1.0), beamCore * 0.75);
    
    float totalIntensity = (beamCore + volumetric + anamorphic) * (1.0 + lowKick * 1.6);
    accumCol += beamCol * totalIntensity;
  }
  
  // Soft ACES filmic compression to preserve contrast and avoid harsh burnout
  accumCol = (accumCol * (2.51 * accumCol + 0.03)) / (accumCol * (2.43 * accumCol + 0.59) + 0.14);
  accumCol = clamp(accumCol, 0.0, 1.0);
  
  // Black floor threshold
  float luma = dot(accumCol, vec3(0.2126, 0.7152, 0.0722));
  accumCol *= smoothstep(0.02, 0.08, luma);
  
  float alpha = uAlphaMode ? clamp(max(accumCol.r, max(accumCol.g, accumCol.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(accumCol, alpha);
}
