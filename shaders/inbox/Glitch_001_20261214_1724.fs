/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Dynamic RGB Shift & Neon Data Stream Glitch",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "sliceDensity", "TYPE": "float", "DEFAULT": 30.0, "MIN": 10.0, "MAX": 80.0 },
    { "NAME": "rgbDisplacement", "TYPE": "float", "DEFAULT": 0.05, "MIN": 0.01, "MAX": 0.15 },
    { "NAME": "streamCount", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 30.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "glitchPulse", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.1, "MAX": 1.5 }
  ]
}*/
float hash12(vec2 p) {
  vec3 p3 = fract(vec3(p.xyx) * 0.1031);
  p3 += dot(p3, p3.yzx + 33.33);
  return fract((p3.x + p3.y) * p3.z);
}

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0/3.0, 1.0/3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0);

  float sliceId = floor(uv.y * sliceDensity);
  float sliceRand = hash12(vec2(sliceId, floor(t * 4.0)));
  float isGlitching = step(0.72, sliceRand);
  float shiftX = isGlitching * (sliceRand - 0.5) * rgbDisplacement * (1.0 + 2.0 * beat + audioBass);

  vec2 uvR = uv + vec2(shiftX, 0.0);
  vec2 uvG = uv;
  vec2 uvB = uv - vec2(shiftX, 0.0);

  float colId = floor(uv.x * streamCount);
  float streamRand = hash12(vec2(colId, 3.14));
  float streamY = fract(uv.y * 1.5 - t * (1.0 + streamRand) + streamRand * 7.0);
  float streamBeam = smoothstep(0.08, 0.0, abs(fract(uv.x * streamCount) - 0.5)) * exp(-streamY * 4.0);

  float crossGrid = step(0.96, fract(uv.x * 20.0)) + step(0.96, fract(uv.y * 20.0));
  float scanline = sin(uv.y * 300.0 + t * 10.0) * 0.15;

  float shapeR = streamBeam + crossGrid * step(0.5, hash12(uvR + sin(t)));
  float shapeG = streamBeam * 0.8 + crossGrid * step(0.5, hash12(uvG));
  float shapeB = streamBeam * 1.2 + crossGrid * step(0.5, hash12(uvB - cos(t)));

  vec3 col = vec3(shapeR, shapeG, shapeB) * glitchPulse * (0.8 + 0.5 * audioHigh);
  col += vec3(scanline) * isGlitching;

  vec3 tint = hsv2rgb(vec3(fract(uv.y * 0.4 + hueShift), 0.85, 1.0));
  col *= tint;

  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), alpha);
}
