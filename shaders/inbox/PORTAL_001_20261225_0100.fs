/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Infinite-mirror polygonal neon portal on pure pitch-black background.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.6,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uSides",
      "TYPE": "float",
      "DEFAULT": 8.0,
      "MIN": 4.0,
      "MAX": 10.0
    },
    {
      "NAME": "uTwist",
      "TYPE": "float",
      "DEFAULT": 0.35,
      "MIN": -1.5,
      "MAX": 1.5
    },
    {
      "NAME": "uFrameWidth",
      "TYPE": "float",
      "DEFAULT": 0.015,
      "MIN": 0.005,
      "MAX": 0.04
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
float polygonSDF(vec2 p, float n) {
  float a = atan(p.x, p.y) + 3.14159265;
  float b = 6.2831853 / n;
  return cos(floor(0.5 + a / b) * b - a) * length(p);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  float audioBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);

  vec3 col = vec3(0.0);
  for (int i = 0; i < 12; i++) {
    float fi = float(i);
    float z = fract(fi / 12.0 - t * 0.2);
    float scale = exp(-z * 2.5 + audioBoost * 0.2);
    
    float angle = z * uTwist * 6.28;
    float cs = cos(angle), sn = sin(angle);
    mat2 rot = mat2(cs, -sn, sn, cs);
    vec2 p = rot * uv * scale;

    float d = polygonSDF(p, uSides) - (0.4 + z * 0.1);
    float glow = smoothstep(uFrameWidth, 0.0, abs(d)) * (1.0 - z);

    vec3 frameCol = mix(vec3(0.0, 0.8, 1.0), vec3(0.6, 0.2, 1.0), fi / 12.0);
    col += frameCol * glow * (1.5 + audioBoost * 2.0);
  }

  float luma = max(col.r, max(col.g, col.b));
  col *= smoothstep(0.02, 0.08, luma);
  col = (1.0 - exp(-col * 1.3));

  float alpha = 1.0;
  if (uAlphaMode) {
    alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  }

  gl_FragColor = vec4(col, alpha);
}
