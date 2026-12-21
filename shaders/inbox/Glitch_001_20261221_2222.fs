/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "Dynamic full-screen RGB chromatic split waves, fast scrolling neon cyber data-streams, and horizontal slice displacements.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uGlitchIntensity",
      "TYPE": "float",
      "DEFAULT": 0.5,
      "MIN": 0.0,
      "MAX": 2.0
    },
    {
      "NAME": "uDensity",
      "TYPE": "float",
      "DEFAULT": 10.0,
      "MIN": 2.0,
      "MAX": 30.0
    },
    {
      "NAME": "uAudioBass",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    }
  ]
}*/
float shapeAudio(float a) {
  return pow(clamp(a, 0.0, 1.0), 2.5);
}

float random(vec2 st) {
  return fract(sin(dot(st.xy, vec2(12.9898, 78.233))) * 43758.5453123);
}

void main(void) {
  vec2 uv = gl_FragCoord.xy / RENDERSIZE.xy;
  float t = mod(TIME * uSpeed, 8.0);

  float bass = shapeAudio(uAudioBass);
  float slice = floor(uv.y * uDensity * 4.0) / (uDensity * 4.0);
  float glitchFactor = step(0.85, random(vec2(slice, floor(t * 5.0)))) * uGlitchIntensity * (1.0 + bass * 2.0);
  
  vec2 shiftedUV = uv;
  shiftedUV.x += (random(vec2(t, slice)) - 0.5) * 0.1 * glitchFactor;

  // Neon stream pattern
  float stream = step(0.9, fract(shiftedUV.y * uDensity + t * 3.0));
  float colR = stream * step(0.2, fract(shiftedUV.x * 20.0 - t));
  float colG = stream * step(0.2, fract(shiftedUV.x * 20.0 - t + 0.05));
  float colB = stream * step(0.2, fract(shiftedUV.x * 20.0 - t + 0.1));

  vec3 col = vec3(colR, colG * 0.8, colB * 1.2);
  
  // Background grid structure
  vec2 gridUV = fract(uv * vec2(10.0, uDensity));
  float grid = (step(0.95, gridUV.x) + step(0.95, gridUV.y)) * 0.2;
  col += vec3(0.0, 0.4, 0.8) * grid;

  // Chromatic dispersion offset
  float rChannel = step(0.5, sin((shiftedUV.x + 0.02 * glitchFactor) * 20.0 + t * 4.0));
  float bChannel = step(0.5, sin((shiftedUV.x - 0.02 * glitchFactor) * 20.0 + t * 4.0));
  col.r += rChannel * 0.5;
  col.b += bChannel * 0.5;

  col *= (0.8 + 0.4 * bass);

  gl_FragColor = vec4(col, 1.0);
}
