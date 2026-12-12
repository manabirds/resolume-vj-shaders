/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Cyber RGB Slice Data Glitch Loop",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "sliceDensity", "TYPE": "float", "DEFAULT": 16.0, "MIN": 4.0, "MAX": 40.0 },
    { "NAME": "rgbSplitMax", "TYPE": "float", "DEFAULT": 0.04, "MIN": 0.0, "MAX": 0.12 },
    { "NAME": "dataColor", "TYPE": "color", "DEFAULT": [0.0, 1.0, 0.75, 1.0] },
    { "NAME": "glitchBeatSync", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "scanlineAlpha", "TYPE": "float", "DEFAULT": 0.25, "MIN": 0.0, "MAX": 0.8 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float hash11(float p) {
  return fract(sin(p * 127.1) * 43758.5453123);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  
  // Seamless 8-second time cycle
  float loopProg = mod(TIME * speed, 8.0) / 8.0;
  float loopAngle = loopProg * 6.2831853;
  float beatHop = pow(sin(phase * 3.14159265), 6.0) * glitchBeatSync + audioBass * 0.5;

  // Slice displacement based on stepped Y
  float sliceY = floor(uv.y * sliceDensity);
  float sliceRand = hash11(sliceY + floor(loopProg * 32.0)); // stepped changes within 8s cycle
  
  // Horizontal slice shift
  float hShift = (sliceRand - 0.5) * rgbSplitMax * 2.0 * (0.3 + beatHop);
  vec2 p = uv + vec2(hShift, 0.0);

  // Digital cyber grid data background
  float gridX = floor(p.x * 24.0);
  float charNoise = hash11(gridX + sliceY * 31.0 + floor(loopProg * 16.0));
  float stream = step(0.65, charNoise);

  // RGB Split extraction
  float split = rgbSplitMax * (0.5 + beatHop * 0.8);
  
  // Center framing geometric glyph/emblem
  float dR = length(p + vec2(split, 0.0)) - 0.4;
  float dG = length(p) - 0.4;
  float dB = length(p - vec2(split, 0.0)) - 0.4;

  float rChan = smoothstep(0.02, 0.0, abs(dR)) + stream * 0.7;
  float gChan = smoothstep(0.02, 0.0, abs(dG)) + stream * 0.4;
  float bChan = smoothstep(0.02, 0.0, abs(dB)) + stream * 0.9;

  vec3 col = vec3(rChan, gChan, bChan);
  col *= dataColor.rgb * 1.3;

  // CRT Scanlines
  float scanline = sin(gl_FragCoord.y * 1.5) * scanlineAlpha;
  col -= vec3(scanline);

  // Hue shift transformation
  if (hueShift > 0.01) {
    float a = hueShift * 6.2831853;
    mat3 rotHue = mat3(0.299, 0.587, 0.114, 0.299, 0.587, 0.114, 0.299, 0.587, 0.114) +
                  cos(a) * mat3(0.701, -0.587, -0.114, -0.299, 0.413, -0.114, -0.300, -0.588, 0.886) +
                  sin(a) * mat3(-0.168, -0.330, 0.497, -0.328, 0.035, 0.292, 1.250, -1.050, -0.203);
    col = clamp(rotHue * col, 0.0, 2.0);
  }

  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
