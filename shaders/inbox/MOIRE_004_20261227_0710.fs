/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Dual-layer Z-parallax optical Moire interference pattern combining polar concentric circular waves and rotating line grids with 3-wavelength RGB dispersion and razor-thin laser beams. [Layer3 / Blend: Add or Screen]",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 28.0, "MIN": 5.0, "MAX": 80.0 },
    { "NAME": "uOffset", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uSharpness", "TYPE": "float", "DEFAULT": 12.0, "MIN": 2.0, "MAX": 30.0 },
    { "NAME": "uAudioFFT", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
#ifdef GL_ES
precision highp float;
#endif

const float TAU = 6.28318530718;

float moireLayer(vec2 p, vec2 center, float rotAngle, float density, float sharp) {
  float r = length(p - center);
  float c = cos(rotAngle), s = sin(rotAngle);
  float gridCoord = c * p.x + s * p.y;

  float ringWave = sin(r * density);
  float gridWave = sin(gridCoord * density * 0.92);
  float inter = ringWave * gridWave;

  float fw = max(fwidth(inter), 0.005);
  return exp(-abs(inter) / fw * (sharp * 0.08)) * exp(-abs(inter) * sharp * 0.35);
}

vec3 zParallaxMoire(vec2 uv, float zDepth, float loopAngle, float fftBeat, float disp) {
  float persp = 1.0 / max(zDepth - uv.y * 0.28, 0.35);
  vec2 p = uv * persp;
  vec2 center = vec2(cos(loopAngle), sin(loopAngle)) * (uOffset * 0.45);
  float rotA = loopAngle * 0.5 + fftBeat * 0.45;
  float dens = uDensity * (0.85 + 0.25 * fftBeat);

  float rCh = moireLayer(p + vec2(disp, 0.0), center, rotA, dens, uSharpness);
  float gCh = moireLayer(p, center, rotA + 0.015, dens, uSharpness);
  float bCh = moireLayer(p - vec2(disp, 0.0), center, rotA + 0.03, dens, uSharpness);

  float fog = exp(-(zDepth - 1.0) * 0.85);
  return vec3(rCh, gCh, bCh) * fog;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float fft = pow(clamp(max(uAudioFFT, max(audioBass, audioHigh)), 0.0, 1.0), 2.5);
  float medPhase = pow(clamp(audioMed, 0.0, 1.0), 2.5);

  float loopAngle = mod(TIME * uSpeed, 8.0) * (TAU / 8.0);
  float disp = 0.006 + 0.014 * fft;

  vec3 planeNear = zParallaxMoire(uv, 1.0, loopAngle + medPhase * 0.3, fft, disp);
  vec3 planeFar = zParallaxMoire(uv, 1.55, -loopAngle * 0.5, fft * 0.7, disp * 1.3);

  vec3 tintNear = mix(vec3(0.18, 0.95, 1.0), vec3(1.0, 0.32, 0.86), 0.5 + 0.5 * sin(loopAngle));
  vec3 tintFar = vec3(0.32, 0.55, 1.0);

  vec3 col = planeNear * tintNear * (1.0 + 0.85 * fft) + planeFar * tintFar * 0.65;
  col = (1.0 - exp(-col * 1.3));

  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
