/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "Slender vertical architectural light pillars strobe luminous energy packets upward past a clean center gap. [Layer3 / Blend: Add or Screen]",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 6.0,
      "MIN": 2.0,
      "MAX": 15.0
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 1.2,
      "MIN": 0.2,
      "MAX": 2.5
    },
    {
      "NAME": "uTubeCount",
      "TYPE": "float",
      "DEFAULT": 10.0,
      "MIN": 4.0,
      "MAX": 24.0
    },
    {
      "NAME": "uCenterGap",
      "TYPE": "float",
      "DEFAULT": 0.4,
      "MIN": 0.2,
      "MAX": 0.8
    },
    {
      "NAME": "uDirection",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": -1.0,
      "MAX": 1.0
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
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.xy.x, RENDERSIZE.xy.y);
    if (abs(uv.x) < uCenterGap && abs(uv.y) < 0.3) {
        gl_FragColor = vec4(0.0);
        return;
    }
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float xId = floor(uv.x * uTubeCount);
    float cellX = fract(uv.x * uTubeCount) - 0.5;
    float yPhase = uv.y * uScale + t * uDirection * 4.0;
    float pulse = sin(yPhase + xId) * 0.5 + 0.5;
    pulse += shapeAudio(uAudioLow) * 0.7;
    float tube = smoothstep(0.15, 0.02, abs(cellX));
    float intensity = tube * pow(pulse, 2.0) * uGlow;
    vec3 col = vec3(0.1, 0.8, 1.0) * intensity;
    col += vec3(0.7, 0.2, 0.9) * intensity * 0.5;
    col = col / (1.0 + col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
