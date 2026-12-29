/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "A glowing central containment orb fires jagged multi-branch electric arcs radially outward across wide pitch-black negative space.",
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
    },
    {
      "NAME": "hueShift",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    }
  ]
}*/
float shapedFft(float rawFft, float timeVal, float freqHz) {
  float idleLfo = 0.22 + 0.14 * sin(timeVal * freqHz * 6.2831853);
  return clamp(max(rawFft, idleLfo), 0.0, 1.0);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv);
  float theta = atan(uv.y, uv.x);

  float t = TIME * speed;
  float highBoost = pow(clamp(shapedFft(audioHigh, TIME, 4.0), 0.0, 1.0), 2.5);

  vec3 col = vec3(0.0);
  for (int i = 0; i < 10; i++) {
    if (float(i) >= uArcCount) continue;
    float id = float(i);
    float arcAngle = id * 6.2831853 / uArcCount + sin(t * 0.5 + id) * 0.5;
    float dTheta = abs(mod(theta - arcAngle + 3.14159265, 6.2831853) - 3.14159265);
    float noise = sin(r * 15.0 - t * 4.0 + id * 2.0) * uTurbulence;
    float arc = smoothstep(0.05 + 0.05 * highBoost, 0.0, abs(dTheta * r + noise * 0.05));
    float falloff = smoothstep(uRadius, 0.0, r);
    col += vec3(0.1, 0.7, 1.0) * arc * falloff * (1.0 + highBoost);
  }

  col = (1.0 - exp(-col * 1.3));
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
