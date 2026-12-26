/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A row of luminous glowing orbs swings on invisible strings with varying harmonic frequencies to produce mesmerizing wave patterns.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.9,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uOrbCount",
      "TYPE": "float",
      "DEFAULT": 14.0,
      "MIN": 6.0,
      "MAX": 20.0
    },
    {
      "NAME": "uDetune",
      "TYPE": "float",
      "DEFAULT": 0.18,
      "MIN": 0.0,
      "MAX": 0.6
    },
    {
      "NAME": "uOrbSize",
      "TYPE": "float",
      "DEFAULT": 0.022,
      "MIN": 0.008,
      "MAX": 0.05
    },
    {
      "NAME": "uAudioMid",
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
float sdSegment(vec2 p, vec2 a, vec2 b) {
  vec2 pa = p - a, ba = b - a;
  float h = clamp(dot(pa, ba) / max(dot(ba, ba), 1e-5), 0.0, 1.0);
  return length(pa - ba * h);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
  float t = loopProgress * 6.2831853;

  vec3 col = vec3(0.0);
  vec2 pivotY = vec2(0.0, 0.6);

  for (int i = 0; i < 20; i++) {
    float fi = float(i);
    if (fi >= uOrbCount) continue;

    float freq = 2.0 + fi * uDetune;
    float angle = sin(t * freq) * 0.75;
    vec2 orbPos = pivotY + vec2(sin(angle), -cos(angle)) * 0.7;

    float threadDist = sdSegment(uv, pivotY, orbPos);
    float threadLine = smoothstep(0.003, 0.0, threadDist);

    float orbDist = length(uv - orbPos);
    float orbGlow = smoothstep(uOrbSize, 0.0, orbDist);

    vec3 orbColor = mix(vec3(0.0, 0.8, 1.0), vec3(0.9, 0.2, 1.0), fi / uOrbCount);
    col += orbColor * (orbGlow + threadLine * 0.3) * (1.0 + uAudioMid * 1.5);
  }

  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
