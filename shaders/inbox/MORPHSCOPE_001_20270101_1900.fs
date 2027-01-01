/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "A green phosphor oscilloscope trace smoothly transforms between a smooth circle and a multi-pointed star. [Layer3 / Blend: Add or Screen]",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.4,
      "MIN": 0.0,
      "MAX": 2.0
    },
    {
      "NAME": "uPoints",
      "TYPE": "float",
      "DEFAULT": 5.0,
      "MIN": 3.0,
      "MAX": 9.0
    },
    {
      "NAME": "uMorph",
      "TYPE": "float",
      "DEFAULT": 0.55,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "uCenterGap",
      "TYPE": "float",
      "DEFAULT": 0.44,
      "MIN": 0.35,
      "MAX": 0.72
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 0.9,
      "MIN": 0.0,
      "MAX": 1.5
    },
    {
      "NAME": "uAudioGain",
      "TYPE": "float",
      "DEFAULT": 0.75,
      "MIN": 0.0,
      "MAX": 2.0
    }
  ]
}*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapedFft(float rawFft, float timeVal, float freqHz) { float idleLfo = 0.22 + 0.14 * sin(timeVal * freqHz * 6.2831853); return clamp(max(rawFft, idleLfo), 0.0, 1.0); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProg = mod(TIME * uSpeed, 8.0) / 8.0;
  float t = loopProg * 6.2831853;
  float med = shapedFft(audioMed, TIME, 2.0) * uAudioGain;

  float r = length(uv);
  float theta = atan(uv.y, uv.x);
  
  float morphVal = uMorph + sin(t) * 0.2 + med * 0.3;
  float starMod = cos(theta * uPoints) * morphVal;
  float targetRadius = 0.35 + starMod * 0.12;

  float dist = abs(r - targetRadius);
  float trace = uGlow / (dist * 250.0 + 0.01);

  vec3 col = vec3(0.1, 1.0, 0.6) * trace;
  if (r < uCenterGap) col = vec3(0.0);

  col = acesApprox(col);
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  luma = smoothstep(0.02, 0.08, luma);
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col * luma, alpha);
}
