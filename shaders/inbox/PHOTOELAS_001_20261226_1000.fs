/*{
  "ISFVSN": "2.0",
  "TARGET": "FF_SOURCE",
  "DESCRIPTION": "Circular polariscope isochromatic stress fringes bloom along the outer perimeter bezel under cyclic torsional flexing while keeping the center strictly pitch black and transparent. [Layer3 / Blend: Add or Screen]",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.35,
      "MIN": 0.0,
      "MAX": 2.0
    },
    {
      "NAME": "uFringeFreq",
      "TYPE": "float",
      "DEFAULT": 18.0,
      "MIN": 8.0,
      "MAX": 36.0
    },
    {
      "NAME": "uCenterGap",
      "TYPE": "float",
      "DEFAULT": 0.46,
      "MIN": 0.35,
      "MAX": 0.72
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 0.85,
      "MIN": 0.0,
      "MAX": 1.5
    },
    {
      "NAME": "uAudioGain",
      "TYPE": "float",
      "DEFAULT": 0.7,
      "MIN": 0.0,
      "MAX": 2.0
    }
  ]
}*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapedFft(float rawFft, float timeVal, float freqHz) { float idleLfo = 0.22 + 0.14 * sin(timeVal * freqHz * 6.2831853); return clamp(max(rawFft, idleLfo), 0.0, 1.0); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv);
  float theta = atan(uv.y, uv.x);
  
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  float bass = shapedFft(audioBass, TIME, 1.0) * uAudioGain;
  float med = shapedFft(audioMed, TIME, 2.0) * uAudioGain;
  float high = shapedFft(audioHigh, TIME, 3.0) * uAudioGain;
  
  float stress = sin(theta * 4.0 + t + med * 2.0) * 0.5 + 0.5;
  float fringeArg = (r * (uFringeFreq + bass * 4.0) - t * 2.0 + stress * 1.5);
  vec3 fringeColor = cos(fringeArg * vec3(1.0, 1.15, 1.32)) * 0.5 + 0.5;
  
  float mask = smoothstep(uCenterGap, uCenterGap + 0.12, r);
  float edgeGlow = exp(-abs(r - uCenterGap) * 12.0) * (0.5 + 0.5 * high);
  
  vec3 col = fringeColor * mask * uGlow + vec3(0.1, 0.4, 0.8) * edgeGlow;
  col = acesApprox(col);
  
  float lum = dot(col, vec3(0.2126, 0.7152, 0.0722));
  float alpha = smoothstep(0.02, 0.08, lum) * mask;
  
  gl_FragColor = vec4(col * alpha, alpha);
}
