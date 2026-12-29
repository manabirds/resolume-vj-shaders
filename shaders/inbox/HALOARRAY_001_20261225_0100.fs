/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Vertical stack of motorized LED kinetic halo rings with DMX pixel segments.",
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
      "DEFAULT": 2.5,
      "MIN": 1.0,
      "MAX": 5.0
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.2,
      "MAX": 2.0
    },
    {
      "NAME": "uTiltAmp",
      "TYPE": "float",
      "DEFAULT": 0.3,
      "MIN": 0.0,
      "MAX": 0.8
    },
    {
      "NAME": "uSegCount",
      "TYPE": "float",
      "DEFAULT": 16.0,
      "MIN": 4.0,
      "MAX": 32.0
    },
    {
      "NAME": "uChaseSpeed",
      "TYPE": "float",
      "DEFAULT": 2.0,
      "MIN": 0.0,
      "MAX": 6.0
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
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  float audioLow = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);

  vec3 col = vec3(0.0);
  for (int i = 0; i < 7; i++) {
    float fi = float(i) - 3.0;
    float yCenter = fi * 0.12 + sin(t + fi) * uTiltAmp;
    vec2 p = vec2(uv.x, uv.y - yCenter);
    p.y *= (1.0 + uTiltAmp * cos(t + fi));

    float r = length(p);
    float theta = atan(p.y, p.x);

    float ringRadius = 0.35;
    float dist = abs(r - ringRadius);
    float edge = smoothstep(0.015, 0.0, dist);

    float cellId = floor((theta + 3.14159) / 6.2831853 * uSegCount);
    float cellHash = fract(sin(cellId * 127.1 + fi * 43.3) * 43758.5453);
    float chase = step(0.7, fract(cellHash + t * uChaseSpeed * 0.2));

    vec3 ringCol = mix(vec3(0.0, 0.8, 1.0), vec3(0.9, 0.95, 1.0), cellHash);
    col += ringCol * edge * (chase + 0.3) * uGlow * (1.0 + audioLow * 2.0);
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
