/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "A central energy sphere emits volatile jagged electric arcs that branch outward into the void, crackling with high-frequency electrical randomness.",
  "INPUTS": [
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 1.5,
      "MIN": 0.0,
      "MAX": 5.0
    },
    {
      "NAME": "uArcCount",
      "TYPE": "float",
      "DEFAULT": 8.0,
      "MIN": 4.0,
      "MAX": 10.0
    },
    {
      "NAME": "uTurbulence",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.2,
      "MAX": 2.5
    },
    {
      "NAME": "uRadius",
      "TYPE": "float",
      "DEFAULT": 0.75,
      "MIN": 0.3,
      "MAX": 1.2
    },
    {
      "NAME": "uAudioHigh",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "uAlphaMode",
      "TYPE": "bool",
      "DEFAULT": true
    }
  ]
}*/
float shapedFft(float rawFft, float timeVal, float freqHz) { float idleLfo = 0.22 + 0.14 * sin(timeVal * freqHz * 6.2831853); return clamp(max(rawFft, idleLfo), 0.0, 1.0); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv);
  float theta = atan(uv.y, uv.x);
  float t = mod(TIME * speed, 8.0);
  float high = shapedFft(uAudioHigh, TIME, 6.0);

  vec3 col = vec3(0.0);
  const int MAX_ARCS = 10;
  for (int i = 0; i < MAX_ARCS; i++) {
    if (float(i) >= uArcCount) continue;
    float angleOffset = float(i) * (6.283185 / 10.0);
    float arcNoise = sin(theta * 3.0 + t * 4.0 + angleOffset * 5.0) * uTurbulence;
    float targetAngle = angleOffset + arcNoise * 0.3;
    float dAngle = abs(mod(theta - targetAngle + 3.14159, 6.283185) - 3.14159);
    
    float spark = smoothstep(0.06 + pow(high, 2.5) * 0.05, 0.0, dAngle) / (r + 0.05);
    col += vec3(0.1, 0.5, 1.0) * spark * 0.15;
    col += vec3(0.8, 0.1, 0.9) * spark * 0.1 * abs(sin(t + float(i)));
  }

  col *= smoothstep(uRadius, uRadius - 0.3, r);
  float luma = dot(col, vec2(0.2126, 0.7152).xyx);
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
