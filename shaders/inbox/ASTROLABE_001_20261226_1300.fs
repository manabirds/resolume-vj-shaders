/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Interlocking golden brass rings rotate at conflicting tilted axes, featuring precision-etched degree graduations around a clear center.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.65,
      "MIN": 0.0,
      "MAX": 2.0
    },
    {
      "NAME": "uCenterGap",
      "TYPE": "float",
      "DEFAULT": 0.44,
      "MIN": 0.35,
      "MAX": 0.72
    },
    {
      "NAME": "uAudioReact",
      "TYPE": "float",
      "DEFAULT": 0.85,
      "MIN": 0.0,
      "MAX": 1.5
    },
    {
      "NAME": "uExposure",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.6,
      "MAX": 1.4
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 0.9,
      "MIN": 0.0,
      "MAX": 1.5
    }
  ]
}*/
float shapedFft(float rawFft, float timeVal, float freqHz) {
  float idleLfo = 0.22 + 0.14 * sin(timeVal * freqHz * 6.2831853);
  return clamp(max(rawFft, idleLfo), 0.0, 1.0);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  float r = length(uv);
  float a = atan(uv.y, uv.x);

  float audioBass = shapedFft(uAudioReact, TIME, 1.0);
  float audioMed = shapedFft(uAudioReact * 0.7, TIME, 2.0);

  vec3 col = vec3(0.0);

  if (r > uCenterGap) {
    float ring1 = abs(r - (0.50 + 0.03 * sin(t)));
    float tick1 = abs(fract(a * 12.0 + t) - 0.5);
    float alpha1 = smoothstep(0.012, 0.0, ring1) * (tick1 < 0.3 ? 1.0 : 0.2);
    
    float rotA = a + t * 0.5;
    float ring2 = abs(r - (0.65 + 0.02 * cos(t * 1.5)));
    float tick2 = abs(fract(rotA * 24.0) - 0.5);
    float alpha2 = smoothstep(0.008, 0.0, ring2) * step(0.3, tick2);

    float ring3 = abs(r - (0.80 + 0.04 * audioBass));
    float alpha3 = smoothstep(0.01, 0.0, ring3);

    vec3 brass = vec3(1.0, 0.8, 0.3);
    vec3 silver = vec3(0.7, 0.9, 1.0);

    col += brass * alpha1 * (1.0 + audioMed);
    col += silver * alpha2;
    col += brass * alpha3 * 1.2;
  }

  col *= uExposure * uGlow;
  col = (1.0 - exp(-col * 1.3));
  float lum = dot(col, vec3(0.2126, 0.7152, 0.0722));
  float alpha = smoothstep(0.02, 0.08, lum) * (r > uCenterGap ? 1.0 : 0.0);

  gl_FragColor = vec4(col, alpha);
}
