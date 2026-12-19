/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Infinite-mirror polygonal neon portal on pitch-black background with audio reactivity.",
  "CREDIT": "Expert VJ Shader",
  "CATEGORIES": ["PORTAL"],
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
  float r = 6.2831853 / n;
  float d = cos(floor(0.5 + a / r) * r - a) * length(p);
  return d;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float audioBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  float loopT = mod(TIME * uSpeed, 8.0) / 8.0;
  float t = loopT * 6.2831853;

  vec3 col = vec3(0.0);
  float depth = 1.6;

  for (int i = 0; i < 12; i++) {
    float fi = float(i);
    float scaleFactor = exp(-fract(fi / 12.0 - t * 0.25) * depth * (1.0 + audioBoost * 0.5));
    
    float angle = uTwist * fi + t * 0.5;
    float co = cos(angle), si = sin(angle);
    mat2 rot = mat2(co, -si, si, co);
    vec2 p = rot * uv * scaleFactor;

    float d = polygonSDF(p, uSides);
    float frame = abs(d - (0.35 + audioBoost * 0.1)) - uFrameWidth;
    
    float intensity = smoothstep(0.008, 0.0, frame);
    
    vec3 neonColor = vec3(
      sin(fi * 0.5 + t) * 0.5 + 0.5,
      cos(fi * 0.3 + t * 0.7) * 0.5 + 0.5,
      1.0
    );
    
    col += neonColor * intensity * scaleFactor;
  }

  col = col / (col + vec3(1.0));
  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = 1.0;
  if (uAlphaMode) {
    alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  }
  gl_FragColor = vec4(col, alpha);
}
