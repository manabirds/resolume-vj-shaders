/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Dynamic RGB Shift & Neon Data Stream Glitch Loop",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uSliceDensity", "TYPE": "float", "DEFAULT": 18.0, "MIN": 5.0, "MAX": 40.0 },
    { "NAME": "uShiftAmount", "TYPE": "float", "DEFAULT": 0.08, "MIN": 0.01, "MAX": 0.25 },
    { "NAME": "uStreamSpeed", "TYPE": "float", "DEFAULT": 3.0, "MIN": 0.5, "MAX": 8.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.3, "MAX": 1.5 }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float hash12(vec2 p) {
  return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453123);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tLoop = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
  vec2 tCirc = vec2(cos(tLoop), sin(tLoop));

  float sliceId = floor(uv.y * uSliceDensity);
  float sliceRand = hash12(vec2(sliceId, floor(tLoop * 2.0)));
  float sliceWiggle = sin(sliceId * 3.1415 + tCirc.x * 4.0) * cos(sliceId * 1.618 + tCirc.y * 3.0);
  float sliceOffset = (sliceRand > 0.6) ? sliceWiggle * uShiftAmount * (1.0 + audioBass * 1.5) : 0.0;

  vec3 col = vec3(0.0);
  for (int c = 0; c < 3; c++) {
    float chOffset = (float(c) - 1.0) * (0.015 + sliceOffset);
    vec2 cuv = uv + vec2(chOffset + sliceOffset, 0.0);

    float streamX = floor(cuv.x * 24.0);
    float streamY = cuv.y * 30.0 + (TIME * uStreamSpeed * (0.8 + 0.4 * hash12(vec2(streamX, 3.4))));
    float streamVal = step(0.65, fract(sin(floor(streamY) * 45.13 + streamX * 19.3) * 837.2));
    streamVal *= exp(-fract(streamY) * 2.5);

    float scanline = sin(cuv.y * 120.0 + tLoop * 5.0) * 0.15 + 0.85;
    float grid = smoothstep(0.02, 0.0, abs(fract(cuv.x * 6.0) - 0.5)) + smoothstep(0.02, 0.0, abs(fract(cuv.y * 6.0) - 0.5));
    
    float chPattern = (streamVal * 1.8 + grid * 0.4) * scanline;
    if (c == 0) col.r += chPattern * 1.1;
    if (c == 1) col.g += chPattern * 0.7;
    if (c == 2) col.b += chPattern * 1.3;
  }

  col *= (0.8 + 0.6 * pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0));
  col *= glowIntensity;
  vec3 hsv = vec3(fract(hueShift + 0.8), 0.75, 1.0);
  col = mix(col, col * hsv2rgb(hsv) * 1.6, 0.6);
  col = col / (col + vec3(1.0));
  gl_FragColor = vec4(col, 1.0);
}
