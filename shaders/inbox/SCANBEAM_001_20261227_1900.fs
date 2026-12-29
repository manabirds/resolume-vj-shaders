/*{
  "ISFVSN": "2.0",
  "CATEGORIES": ["SCANBEAM"],
  "DESCRIPTION": "Razor-sharp laser scan beams sweep in circular radar patterns across pitch-black space, leaving stretched volumetric light streaks in their wake. [Layer3 / Blend: Add or Screen]",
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
  float r = length(uv);
  float theta = atan(uv.y, uv.x);

  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  float audioKick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);

  vec3 col = vec3(0.0);
  for (float i = 0.0; i < 16.0; i++) {
    if (i >= uBeamCount) break;
    float beamAngle = t + i * (6.2831853 / uBeamCount);
    float diff = mod(theta - beamAngle + 3.14159265, 6.2831853) - 3.14159265;
    
    float beam = exp(-abs(diff) * uSharpness) * smoothstep(1.0, 0.1, r);
    beam *= (1.0 + audioKick);
    
    vec3 beamColor = mix(vec3(0.0, 0.9, 1.0), vec3(0.8, 0.2, 1.0), i / uBeamCount);
    col += beamColor * beam;
  }

  col = (1.0 - exp(-col * 1.3));
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  luma = smoothstep(0.02, 0.08, luma);
  col *= luma;

  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
