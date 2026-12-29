/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "Razor-sharp sweeping laser scan beams and stretched volumetric light streaks slice across the pitch-black frame in rhythmic scanning cycles.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 1.2,
      "MIN": 0.0,
      "MAX": 5.0
    },
    {
      "NAME": "uBeamCount",
      "TYPE": "float",
      "DEFAULT": 6.0,
      "MIN": 1.0,
      "MAX": 16.0
    },
    {
      "NAME": "uSpread",
      "TYPE": "float",
      "DEFAULT": 0.65,
      "MIN": 0.0,
      "MAX": 1.5
    },
    {
      "NAME": "uSharpness",
      "TYPE": "float",
      "DEFAULT": 18.0,
      "MIN": 4.0,
      "MAX": 40.0
    },
    {
      "NAME": "uAudioLow",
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
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProgress = mod(TIME * uSpeed * 0.4, 8.0) / 8.0;
  float t = loopProgress * 6.2831853;
  
  vec3 col = vec3(0.0);
  int count = int(uBeamCount + 0.5);
  float audioBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  
  for (int i = 0; i < 16; i++) {
    if (i >= count) continue;
    float fi = float(i);
    float angle = t + fi * (3.14159 / uBeamCount);
    vec2 dir = vec2(cos(angle), sin(angle));
    float d = abs(dot(uv, dir));
    float beam = exp(-d * uSharpness) * (0.8 + 0.5 * sin(t * 2.0 + fi));
    col += vec3(0.2, 0.9, 1.0) * beam * (1.0 + audioBoost);
  }
  
  col = (1.0 - exp(-col * 1.3));
  float lum = dot(col, vec3(0.2126, 0.7152, 0.0722));
  float alpha = 1.0;
  if (uAlphaMode) {
    col *= smoothstep(0.02, 0.08, lum);
    alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
  }
  gl_FragColor = vec4(col, alpha);
}
