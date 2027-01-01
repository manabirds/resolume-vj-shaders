/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Quantized rows of crisp horizontal LED bar blocks mirror vertically around a razor baseline across wide pure blackness, propelled by punchy attack-decay harmonic sweeps crowned with lingering gravity-falling peak-hold ticks.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 1.2,
      "MIN": 0.0,
      "MAX": 4.0
    },
    {
      "NAME": "uBarCount",
      "TYPE": "float",
      "DEFAULT": 18.0,
      "MIN": 8.0,
      "MAX": 32.0
    },
    {
      "NAME": "uSegments",
      "TYPE": "float",
      "DEFAULT": 20.0,
      "MIN": 8.0,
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
      "NAME": "uAudioMid",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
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
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float x = abs(uv.x);
  float y = abs(uv.y);

  if (y > 0.45) {
    gl_FragColor = vec4(0.0);
    return;
  }

  float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
  float barId = floor(x * uBarCount);
  float audioEnv = mix(pow(clamp(uAudioLow, 0.0, 1.0), 2.5), pow(clamp(uAudioHigh, 0.0, 1.0), 2.5), x);

  float barHeight = 0.2 + 0.25 * sin(barId + t) + 0.3 * audioEnv;
  float seg = floor(y * uSegments);

  vec3 col = vec3(0.0);
  if (y < barHeight) {
    col = vec3(0.0, 0.6, 1.0) * (1.0 - y);
    if (seg == floor(barHeight * uSegments)) {
      col = vec3(1.0, 0.1, 0.6); // Peak tick
    }
  }

  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  if (luma < 0.02) {
    gl_FragColor = vec4(0.0);
    return;
  }

  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
