/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A vertical column of motorized kinetic LED halo rings tilts in traveling sinusoidal choreography while addressable luminous arc segments chase around each ring over black.",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.5, "MAX": 2.5 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.95, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "uTiltAmp", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.1, "MAX": 0.8 },
    { "NAME": "uSegCount", "TYPE": "float", "DEFAULT": 18.0, "MIN": 6.0, "MAX": 36.0 },
    { "NAME": "uChaseSpeed", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
const int NUM_RINGS = 7;

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv *= uScale;
  
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  float lowKick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5) + pow(clamp(audioBass, 0.0, 1.0), 2.5);
  
  vec3 accumCol = vec3(0.0);
  
  for (int i = 0; i < NUM_RINGS; i++) {
    float fi = float(i);
    float normIdx = (fi - 3.0) / 3.0;
    float ringY = normIdx * 0.32 + sin(t + fi * 0.8) * 0.05;
    
    // Choreographed tilt angle & 3D elliptical compression
    float tilt = sin(t * 1.2 + fi * 0.65) * uTiltAmp;
    float ySquash = max(abs(cos(tilt)), 0.18);
    
    vec2 p = vec2(uv.x, (uv.y - ringY) / ySquash);
    float r = length(p);
    float theta = atan(p.y, p.x);
    
    // Ellipse radius
    float ringR = 0.34 + 0.06 * sin(fi * 1.4);
    float d = abs(r - ringR);
    float fw = max(fwidth(d), 0.001);
    float edge = smoothstep(fw * 2.0, 0.0, d) + exp(-d * 22.0) * 0.5;
    
    // DMX pixel segmentation along ring perimeter
    float segPhase = theta / 6.2831853 + 0.5;
    float cellId = floor(segPhase * uSegCount);
    float cellHash = fract(sin(cellId * 127.1 + fi * 71.3) * 43758.5453);
    float chase = mod(cellHash + t * uChaseSpeed * 0.15 + fi * 0.2, 1.0);
    float segLit = smoothstep(0.4, 0.95, chase);
    
    // Palette: silver-white, electric cyan, royal sapphire depth attenuation
    vec3 ringBaseCol = mix(vec3(0.0, 0.75, 1.0), vec3(0.3, 0.5, 1.0), normIdx * 0.5 + 0.5);
    ringBaseCol = mix(ringBaseCol, vec3(1.0, 1.0, 1.0), segLit * 0.85);
    
    float depthFade = 0.7 + 0.3 * cos(tilt);
    accumCol += ringBaseCol * edge * (0.35 + segLit * 1.2) * depthFade;
  }
  
  accumCol *= (uGlow + lowKick * 1.5);
  accumCol = accumCol / (1.0 + accumCol);
  
  float luma = dot(accumCol, vec3(0.2126, 0.7152, 0.0722));
  accumCol *= smoothstep(0.02, 0.08, luma);
  
  float alpha = uAlphaMode ? clamp(max(accumCol.r, max(accumCol.g, accumCol.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(accumCol, alpha);
}
