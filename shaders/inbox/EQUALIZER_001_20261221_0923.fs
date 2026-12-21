/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "DESCRIPTION": "Symmetric LED spectrum equalizer with peak-hold [Layer3 / Blend: Add or Screen]",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uBarCount", "TYPE": "float", "DEFAULT": 18.0, "MIN": 8.0, "MAX": 32.0 },
    { "NAME": "uSegments", "TYPE": "float", "DEFAULT": 20.0, "MIN": 8.0, "MAX": 40.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 rgbHue(vec3 c, float h) {
  vec3 k = vec3(0.57735, 0.57735, 0.57735);
  float cosA = cos(h * 6.2831853);
  return c * cosA + cross(k, c) * sin(h * 6.2831853) + k * dot(k, c) * (1.0 - cosA);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float x = abs(uv.x);
  float y = uv.y + 0.35;

  float tLoop = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  float lowKick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  float midKick = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
  float highKick = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);

  float colIndex = floor(x * uBarCount);
  float normX = colIndex / uBarCount;
  if (normX >= 1.0 || y < 0.0 || y > 0.8) {
    gl_FragColor = vec4(0.0);
    return;
  }

  float wave = sin(colIndex * 0.45 - tLoop * 2.0) * 0.15 + 0.35;
  float audioWeight = mix(lowKick, midKick, smoothstep(0.0, 0.5, normX));
  audioWeight = mix(audioWeight, highKick, smoothstep(0.5, 1.0, normX));
  float barHeight = clamp(wave + audioWeight * 0.45, 0.08, 0.78);

  float segY = floor(y * uSegments) / uSegments;
  float cellY = fract(y * uSegments);
  float cellX = fract(x * uBarCount);

  vec3 col = vec3(0.0);
  if (cellX > 0.15 && cellX < 0.85 && cellY > 0.2 && cellY < 0.85) {
    if (segY <= barHeight) {
      vec3 baseLed = mix(vec3(0.0, 0.8, 1.0), vec3(0.2, 0.3, 1.0), segY / 0.8);
      col = baseLed * 1.5;
    }
    float peakY = floor(barHeight * uSegments) / uSegments;
    if (abs(segY - peakY) < (0.5 / uSegments)) {
      col = vec3(1.0, 0.1, 0.6) * 2.2;
    }
  }

  col *= smoothstep(1.15, 0.75, abs(uv.x));
  col = rgbHue(col, hueShift);
  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
