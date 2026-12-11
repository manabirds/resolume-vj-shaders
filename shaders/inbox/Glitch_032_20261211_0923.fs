/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Neon Cyber Data Stream and Horizontal Slice RGB Split",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "sliceFrequency", "TYPE": "float", "DEFAULT": 16.0, "MIN": 4.0, "MAX": 40.0 },
    { "NAME": "chromaSplit", "TYPE": "float", "DEFAULT": 0.04, "MIN": 0.005, "MAX": 0.12 },
    { "NAME": "streamDensity", "TYPE": "float", "DEFAULT": 18.0, "MIN": 8.0, "MAX": 35.0 },
    { "NAME": "glitchIntensity", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.5 }
  ]
}*/
float hash11(float p) {
  return fract(sin(p * 127.1) * 43758.5453123);
}

float hash21(vec2 p) {
  return fract(sin(dot(p, vec2(12.9898, 78.233))) * 43758.5453);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * glitchIntensity + audioHigh * 0.4;
  
  float sliceId = floor(uv.y * sliceFrequency);
  float sliceShift = (hash11(sliceId + floor(TIME * 6.0)) - 0.5) * 0.15 * beat;
  vec2 suv = uv + vec2(sliceShift, 0.0);
  
  vec3 col = vec3(0.0);
  for(int i = 0; i < 3; i++) {
    float shift = (float(i) - 1.0) * chromaSplit * (1.0 + beat * 2.0);
    vec2 puv = suv + vec2(shift, 0.0);
    
    vec2 grid = floor(puv * streamDensity);
    float charSeed = hash21(grid + floor(TIME * 8.0));
    float isData = step(0.65, charSeed);
    
    float streamLine = smoothstep(0.05, 0.0, abs(fract(puv.x * streamDensity) - 0.5) - 0.35);
    col[i] = isData * streamLine * (0.8 + 0.5 * sin(t + float(i)));
  }
  
  float scanline = sin(uv.y * 300.0) * 0.15 + 0.85;
  col *= scanline;
  
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), alpha);
}
