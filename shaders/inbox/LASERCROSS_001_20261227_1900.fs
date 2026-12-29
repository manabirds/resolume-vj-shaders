/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "Razor-sharp laser beams slice diagonally across the viewport from opposing architectural emitters, creating brilliant additive white flare points at every crossing. [Layer3 / Blend: Add or Screen]",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 10.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uSweepAmp", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.1, "MAX": 2.0 },
    { "NAME": "uBeamWidth", "TYPE": "float", "DEFAULT": 0.02, "MIN": 0.005, "MAX": 0.08 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
const float PI = 3.14159265359;

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.xy.x, RENDERSIZE.xy.y);
  float loopProgress = mod(TIME * speed * 0.15, 1.0);
  float t = loopProgress * 2.0 * PI;
  
  vec3 col = vec3(0.0);
  
  const int NUM_BEAMS = 6;
  for(int i = 0; i < NUM_BEAMS; i++) {
    float fi = float(i) * 1.047;
    float angle = fi + sin(t + float(i)) * uSweepAmp;
    vec2 dir = vec2(cos(angle), sin(angle));
    
    float dist = abs(dot(uv, vec2(-dir.y, dir.x)));
    float beam = smoothstep(uBeamWidth, 0.0, dist);
    
    float longitudinal = sin(dot(uv, dir) * uScale + t * 4.0 + float(i)) * 0.5 + 0.5;
    beam *= (longitudinal + 0.5);
    
    vec3 beamCol = 0.5 + 0.5 * cos(2.0 * PI * (vec3(1.0, 0.7, 0.3) * (hueShift + float(i) * 0.15) + vec3(0.0, 0.33, 0.67)));
    col += beamCol * beam * uGlow;
  }
  
  col = (1.0 - exp(-col * 1.3));
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  
  gl_FragColor = vec4(col * alpha, alpha);
}
